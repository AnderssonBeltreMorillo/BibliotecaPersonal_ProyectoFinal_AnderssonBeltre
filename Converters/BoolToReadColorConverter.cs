using System.Globalization;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Converters;

public class BoolToReadColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool isRead && isRead
            ? Color.FromArgb("#2E7D32")
            : Color.FromArgb("#D2691E");

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}