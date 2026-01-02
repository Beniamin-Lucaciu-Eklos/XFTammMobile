using System;
using System.Globalization;
using System.IO;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Converters
{
    public class TrnBase64ToImageSourceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                var base64 = value.ToString();
                var bytes = System.Convert.FromBase64String(base64);
                using (var ms = new MemoryStream(bytes))
                    return ImageSource.FromStream(() => ms);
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
