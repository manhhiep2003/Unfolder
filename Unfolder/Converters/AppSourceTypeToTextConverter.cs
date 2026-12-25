using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using Unfolder.Enums;

namespace Unfolder.Converters
{
    public class AppSourceTypeToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
            CultureInfo culture) => value switch
            {
                AppSourceType.Registry64 => "HKLM 64-bit",
                AppSourceType.Registry32 => "HKLM 32-bit",
                AppSourceType.RegistryCurrentUser => "Current User",
                AppSourceType.MicrosoftStore => "Microsoft Store,",
                _ => value?.ToString() ?? string.Empty
            };

        public object ConvertBack(object value, Type targetType, object parameter,
            CultureInfo culture) => throw new NotSupportedException();
    }
}
