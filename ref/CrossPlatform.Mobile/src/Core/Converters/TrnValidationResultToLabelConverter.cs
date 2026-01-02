using System;
using System.Globalization;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Converters
{
    public class TrnValidationResultToLabelConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is TrnValidationResult vr))
                return null;

            if (!string.IsNullOrEmpty(vr.Label))
                return vr.Label;

            switch (vr.Status)
            {
                case TrnValidationStatus.Mandatory:
                    return "!";

                case TrnValidationStatus.Ok:
                    return "ok";

                case TrnValidationStatus.Error:
                    return "-";

                case TrnValidationStatus.Warning:
                    return "-";

                case TrnValidationStatus.Different:
                    return "/";

                case TrnValidationStatus.Unknown:
                    return "?";

                default:
                    return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}