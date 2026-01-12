using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SimpleVectorGraphicViewer.Services
{
    /// <summary>
    /// Converts Color to SolidColorBrush for contol color property binding One-Way.
    /// Currently in use for Canvas background. Fallback color is Light Gray
    /// Can be used for converting other value types in the future.
    /// </summary>
    public class ColorToSolidColorBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Color color)
                return new SolidColorBrush(color);

            return new SolidColorBrush(Colors.LightGray);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException("One-way converter. ConvertBack not supported.");
    }
}