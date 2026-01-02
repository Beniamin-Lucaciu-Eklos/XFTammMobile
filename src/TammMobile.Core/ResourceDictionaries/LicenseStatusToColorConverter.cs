using System;
using System.Globalization;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class LicenseStatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            switch ((TammMobileLicenseStatus)value)
            {
                case TammMobileLicenseStatus.Requested:
                    return (Color)Application.Current.Resources["AndroidEventWarningColor"];
                case TammMobileLicenseStatus.Active:
                    return (Color)Application.Current.Resources["AndroidEventInfoColor"];
                case TammMobileLicenseStatus.Expired:
                    return (Color)Application.Current.Resources["AndroidEventWarningColor"];
                case TammMobileLicenseStatus.Absent:
                    return (Color)Application.Current.Resources["AndroidEventErrorColor"];
            }
            return (Color)Application.Current.Resources["BgButtonDisabledColor"]; ;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}