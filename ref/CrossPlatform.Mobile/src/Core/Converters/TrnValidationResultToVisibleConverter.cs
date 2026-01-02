using System;
using System.Globalization;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Converters
{
    public class TrnValidationResultToVisibleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null)
                return false;

            if (!(value is TrnValidationResult vr))
                return false;

            return vr.Status != TrnValidationStatus.None;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
