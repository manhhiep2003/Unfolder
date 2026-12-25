using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using Unfolder.Enums;

namespace Unfolder.Converters
{
    public class HealthStatusToBrushConverter : IValueConverter
    {
        private static readonly Brush HealthyBrush = Create(0x16, 0xA3, 0x4A);
        private static readonly Brush BrokenBrush = Create(0xDC, 0x26, 0x26);
        private static readonly Brush WarningBrush = Create(0xD9, 0x77, 0x06);
        private static readonly Brush UnknownBrush = Create(0x6B, 0x72, 0x80);

        private static Brush Create(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }

        public object Convert(object value, Type targetType, object parameter,
            CultureInfo culture) => value switch
            {
                AppHealthStatus.Healthy => HealthyBrush,
                AppHealthStatus.BrokenOrDeletedFolder => BrokenBrush,
                AppHealthStatus.MissingInstallLocation => WarningBrush,
                AppHealthStatus.BrokenUninstaller => WarningBrush,
                _ => UnknownBrush
            };

        public object ConvertBack(object value, Type targetType, object parameter,
            CultureInfo culture) => throw new NotSupportedException();
    }
}
