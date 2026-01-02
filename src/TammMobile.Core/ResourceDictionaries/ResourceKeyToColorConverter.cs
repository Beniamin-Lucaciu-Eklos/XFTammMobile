using System;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class ResourceKeyToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string resourceKey = value?.ToString();
            return !resourceKey.IsNullOrEmpty() ? (Color)Xamarin.Forms.Application.Current.Resources[resourceKey] : Color.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
