using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Helpers;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Models;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

public class SearchViewModel : INotifyPropertyChanged
{
    private readonly BookApiService _apiService;
    private readonly DatabaseService _database;

    public ObservableCollection<BookSearchResult> Results { get; } = new();

    private string _searchQuery = string.Empty;
    public string SearchQuery
    {
        get => _searchQuery;
        set { _searchQuery = value; OnPropertyChanged(); }
    }

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    private BookDetail? _selectedDetail;
    public BookDetail? SelectedDetail
    {
        get => _selectedDetail;
        set
        {
            _selectedDetail = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasSelectedDetail));
            OnPropertyChanged(nameof(SelectedCategoriesText));
        }
    }

    public bool HasSelectedDetail => SelectedDetail is not null;
    public string SelectedCategoriesText =>
        SelectedDetail?.Categories?.Count > 0 ? string.Join(", ", SelectedDetail.Categories) : "General";

    public int ResultsCount => Results.Count;

    public ICommand SearchCommand { get; }
    public ICommand SelectBookCommand { get; }
    public ICommand AddSelectedToLibraryCommand { get; }
    public ICommand CloseDetailCommand { get; }

    public SearchViewModel()
    {
        _apiService = new BookApiService();
        _database = new DatabaseService();

        SearchCommand = new RelayCommand(SearchAsync);
        SelectBookCommand = new RelayCommand<BookSearchResult>(LoadBookDetailAsync);
        AddSelectedToLibraryCommand = new RelayCommand(AddSelectedToLibraryAsync);
        CloseDetailCommand = new RelayCommand(() => SelectedDetail = null);
    }

    public Task LoadAsync() => Task.CompletedTask;

    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            await Shell.Current.DisplayAlert("Búsqueda", "Escribe un título, autor o ISBN para buscar.", "OK");
            return;
        }

        try
        {
            IsLoading = true;
            SelectedDetail = null;

            var found = await _apiService.SearchBooksAsync(SearchQuery);
            Results.Clear();
            foreach (var item in found)
                Results.Add(item);

            OnPropertyChanged(nameof(ResultsCount));

            if (Results.Count == 0)
                await Shell.Current.DisplayAlert("Sin resultados", "No se encontraron libros para esa búsqueda.", "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error de API", $"No se pudo consultar Google Books: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadBookDetailAsync(BookSearchResult? item)
    {
        if (item is null || string.IsNullOrWhiteSpace(item.Id)) return;

        try
        {
            IsLoading = true;
            var detail = await _apiService.GetBookDetailAsync(item.Id);
            if (detail is null)
            {
                await Shell.Current.DisplayAlert("Aviso", "No se pudieron obtener los detalles de este libro.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(detail.CoverUrl))
                detail.CoverUrl = item.ThumbnailUrl;

            SelectedDetail = detail;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error de API", $"No se pudo cargar el detalle: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task AddSelectedToLibraryAsync()
    {
        if (SelectedDetail is null) return;

        try
        {
            IsLoading = true;
            var genre = MapGenre(SelectedDetail.Categories.FirstOrDefault());

            var cleanDescription = System.Text.RegularExpressions.Regex.Replace(
                SelectedDetail.Description ?? string.Empty, "<.*?>", string.Empty).Trim();

            if (cleanDescription.Length > 950)
                cleanDescription = cleanDescription[..950] + "...";

            var book = new Book
            {
                Title = SelectedDetail.Title,
                Author = SelectedDetail.Author,
                ISBN = SelectedDetail.ISBN,
                Year = SelectedDetail.PublishedYear,
                Genre = genre,
                Pages = SelectedDetail.PageCount,
                CoverUrl = SelectedDetail.CoverUrl,
                IsRead = false,
                Rating = 4,
                Notes = cleanDescription,
                DateAdded = DateTime.Now
            };

            await _database.SaveBookAsync(book);
            await Shell.Current.DisplayAlert("Agregado", $"\"{book.Title}\" se guardó en tu biblioteca local.", "OK");
            SelectedDetail = null;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"No se pudo guardar en SQLite: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private static string MapGenre(string? rawCategory)
    {
        if (string.IsNullOrWhiteSpace(rawCategory))
            return "General";

        var cat = rawCategory.ToLowerInvariant();
        if (cat.Contains("computer") || cat.Contains("tech") || cat.Contains("program")) return "Tecnología";
        if (cat.Contains("self-help") || cat.Contains("personal")) return "Desarrollo Personal";
        if (cat.Contains("science fiction") || cat.Contains("sci-fi")) return "Ciencia Ficción";
        if (cat.Contains("fantasy")) return "Fantasía";
        if (cat.Contains("history")) return "Historia";
        if (cat.Contains("biography")) return "Biografía";
        if (cat.Contains("business") || cat.Contains("economics")) return "Negocios";
        if (cat.Contains("fiction")) return "Ficción";

        var firstPart = rawCategory.Split('/')[0].Trim();
        return firstPart.Length > 45 ? firstPart[..45] : firstPart;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}