namespace BionicFileAuthenticityChecker.Main;

using System.Globalization;
using System.Windows;
using System.Windows.Data;

[ValueConversion(typeof(CornerRadius), typeof(double))]
public class CornerRadiusToDoubleConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is CornerRadius cornerRadius
        ? cornerRadius.TopLeft
        : 0.0;
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => value is double doubleValue
        ? new CornerRadius(doubleValue)
        : new CornerRadius(0);
}