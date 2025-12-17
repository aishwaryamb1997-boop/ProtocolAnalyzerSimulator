using System;
using System.Globalization;
using System.Windows.Data;

namespace ProtocolAnalyzer.Wpf.Converters
{
    public class TriggerFlagTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is bool b && b ? "[TRIGGER]" : string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
