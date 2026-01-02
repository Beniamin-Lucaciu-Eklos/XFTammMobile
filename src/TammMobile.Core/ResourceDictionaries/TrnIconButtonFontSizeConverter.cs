using System;
using System.Globalization;
using Terranova.CrossPlatform.Mobile.Core.Helpers;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class TrnIconButtonFontSizeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var defaultButtonFontSize = FontHelper.DefaultIconButtonFontSize;
            return defaultButtonFontSize;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
