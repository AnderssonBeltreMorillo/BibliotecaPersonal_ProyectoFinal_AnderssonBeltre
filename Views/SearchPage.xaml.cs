using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Views;

public partial class SearchPage : ContentPage
{
    public SearchPage()
    {
        InitializeComponent();
        BindingContext = new SearchViewModel();
    }
}