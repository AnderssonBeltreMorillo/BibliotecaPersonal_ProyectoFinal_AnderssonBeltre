using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Models;
using System.Text.Json;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Services;

public class BookApiService
{
    private readonly HttpClient _httpClient;
    private const string API_URL = "https://www.googleapis.com/books/v1/volumes";

    public BookApiService()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public async Task<List<BookSearchResult>> SearchBooksAsync(string query)
    {
        var results = new List<BookSearchResult>();
        if (string.IsNullOrWhiteSpace(query))
            return results;

        var url = $"{API_URL}?q={Uri.EscapeDataString(query.Trim())}&maxResults=20";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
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
                author = string.Join(", ", authorsProp.EnumerateArray().Select(a => a.GetString()).Where(a => !string.IsNullOrWhiteSpace(a)));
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

    public async Task<BookDetail?> GetBookDetailAsync(string bookId)
    {
        if (string.IsNullOrWhiteSpace(bookId))
            return null;

        var url = $"{API_URL}/{Uri.EscapeDataString(bookId.Trim())}";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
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
            detail.Author = string.Join(", ", authorsProp.EnumerateArray().Select(a => a.GetString()).Where(a => !string.IsNullOrWhiteSpace(a)));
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

    private static string ToHttps(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return string.Empty;
        return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            ? "https://" + url[7..]
            : url;
    }
}