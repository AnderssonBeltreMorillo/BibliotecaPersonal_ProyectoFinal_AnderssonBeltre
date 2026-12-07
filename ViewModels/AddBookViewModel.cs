using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Helpers;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Models;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

public class AddBookViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _database;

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

    private string _title = string.Empty;
    public string Title { get => _title; set { _title = value; OnPropertyChanged(); } }

    private string _author = string.Empty;
    public string Author { get => _author; set { _author = value; OnPropertyChanged(); } }

    private string _isbn = string.Empty;
    public string ISBN { get => _isbn; set { _isbn = value; OnPropertyChanged(); } }

    private string _yearText = DateTime.Now.Year.ToString();
    public string YearText { get => _yearText; set { _yearText = value; OnPropertyChanged(); } }

    private string _genre = "Tecnología";
    public string Genre { get => _genre; set { _genre = value; OnPropertyChanged(); } }

    private string _pagesText = string.Empty;
    public string PagesText { get => _pagesText; set { _pagesText = value; OnPropertyChanged(); } }

    private string _coverUrl = string.Empty;
    public string CoverUrl { get => _coverUrl; set { _coverUrl = value; OnPropertyChanged(); } }

    private bool _isRead;
    public bool IsRead { get => _isRead; set { _isRead = value; OnPropertyChanged(); } }

    private int _rating = 4;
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

    private bool _isSaving;
    public bool IsSaving { get => _isSaving; set { _isSaving = value; OnPropertyChanged(); } }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AddBookViewModel()
    {
        _database = new DatabaseService();
        SaveCommand = new RelayCommand(SaveAsync);
        CancelCommand = new RelayCommand(CancelAsync);
    }

    public Task LoadAsync() => Task.CompletedTask;

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Author))
        {
            await Shell.Current.DisplayAlert("Validación", "Título y Autor son campos obligatorios.", "OK");
            return;
        }

        if (!string.IsNullOrWhiteSpace(ISBN))
        {
            var cleanIsbn = ISBN.Replace("-", "").Replace(" ", "").Trim();
            if (cleanIsbn.Length != 10 && cleanIsbn.Length != 13)
            {
                await Shell.Current.DisplayAlert("Validación", "El ISBN debe tener 10 o 13 dígitos (o dejarse vacío).", "OK");
                return;
            }
        }

        int year = DateTime.Now.Year;
        if (!string.IsNullOrWhiteSpace(YearText) && (!int.TryParse(YearText.Trim(), out year) || year < 1000 || year > DateTime.Now.Year + 1))
        {
            await Shell.Current.DisplayAlert("Validación", "Ingresa un año válido.", "OK");
            return;
        }

        int pages = 0;
        if (!string.IsNullOrWhiteSpace(PagesText) && (!int.TryParse(PagesText.Trim(), out pages) || pages < 0))
        {
            await Shell.Current.DisplayAlert("Validación", "Ingresa un número válido de páginas.", "OK");
            return;
        }

        try
        {
            IsSaving = true;
            var book = new Book
            {
                Title = Title.Trim(),
                Author = Author.Trim(),
                ISBN = ISBN.Trim(),
                Year = year,
                Genre = string.IsNullOrWhiteSpace(Genre) ? "General" : Genre,
                Pages = pages,
                CoverUrl = CoverUrl.Trim(),
                IsRead = IsRead,
                Rating = Math.Clamp(Rating, 1, 5),
                Notes = Notes.Trim(),
                DateAdded = DateTime.Now
            };

            await _database.SaveBookAsync(book);
            await Shell.Current.DisplayAlert("Éxito", $"\"{book.Title}\" fue agregado a tu biblioteca.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"No se pudo guardar el libro: {ex.Message}", "OK");
        }
        finally
        {
            IsSaving = false;
        }
    }

    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}