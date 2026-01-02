using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TammMobile.Resources;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class DueDateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var dt = value as DateTime?;

            if (dt is not null)
                return $"{"General_DueDateAbbreviation".GetClientResource()} {dt.FormatAsUIDate("N.D.")}";
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
