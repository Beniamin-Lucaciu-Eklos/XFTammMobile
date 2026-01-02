using System;
using System.Globalization;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Converters
{
    public class TrnPercentageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var val = System.Convert.ToDouble(value);
                var perc = System.Convert.ToDouble(parameter);
                return val * perc / 100;
            }
            catch (Exception ex)
            {
                _ = ex;
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }
    }
}