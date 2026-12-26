namespace BionicFileAuthenticityChecker.Main;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using BionicCode.Utilities.Net;

[ValueConversion(typeof(ChecksumEntry), typeof(string))]
class ChecksumEntryToHashConverter : IValueConverter
{
    private static readonly FileAuthenticator s_fileAuthenticator = new();
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        ArgumentExceptionAdvanced.ThrowIfNotEqualsType<ChecksumEntry>(value);
        return ((ChecksumEntry)value).Hash;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}
