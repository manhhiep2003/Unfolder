using System.Globalization;
using System.Windows.Data;
using Unfolder.Enums;

namespace Unfolder.Converters
{
    public class HealthStatusToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
            CultureInfo culture) => value switch
            {
                AppHealthStatus.Healthy => "Working normally",
                AppHealthStatus.BrokenOrDeletedFolder => "Installation folder missing",
                AppHealthStatus.MissingInstallLocation => "Missing installation path",
                AppHealthStatus.BrokenUninstaller => "Uninstaller is broken",
                AppHealthStatus.Unknown => "Unknown",
                _ => value?.ToString() ?? string.Empty
            };

        public object ConvertBack(object value, Type targetType, object parameter,
            CultureInfo culture) => throw new NotSupportedException();
    }
}
