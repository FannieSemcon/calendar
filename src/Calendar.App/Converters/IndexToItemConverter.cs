using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Calendar.App.Converters;

/// <summary>
/// Picks an item from the array given as ConverterParameter, using the bound integer as index.
/// Used to give each weekday its own pastel colour.
/// </summary>
public sealed class IndexToItemConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int index && parameter is Array items && items.Length > 0)
        {
            return items.GetValue(Math.Abs(index) % items.Length);
        }

        return DependencyProperty.UnsetValue;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
