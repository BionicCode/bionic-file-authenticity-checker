namespace BionicFileAuthenticityChecker.Main;

using System.Security.Cryptography;
using System.Windows.Data;
using BionicCode.Utilities.Net;

[ValueConversion(typeof(HashAlgorithmName), typeof(string))]
public class HashAlgorithmNameToDisplayNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        ArgumentNullExceptionAdvanced.ThrowIfNull(value);
        ArgumentExceptionAdvanced.ThrowIfNotEqualsType(value.GetType(), typeof(HashAlgorithmName));

        HashAlgorithmName hashAlgorithmName = (HashAlgorithmName)value;
        if (HashAlgorithmNames.DisplayNameTable.TryGetValue(hashAlgorithmName, out string? displayName))
        {
            return displayName;
        }

        throw new NotSupportedException($"Cannot convert hash algorithm name '{hashAlgorithmName}' to display name.");
    }

    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        ArgumentNullExceptionAdvanced.ThrowIfNull(value);
        ArgumentExceptionAdvanced.ThrowIfNotEqualsType(value.GetType(), typeof(string));

        string displayName = (string)value;
        if (HashAlgorithmNames.ReverseDisplayNameTable.TryGetValue(displayName, out HashAlgorithmName hashAlgorithmName))
        {
            return hashAlgorithmName;
        }

        throw new NotSupportedException($"Cannot convert back from display name '{displayName}' to hash algorithm name.");
    }
}

