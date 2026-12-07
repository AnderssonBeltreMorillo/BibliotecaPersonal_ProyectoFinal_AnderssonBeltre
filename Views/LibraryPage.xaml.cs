using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Views;

public partial class LibraryPage : ContentPage
{
    private readonly LibraryViewModel _viewModel;

    public LibraryPage()
    {
        InitializeComponent();
        _viewModel = new LibraryViewModel();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}