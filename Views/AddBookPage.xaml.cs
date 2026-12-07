using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.ViewModels;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Views;

public partial class AddBookPage : ContentPage
{
    public AddBookPage()
    {
        InitializeComponent();
        BindingContext = new AddBookViewModel();
    }

    private void OnRatingSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        if (BindingContext is AddBookViewModel vm)
            vm.Rating = (int)Math.Round(e.NewValue);
    }
}