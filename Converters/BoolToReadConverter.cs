using System.Globalization;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Converters;

public class BoolToReadConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool isRead && isRead ? "✅ Leído" : "📖 Pendiente";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}