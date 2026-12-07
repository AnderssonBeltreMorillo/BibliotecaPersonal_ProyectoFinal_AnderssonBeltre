using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Helpers;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Models;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

[QueryProperty(nameof(BookId), "bookId")]
public class BookDetailViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _database;
    private Book? _currentBook;

    public List<string> AvailableGenres { get; } = new()
    {
        "Tecnología",
        "Desarrollo Personal",
        "Ficción",
        "Ciencia Ficción",
        "Fantasía",
        "Historia",
        "Biografía",
        "Negocios",
        "General"
    };

    private int _bookId;
    public int BookId
    {
        get => _bookId;
        set
        {
            _bookId = value;
            OnPropertyChanged();
            _ = LoadAsync();
        }
    }

    private string _title = string.Empty;
    public string Title { get => _title; set { _title = value; OnPropertyChanged(); } }

    private string _author = string.Empty;
    public string Author { get => _author; set { _author = value; OnPropertyChanged(); } }

    private string _isbn = string.Empty;
    public string ISBN { get => _isbn; set { _isbn = value; OnPropertyChanged(); } }

    private string _yearText = string.Empty;
    public string YearText { get => _yearText; set { _yearText = value; OnPropertyChanged(); } }

    private string _genre = "General";
    public string Genre { get => _genre; set { _genre = value; OnPropertyChanged(); } }

    private string _pagesText = string.Empty;
    public string PagesText { get => _pagesText; set { _pagesText = value; OnPropertyChanged(); } }

    private string _coverUrl = string.Empty;
    public string CoverUrl { get => _coverUrl; set { _coverUrl = value; OnPropertyChanged(); } }

    private bool _isRead;
    public bool IsRead { get => _isRead; set { _isRead = value; OnPropertyChanged(); } }

    private int _rating = 3;
    public int Rating
    {
        get => _rating;
        set
        {
            int clamped = Math.Clamp(value, 1, 5);
            if (_rating != clamped)
            {
                _rating = clamped;
                OnPropertyChanged();
                OnPropertyChanged(nameof(RatingText));
            }
        }
    }

    public string RatingText => $"{Rating}/5 ({new string('★', Rating)}{new string('☆', 5 - Rating)})";

    private string _notes = string.Empty;
    public string Notes { get => _notes; set { _notes = value; OnPropertyChanged(); } }

    private bool _isLoading;
    public bool IsLoading { get => _isLoading; set { _isLoading = value; OnPropertyChanged(); } }

    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CancelCommand { get; }

    public BookDetailViewModel()
    {
        _database = new DatabaseService();
        SaveCommand = new RelayCommand(SaveAsync);
        DeleteCommand = new RelayCommand(DeleteAsync);
        CancelCommand = new RelayCommand(CancelAsync);
    }

    public async Task LoadAsync()
    {
        if (BookId <= 0) return;

        try
        {
            IsLoading = true;
            _currentBook = await _database.GetBookByIdAsync(BookId);
            if (_currentBook is null)
            {
                await Shell.Current.DisplayAlert("Aviso", "No se encontró el libro.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            Title = _currentBook.Title;
            Author = _currentBook.Author;
            ISBN = _currentBook.ISBN;
            YearText = _currentBook.Year > 0 ? _currentBook.Year.ToString() : string.Empty;
            Genre = AvailableGenres.Contains(_currentBook.Genre) ? _currentBook.Genre : "General";
            PagesText = _currentBook.Pages > 0 ? _currentBook.Pages.ToString() : string.Empty;
            CoverUrl = _currentBook.CoverUrl;
            IsRead = _currentBook.IsRead;
            Rating = _currentBook.Rating is >= 1 and <= 5 ? _currentBook.Rating : 3;
            Notes = _currentBook.Notes;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Error al cargar detalle: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SaveAsync()
    {
        if (_currentBook is null) return;

        if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Author))
        {
            await Shell.Current.DisplayAlert("Validación", "Título y Autor son obligatorios.", "OK");
            return;
        }

        if (!IsValidOptionalIsbn(ISBN))
        {
            await Shell.Current.DisplayAlert("Validación", "El ISBN debe tener 10 o 13 dígitos (o dejarse vacío).", "OK");
            return;
        }

        int year = 0;
        if (!string.IsNullOrWhiteSpace(YearText) && (!int.TryParse(YearText.Trim(), out year) || year < 1000 || year > DateTime.Now.Year + 1))
        {
            await Shell.Current.DisplayAlert("Validación", "Ingresa un año de publicación válido.", "OK");
            return;
        }

        int pages = 0;
        if (!string.IsNullOrWhiteSpace(PagesText) && (!int.TryParse(PagesText.Trim(), out pages) || pages < 0))
        {
            await Shell.Current.DisplayAlert("Validación", "Ingresa una cantidad válida de páginas.", "OK");
            return;
        }

        try
        {
            IsLoading = true;
            _currentBook.Title = Title.Trim();
            _currentBook.Author = Author.Trim();
            _currentBook.ISBN = ISBN.Trim();
            _currentBook.Year = year;
            _currentBook.Genre = string.IsNullOrWhiteSpace(Genre) ? "General" : Genre;
            _currentBook.Pages = pages;
            _currentBook.CoverUrl = CoverUrl.Trim();
            _currentBook.IsRead = IsRead;
            _currentBook.Rating = Math.Clamp(Rating, 1, 5);
            _currentBook.Notes = Notes.Trim();

            await _database.SaveBookAsync(_currentBook);
            await Shell.Current.DisplayAlert("Guardado", "Cambios guardados correctamente.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"No se pudieron guardar los cambios: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task DeleteAsync()
    {
        if (_currentBook is null) return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Confirmar eliminación",
            $"¿Eliminar \"{_currentBook.Title}\" definitivamente?",
            "Eliminar",
            "Cancelar");

        if (!confirm) return;

        try
        {
            IsLoading = true;
            await _database.DeleteBookAsync(_currentBook);
            await Shell.Current.DisplayAlert("Eliminado", "Libro eliminado de tu biblioteca.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"No se pudo eliminar: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private static bool IsValidOptionalIsbn(string? rawIsbn)
    {
        if (string.IsNullOrWhiteSpace(rawIsbn))
            return true;

        var clean = rawIsbn.Replace("-", "").Replace(" ", "").Trim();
        return clean.Length == 10 || clean.Length == 13;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}