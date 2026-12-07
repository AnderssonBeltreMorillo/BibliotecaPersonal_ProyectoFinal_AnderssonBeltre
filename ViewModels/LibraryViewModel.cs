using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Helpers;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Models;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

public class LibraryViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _database;
    private List<Book> _allBooks = new();
    private string _activeFilter = "Todos";

    public ObservableCollection<Book> Books { get; } = new();
    public ObservableCollection<string> Genres { get; } = new();

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText != value)
            {
                _searchText = value;
                OnPropertyChanged();
                ApplyLocalSearch();
            }
        }
    }

    private string _selectedGenre = "Todos";
    public string SelectedGenre
    {
        get => _selectedGenre;
        set
        {
            if (_selectedGenre != value && !string.IsNullOrWhiteSpace(value))
            {
                _selectedGenre = value;
                OnPropertyChanged();
                _ = FilterByGenreAsync(value);
            }
        }
    }

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    public int TotalBooks => _allBooks.Count;
    public int ReadBooks => _allBooks.Count(b => b.IsRead);
    public int UnreadBooks => _allBooks.Count(b => !b.IsRead);
    public double ReadPercentage => TotalBooks == 0 ? 0 : Math.Round((double)ReadBooks / TotalBooks * 100, 1);
    public string SummaryText => $"Total: {TotalBooks} | Leídos: {ReadBooks} ({ReadPercentage}%) | Pendientes: {UnreadBooks}";

    public ICommand AddBookCommand { get; }
    public ICommand ViewDetailsCommand { get; }
    public ICommand MarkAsReadCommand { get; }
    public ICommand DeleteBookCommand { get; }
    public ICommand FilterAllCommand { get; }
    public ICommand FilterReadCommand { get; }
    public ICommand FilterUnreadCommand { get; }
    public ICommand FilterByGenreCommand { get; }
    public ICommand RefreshCommand { get; }

    public LibraryViewModel()
    {
        _database = new DatabaseService();

        AddBookCommand = new RelayCommand(AddBookAsync);
        ViewDetailsCommand = new RelayCommand<Book>(ViewDetailsAsync);
        MarkAsReadCommand = new RelayCommand<Book>(ToggleReadStatusAsync);
        DeleteBookCommand = new RelayCommand<Book>(DeleteBookAsync);
        FilterAllCommand = new RelayCommand(() => LoadFilteredAsync("Todos"));
        FilterReadCommand = new RelayCommand(() => LoadFilteredAsync("Leídos"));
        FilterUnreadCommand = new RelayCommand(() => LoadFilteredAsync("Pendientes"));
        FilterByGenreCommand = new RelayCommand<string>(FilterByGenreAsync);
        RefreshCommand = new RelayCommand(LoadAsync);
    }

    public async Task LoadAsync()
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            await _database.SeedDefaultBooksAsync();
            _allBooks = await _database.GetBooksAsync();

            UpdateGenresList();
            await LoadFilteredAsync(_activeFilter);
            NotifyCounters();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", $"No se pudo cargar la biblioteca: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void UpdateGenresList()
    {
        var current = SelectedGenre;
        var genreList = _allBooks
            .Select(b => string.IsNullOrWhiteSpace(b.Genre) ? "General" : b.Genre)
            .Distinct()
            .OrderBy(g => g)
            .ToList();

        Genres.Clear();
        Genres.Add("Todos");
        foreach (var genre in genreList)
            Genres.Add(genre);

        _selectedGenre = Genres.Contains(current) ? current : "Todos";
        OnPropertyChanged(nameof(SelectedGenre));
    }

    private async Task LoadFilteredAsync(string filter)
    {
        try
        {
            _activeFilter = filter;
            List<Book> result = filter switch
            {
                "Leídos" => await _database.GetReadBooksAsync(),
                "Pendientes" => await _database.GetUnreadBooksAsync(),
                _ => await _database.GetBooksAsync()
            };

            if (filter == "Todos")
                _allBooks = result;

            UpdateDisplayedBooks(result);
            NotifyCounters();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", $"Error al filtrar libros: {ex.Message}");
        }
    }

    private async Task FilterByGenreAsync(string? genre)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(genre) || genre == "Todos")
            {
                await LoadFilteredAsync("Todos");
                return;
            }

            _activeFilter = "Todos";
            var filtered = await _database.GetBooksByGenreAsync(genre);
            UpdateDisplayedBooks(filtered);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", $"Error al filtrar por género: {ex.Message}");
        }
    }

    private void ApplyLocalSearch()
    {
        IEnumerable<Book> source = _activeFilter switch
        {
            "Leídos" => _allBooks.Where(b => b.IsRead),
            "Pendientes" => _allBooks.Where(b => !b.IsRead),
            _ => _allBooks
        };

        if (!string.IsNullOrWhiteSpace(SelectedGenre) && SelectedGenre != "Todos")
            source = source.Where(b => b.Genre.Equals(SelectedGenre, StringComparison.OrdinalIgnoreCase));

        UpdateDisplayedBooks(source.ToList());
    }

    private void UpdateDisplayedBooks(List<Book> list)
    {
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            list = list.Where(b =>
                b.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        Books.Clear();
        foreach (var book in list)
            Books.Add(book);
    }

    private async Task AddBookAsync()
    {
        await Shell.Current.GoToAsync("addbook");
    }

    private async Task ViewDetailsAsync(Book? book)
    {
        if (book is null) return;
        await Shell.Current.GoToAsync($"bookdetail?bookId={book.Id}");
    }

    private async Task ToggleReadStatusAsync(Book? book)
    {
        if (book is null) return;

        try
        {
            bool newStatus = !book.IsRead;
            await _database.UpdateReadStatusAsync(book.Id, newStatus);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", $"No se pudo actualizar el estado: {ex.Message}");
        }
    }

    private async Task DeleteBookAsync(Book? book)
    {
        if (book is null) return;

        try
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Confirmar eliminación",
                $"¿Eliminar \"{book.Title}\" de tu biblioteca?",
                "Eliminar",
                "Cancelar");

            if (!confirm) return;

            await _database.DeleteBookAsync(book);
            await LoadAsync();
            await ShowAlertAsync("Eliminado", $"\"{book.Title}\" fue eliminado correctamente.");
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Error", $"No se pudo eliminar el libro: {ex.Message}");
        }
    }

    private void NotifyCounters()
    {
        OnPropertyChanged(nameof(TotalBooks));
        OnPropertyChanged(nameof(ReadBooks));
        OnPropertyChanged(nameof(UnreadBooks));
        OnPropertyChanged(nameof(ReadPercentage));
        OnPropertyChanged(nameof(SummaryText));
    }

    private static Task ShowAlertAsync(string title, string message)
        => Shell.Current is not null
            ? Shell.Current.DisplayAlert(title, message, "OK")
            : Task.CompletedTask;

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}