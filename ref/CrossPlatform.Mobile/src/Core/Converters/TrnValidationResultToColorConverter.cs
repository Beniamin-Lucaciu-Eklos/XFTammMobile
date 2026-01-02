using System;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Converters
{
    public class TrnValidationResultToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is TrnValidationResult vr))
                return Color.Transparent;

            string key;

            switch (vr.Status)
            {
                case TrnValidationStatus.Ok:
                    key = Colors.ValidationStatusOkColorKey;
                    break;

                case TrnValidationStatus.Warning:
                    key = Colors.ValidationStatusWarningColorKey;
                    break;

                case TrnValidationStatus.Different:
                    key = Colors.ValidationStatusWarningColorKey;
                    break;

                case TrnValidationStatus.Mandatory:
                case TrnValidationStatus.Error:
                    key = Colors.ValidationStatusErrorColorKey;
                    break;

                case TrnValidationStatus.Unknown:
                    key = Colors.ValidationStatusUnknownColorKey;
                    break;

                default:
                    key = null;
                    break;
            }

            return !key.IsNullOrEmpty() ? (Color)Xamarin.Forms.Application.Current.Resources[key] : Color.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}