using ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Views;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("bookdetail", typeof(BookDetailPage));
        Routing.RegisterRoute("addbook", typeof(AddBookPage));
    }
}