using System;
using System.Globalization;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Converters
{
    public class TrnInverseBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !((bool)value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }
    }
}
