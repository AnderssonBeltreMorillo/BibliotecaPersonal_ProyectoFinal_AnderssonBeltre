using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Views;

public partial class StatisticsPage : ContentPage
{
    private readonly StatisticsViewModel _viewModel;

    public StatisticsPage()
    {
        InitializeComponent();
        _viewModel = new StatisticsViewModel();
        BindingContext = _viewModel;

        _viewModel.StatsUpdated += OnStatsUpdated;
        if (Application.Current is not null)
            Application.Current.RequestedThemeChanged += OnThemeChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }

    private void OnStatsUpdated()
    {
        MainThread.BeginInvokeOnMainThread(() => StatsGraphicsView.Invalidate());
    }

    private void OnThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        _viewModel.Drawable.IsDarkTheme = e.RequestedTheme == AppTheme.Dark;
        MainThread.BeginInvokeOnMainThread(() => StatsGraphicsView.Invalidate());
    }
}