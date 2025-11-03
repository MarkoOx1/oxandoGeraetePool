using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace oxandoGeraetePool.Converters
{
    public class InternExternColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isIntern)
            {
                return isIntern
                    ? Color.FromArgb("#2E2E2E")  // intern
                    : Color.FromArgb("#B71559"); // extern
            }
            return Colors.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
