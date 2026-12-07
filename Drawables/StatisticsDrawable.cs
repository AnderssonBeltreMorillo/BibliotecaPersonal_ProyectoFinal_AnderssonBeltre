using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics;
using Font = Microsoft.Maui.Graphics.Font;

namespace ProyectoFinal_BibliotecaPersonal_AnderssonBeltre.Drawables;

public class StatisticsDrawable : IDrawable
{
    public int TotalBooks { get; set; }
    public int ReadBooks { get; set; }
    public int UnreadBooks { get; set; }
    public int TotalPagesRead { get; set; }
    public Dictionary<string, int> BooksByGenre { get; set; } = new();
    public bool IsDarkTheme { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var bgCard = IsDarkTheme ? Color.FromArgb("#3D3020") : Color.FromArgb("#FFF8DC");
        var textColor = IsDarkTheme ? Color.FromArgb("#FAF0E6") : Color.FromArgb("#2C2416");
        var subTextColor = IsDarkTheme ? Color.FromArgb("#DEB887") : Color.FromArgb("#6B5344");
        var primaryColor = IsDarkTheme ? Color.FromArgb("#CD853F") : Color.FromArgb("#8B4513");

        DrawStatNumbers(canvas, dirtyRect, bgCard, textColor, subTextColor, primaryColor);
        DrawPieChart(canvas, dirtyRect, bgCard, textColor, subTextColor);
        DrawBarChart(canvas, dirtyRect, bgCard, textColor, subTextColor, primaryColor);
    }

    private void DrawStatNumbers(ICanvas canvas, RectF rect, Color bgCard, Color textColor, Color subTextColor, Color primaryColor)
    {
        float padding = 10;
        float gap = 8;
        float cardWidth = (rect.Width - (padding * 2) - (gap * 3)) / 4f;
        float cardHeight = 78;
        float y = 8;

        var items = new (string Value, string Label, Color Accent)[]
        {
            (TotalBooks.ToString(), "Total", primaryColor),
            (ReadBooks.ToString(), "Leídos", Color.FromArgb("#2E7D32")),
            (UnreadBooks.ToString(), "Pendientes", Color.FromArgb("#D2691E")),
            (TotalPagesRead.ToString("N0"), "Págs. leídas", Color.FromArgb("#1565C0"))
        };

        for (int i = 0; i < items.Length; i++)
        {
            float x = padding + i * (cardWidth + gap);
            canvas.FillColor = bgCard;
            canvas.FillRoundedRectangle(x, y, cardWidth, cardHeight, 10);

            canvas.FontColor = items[i].Accent;
            canvas.FontSize = 20;
            canvas.Font = Font.DefaultBold;
            canvas.DrawString(items[i].Value, x, y + 12, cardWidth, 30, HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.FontColor = subTextColor;
            canvas.FontSize = 11;
            canvas.Font = Font.Default;
            canvas.DrawString(items[i].Label, x, y + 46, cardWidth, 22, HorizontalAlignment.Center, VerticalAlignment.Center);
        }
    }

    private void DrawPieChart(ICanvas canvas, RectF rect, Color bgCard, Color textColor, Color subTextColor)
    {
        float padding = 10;
        float y = 98;
        float cardHeight = 185;
        float cardWidth = rect.Width - (padding * 2);

        canvas.FillColor = bgCard;
        canvas.FillRoundedRectangle(padding, y, cardWidth, cardHeight, 12);

        canvas.FontColor = textColor;
        canvas.FontSize = 15;
        canvas.Font = Font.DefaultBold;
        canvas.DrawString("Leídos vs. Pendientes", padding + 14, y + 10, cardWidth - 28, 24, HorizontalAlignment.Left, VerticalAlignment.Center);

        float diameter = 116;
        float cx = padding + 24;
        float cy = y + 48;
        float stroke = 20;

        Color readColor = Color.FromArgb("#2E7D32");
        Color unreadColor = Color.FromArgb("#D2691E");
        Color emptyColor = Color.FromArgb("#9E9E9E");

        canvas.StrokeSize = stroke;

        if (TotalBooks <= 0)
        {
            canvas.StrokeColor = emptyColor;
            canvas.DrawEllipse(cx, cy, diameter, diameter);
        }
        else if (ReadBooks <= 0)
        {
            canvas.StrokeColor = unreadColor;
            canvas.DrawEllipse(cx, cy, diameter, diameter);
        }
        else if (ReadBooks >= TotalBooks)
        {
            canvas.StrokeColor = readColor;
            canvas.DrawEllipse(cx, cy, diameter, diameter);
        }
        else
        {
            canvas.StrokeColor = unreadColor;
            canvas.DrawEllipse(cx, cy, diameter, diameter);

            float ratio = (float)ReadBooks / TotalBooks;
            float sweepAngle = ratio * 360f;
            canvas.StrokeColor = readColor;
            canvas.DrawArc(cx, cy, diameter, diameter, 90f, 90f - sweepAngle, true, false);
        }

        int percent = TotalBooks > 0 ? (int)Math.Round((double)ReadBooks / TotalBooks * 100) : 0;
        canvas.FontColor = textColor;
        canvas.FontSize = 22;
        canvas.Font = Font.DefaultBold;
        canvas.DrawString($"{percent}%", cx, cy, diameter, diameter, HorizontalAlignment.Center, VerticalAlignment.Center);

        // Leyenda a la derecha
        float legendX = cx + diameter + 28;
        float legendY = cy + 20;

        canvas.FillColor = readColor;
        canvas.FillCircle(legendX, legendY + 8, 6);
        canvas.FontColor = textColor;
        canvas.FontSize = 13;
        canvas.Font = Font.Default;
        canvas.DrawString($"Leídos: {ReadBooks}", legendX + 14, legendY - 2, 160, 22, HorizontalAlignment.Left, VerticalAlignment.Center);

        canvas.FillColor = unreadColor;
        canvas.FillCircle(legendX, legendY + 42, 6);
        canvas.FontColor = textColor;
        canvas.DrawString($"Pendientes: {UnreadBooks}", legendX + 14, legendY + 32, 160, 22, HorizontalAlignment.Left, VerticalAlignment.Center);

        canvas.FontColor = subTextColor;
        canvas.FontSize = 12;
        canvas.DrawString($"Progreso: {ReadBooks}/{TotalBooks}", legendX, legendY + 66, 170, 22, HorizontalAlignment.Left, VerticalAlignment.Center);
    }

    private void DrawBarChart(ICanvas canvas, RectF rect, Color bgCard, Color textColor, Color subTextColor, Color primaryColor)
    {
        float padding = 10;
        float y = 295;
        float cardWidth = rect.Width - (padding * 2);
        float cardHeight = Math.Max(180, rect.Height - y - 10);

        canvas.FillColor = bgCard;
        canvas.FillRoundedRectangle(padding, y, cardWidth, cardHeight, 12);

        canvas.FontColor = textColor;
        canvas.FontSize = 15;
        canvas.Font = Font.DefaultBold;
        canvas.DrawString("Libros por Género", padding + 14, y + 10, cardWidth - 28, 24, HorizontalAlignment.Left, VerticalAlignment.Center);

        if (BooksByGenre is null || BooksByGenre.Count == 0)
        {
            canvas.FontColor = subTextColor;
            canvas.FontSize = 13;
            canvas.Font = Font.Default;
            canvas.DrawString("Sin datos de géneros registrados.", padding + 14, y + 55, cardWidth - 28, 30, HorizontalAlignment.Center, VerticalAlignment.Center);
            return;
        }

        var ordered = BooksByGenre.OrderByDescending(kv => kv.Value).Take(6).ToList();
        int maxCount = Math.Max(1, ordered.Max(kv => kv.Value));

        Color[] palette =
        {
            primaryColor,
            Color.FromArgb("#D2691E"),
            Color.FromArgb("#2E7D32"),
            Color.FromArgb("#1565C0"),
            Color.FromArgb("#6A1B9A"),
            Color.FromArgb("#00838F")
        };

        float labelWidth = 115;
        float countWidth = 32;
        float barStartX = padding + 14 + labelWidth;
        float maxBarWidth = Math.Max(40, cardWidth - labelWidth - countWidth - 36);
        float rowHeight = 28;
        float startY = y + 44;

        for (int i = 0; i < ordered.Count; i++)
        {
            float rowY = startY + (i * rowHeight);
            var item = ordered[i];
            float barWidth = ((float)item.Value / maxCount) * maxBarWidth;

            canvas.FontColor = textColor;
            canvas.FontSize = 12;
            canvas.Font = Font.Default;
            canvas.DrawString(item.Key, padding + 14, rowY, labelWidth - 6, 20, HorizontalAlignment.Left, VerticalAlignment.Center);

            canvas.FillColor = IsDarkTheme ? Color.FromArgb("#52422E") : Color.FromArgb("#E8DCC4");
            canvas.FillRoundedRectangle(barStartX, rowY + 3, maxBarWidth, 14, 7);

            canvas.FillColor = palette[i % palette.Length];
            canvas.FillRoundedRectangle(barStartX, rowY + 3, Math.Max(10, barWidth), 14, 7);

            canvas.FontColor = textColor;
            canvas.FontSize = 12;
            canvas.Font = Font.DefaultBold;
            canvas.DrawString(item.Value.ToString(), barStartX + maxBarWidth + 6, rowY, countWidth, 20, HorizontalAlignment.Left, VerticalAlignment.Center);
        }
    }
}