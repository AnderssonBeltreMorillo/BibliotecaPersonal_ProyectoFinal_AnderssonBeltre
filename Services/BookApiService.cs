using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Models;
using System.Net;
using System.Text.Json;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Services;

public class BookApiService
{
    private readonly HttpClient _httpClient;
    private const string API_URL = "https://www.googleapis.com/books/v1/volumes";
    private const string OPEN_LIBRARY_URL = "https://openlibrary.org/search.json";

    // Opcional: si creas una clave gratis en Google Cloud Console (Books API), pégala aquí.
    private const string API_KEY = "";

    private readonly Dictionary<string, BookDetail> _openLibraryCache = new();

    public BookApiService()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("BibliotecaPersonalMAUI/1.0");
    }

    public async Task<List<BookSearchResult>> SearchBooksAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<BookSearchResult>();

        var url = $"{API_URL}?q={Uri.EscapeDataString(query.Trim())}&maxResults=20";
        if (!string.IsNullOrWhiteSpace(API_KEY))
            url += $"&key={API_KEY}";

        var response = await _httpClient.GetAsync(url);

        // Si Google Books devuelve 429 (límite de peticiones) o bloquea la IP, usa Open Library automáticamente
        if (response.StatusCode == HttpStatusCode.TooManyRequests || !response.IsSuccessStatusCode)
            return await SearchOpenLibraryAsync(query);

        var json = await response.Content.ReadAsStringAsync();
        return ParseGoogleBooksSearch(json);
    }

    public async Task<BookDetail?> GetBookDetailAsync(string bookId)
    {
        if (string.IsNullOrWhiteSpace(bookId))
            return null;

        if (bookId.StartsWith("OL:", StringComparison.Ordinal))
            return await GetOpenLibraryDetailAsync(bookId);

        var url = $"{API_URL}/{Uri.EscapeDataString(bookId.Trim())}";
        if (!string.IsNullOrWhiteSpace(API_KEY))
            url += $"?key={API_KEY}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return ParseGoogleBookDetail(json);
    }

    private List<BookSearchResult> ParseGoogleBooksSearch(string json)
    {
        var results = new List<BookSearchResult>();
        using var doc = JsonDocument.Parse(json);

        if (!doc.RootElement.TryGetProperty("items", out var items))
            return results;

        foreach (var item in items.EnumerateArray())
        {
            var id = item.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? "" : "";
            if (!item.TryGetProperty("volumeInfo", out var info))
                continue;

            var title = info.TryGetProperty("title", out var tProp) ? tProp.GetString() ?? "Sin título" : "Sin título";

            var author = "Autor desconocido";
            if (info.TryGetProperty("authors", out var authorsProp) && authorsProp.GetArrayLength() > 0)
            {
                author = string.Join(", ", authorsProp.EnumerateArray()
                    .Select(a => a.GetString())
                    .Where(a => !string.IsNullOrWhiteSpace(a)));
            }

            var thumbnail = string.Empty;
            if (info.TryGetProperty("imageLinks", out var imgProp))
            {
                if (imgProp.TryGetProperty("thumbnail", out var thumbProp))
                    thumbnail = thumbProp.GetString() ?? "";
                else if (imgProp.TryGetProperty("smallThumbnail", out var smallProp))
                    thumbnail = smallProp.GetString() ?? "";
            }

            results.Add(new BookSearchResult
            {
                Id = id,
                Title = title,
                Author = author,
                ThumbnailUrl = ToHttps(thumbnail)
            });
        }

        return results;
    }

    private BookDetail? ParseGoogleBookDetail(string json)
    {
        using var doc = JsonDocument.Parse(json);

        if (!doc.RootElement.TryGetProperty("volumeInfo", out var info))
            return null;

        var detail = new BookDetail
        {
            Title = info.TryGetProperty("title", out var tProp) ? tProp.GetString() ?? "Sin título" : "Sin título",
            Description = info.TryGetProperty("description", out var dProp) ? dProp.GetString() ?? "" : "",
            PageCount = info.TryGetProperty("pageCount", out var pProp) && pProp.ValueKind == JsonValueKind.Number ? pProp.GetInt32() : 0
        };

        if (info.TryGetProperty("authors", out var authorsProp) && authorsProp.GetArrayLength() > 0)
        {
            detail.Author = string.Join(", ", authorsProp.EnumerateArray()
                .Select(a => a.GetString())
                .Where(a => !string.IsNullOrWhiteSpace(a)));
        }
        else
        {
            detail.Author = "Autor desconocido";
        }

        if (info.TryGetProperty("publishedDate", out var dateProp))
        {
            var rawDate = dateProp.GetString() ?? "";
            if (rawDate.Length >= 4 && int.TryParse(rawDate[..4], out var parsedYear))
                detail.PublishedYear = parsedYear;
        }

        if (info.TryGetProperty("industryIdentifiers", out var idsProp))
        {
            foreach (var identifier in idsProp.EnumerateArray())
            {
                var type = identifier.TryGetProperty("type", out var typeProp) ? typeProp.GetString() : "";
                var val = identifier.TryGetProperty("identifier", out var valProp) ? valProp.GetString() ?? "" : "";
                if (type == "ISBN_13")
                {
                    detail.ISBN = val;
                    break;
                }
                if (string.IsNullOrEmpty(detail.ISBN))
                    detail.ISBN = val;
            }
        }

        if (info.TryGetProperty("categories", out var catProp))
        {
            foreach (var cat in catProp.EnumerateArray())
            {
                var val = cat.GetString();
                if (!string.IsNullOrWhiteSpace(val))
                    detail.Categories.Add(val);
            }
        }

        if (info.TryGetProperty("imageLinks", out var imgProp))
        {
            var rawUrl = imgProp.TryGetProperty("thumbnail", out var thumbProp)
                ? thumbProp.GetString() ?? ""
                : imgProp.TryGetProperty("smallThumbnail", out var smallProp)
                    ? smallProp.GetString() ?? ""
                    : "";
            detail.CoverUrl = ToHttps(rawUrl);
        }

        return detail;
    }

    private async Task<List<BookSearchResult>> SearchOpenLibraryAsync(string query)
    {
        var results = new List<BookSearchResult>();
        var fields = "key,title,author_name,cover_i,first_publish_year,number_of_pages_median,isbn,subject";
        var url = $"{OPEN_LIBRARY_URL}?q={Uri.EscapeDataString(query.Trim())}&limit=20&fields={fields}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        if (!doc.RootElement.TryGetProperty("docs", out var docs))
            return results;

        foreach (var item in docs.EnumerateArray())
        {
            var workKey = item.TryGetProperty("key", out var kProp) ? kProp.GetString() ?? "" : "";
            var title = item.TryGetProperty("title", out var tProp) ? tProp.GetString() ?? "Sin título" : "Sin título";

            var author = "Autor desconocido";
            if (item.TryGetProperty("author_name", out var authorsProp) && authorsProp.GetArrayLength() > 0)
            {
                author = string.Join(", ", authorsProp.EnumerateArray()
                    .Select(a => a.GetString())
                    .Where(a => !string.IsNullOrWhiteSpace(a))
                    .Take(3));
            }

            var coverUrl = string.Empty;
            if (item.TryGetProperty("cover_i", out var coverProp) && coverProp.ValueKind == JsonValueKind.Number)
            {
                coverUrl = $"https://covers.openlibrary.org/b/id/{coverProp.GetInt32()}-M.jpg";
            }

            var year = item.TryGetProperty("first_publish_year", out var yProp) && yProp.ValueKind == JsonValueKind.Number
                ? yProp.GetInt32()
                : 0;

            var pages = item.TryGetProperty("number_of_pages_median", out var pProp) && pProp.ValueKind == JsonValueKind.Number
                ? pProp.GetInt32()
                : 0;

            var isbn = string.Empty;
            if (item.TryGetProperty("isbn", out var isbnProp) && isbnProp.GetArrayLength() > 0)
            {
                var list = isbnProp.EnumerateArray().Select(x => x.GetString() ?? "").ToList();
                isbn = list.FirstOrDefault(x => x.Length == 13) ?? list.FirstOrDefault() ?? "";
            }

            var categories = new List<string>();
            if (item.TryGetProperty("subject", out var subjProp) && subjProp.ValueKind == JsonValueKind.Array)
            {
                categories = subjProp.EnumerateArray()
                    .Select(s => s.GetString())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Take(3)
                    .Cast<string>()
                    .ToList();
            }

            var id = $"OL:{workKey}";
            _openLibraryCache[id] = new BookDetail
            {
                Title = title,
                Author = author,
                ISBN = isbn,
                PublishedYear = year,
                PageCount = pages,
                CoverUrl = coverUrl,
                Categories = categories,
                Description = string.Empty
            };

            results.Add(new BookSearchResult
            {
                Id = id,
                Title = title,
                Author = author,
                ThumbnailUrl = coverUrl
            });
        }

        return results;
    }

    private async Task<BookDetail?> GetOpenLibraryDetailAsync(string bookId)
    {
        if (!_openLibraryCache.TryGetValue(bookId, out var detail))
            return null;

        try
        {
            var workKey = bookId[3..];
            var response = await _httpClient.GetAsync($"https://openlibrary.org{workKey}.json");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("description", out var descProp))
                {
                    if (descProp.ValueKind == JsonValueKind.String)
                        detail.Description = descProp.GetString() ?? "";
                    else if (descProp.ValueKind == JsonValueKind.Object && descProp.TryGetProperty("value", out var valProp))
                        detail.Description = valProp.GetString() ?? "";
                }
            }
        }
        catch
        {
            // Mantiene el detalle en caché si falla la descripción extendida
        }

        return detail;
    }

    private static string ToHttps(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return string.Empty;
        return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            ? "https://" + url[7..]
            : url;
    }
}