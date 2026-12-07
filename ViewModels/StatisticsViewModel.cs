using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Drawables;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Helpers;
using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

public class StatisticsViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _database;

    public StatisticsDrawable Drawable { get; } = new();
    public event Action? StatsUpdated;

    private int _totalBooks;
    public int TotalBooks { get => _totalBooks; set { _totalBooks = value; OnPropertyChanged(); } }

    private int _readBooks;
    public int ReadBooks { get => _readBooks; set { _readBooks = value; OnPropertyChanged(); } }

    private int _unreadBooks;
    public int UnreadBooks { get => _unreadBooks; set { _unreadBooks = value; OnPropertyChanged(); } }

    private int _totalPagesRead;
    public int TotalPagesRead { get => _totalPagesRead; set { _totalPagesRead = value; OnPropertyChanged(); } }

    private bool _isLoading;
    public bool IsLoading { get => _isLoading; set { _isLoading = value; OnPropertyChanged(); } }

    public double ReadPercentage => TotalBooks == 0 ? 0 : Math.Round((double)ReadBooks / TotalBooks * 100, 1);
    public string CompletionSummary => $"Progreso de lectura: {ReadPercentage}% completado ({ReadBooks} de {TotalBooks} libros)";

    public ICommand RefreshCommand { get; }

    public StatisticsViewModel()
    {
        _database = new DatabaseService();
        RefreshCommand = new RelayCommand(LoadAsync);
    }

    public async Task LoadAsync()
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            await _database.SeedDefaultBooksAsync();
            var stats = await _database.GetStatisticsAsync();

            TotalBooks = stats.TotalBooks;
            ReadBooks = stats.ReadBooks;
            UnreadBooks = stats.UnreadBooks;
            TotalPagesRead = stats.TotalPagesRead;

            Drawable.TotalBooks = stats.TotalBooks;
            Drawable.ReadBooks = stats.ReadBooks;
            Drawable.UnreadBooks = stats.UnreadBooks;
            Drawable.TotalPagesRead = stats.TotalPagesRead;
            Drawable.BooksByGenre = stats.BooksByGenre;
            Drawable.IsDarkTheme = Application.Current?.RequestedTheme == AppTheme.Dark;

            OnPropertyChanged(nameof(ReadPercentage));
            OnPropertyChanged(nameof(CompletionSummary));

            StatsUpdated?.Invoke();
        }
        catch (Exception ex)
        {
            if (Shell.Current is not null)
                await Shell.Current.DisplayAlert("Error", $"No se pudieron cargar las estadísticas: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}