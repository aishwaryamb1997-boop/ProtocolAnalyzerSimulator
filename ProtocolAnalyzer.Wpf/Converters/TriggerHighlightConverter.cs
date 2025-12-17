using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ProtocolAnalyzer.Wpf.Converters
{
    public class TriggerHighlightConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isTrigger = value is bool b && b;

            return isTrigger
                ? new SolidColorBrush(Color.FromRgb(255, 69, 0))   // Orange-Red
                : new SolidColorBrush(Color.FromRgb(30, 30, 30));  // Dark background
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
