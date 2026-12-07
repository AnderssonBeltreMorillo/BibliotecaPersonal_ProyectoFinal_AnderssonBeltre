using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Views;

public partial class BookDetailPage : ContentPage
{
    public BookDetailPage()
    {
        InitializeComponent();
        BindingContext = new BookDetailViewModel();
    }

    private void OnRatingSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        if (BindingContext is BookDetailViewModel vm)
            vm.Rating = (int)Math.Round(e.NewValue);
    }
}