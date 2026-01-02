using System;
using System.Globalization;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class TrnDateNoNullConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var dt = value as DateTime?;
            return dt.FormatAsUIDate("N.D.");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
