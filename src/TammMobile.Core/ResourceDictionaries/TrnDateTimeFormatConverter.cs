using System;
using System.Globalization;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class TrnDateFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var dt = value as DateTime?;
            return dt.FormatAsUIDate();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
