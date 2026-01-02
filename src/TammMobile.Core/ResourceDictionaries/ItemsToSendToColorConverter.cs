using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TammMobile.Core.App;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class ItemsToSendToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
          if (!(value is long))
                return null;

            if (((long)value) == 0)
                return (Color)Application.Current.Resources["AndroidEventInfoColor"];

            return (Color)Application.Current.Resources["AndroidEventWarningColor"];
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
