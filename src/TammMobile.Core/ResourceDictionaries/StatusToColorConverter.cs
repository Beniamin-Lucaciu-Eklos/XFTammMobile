using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TammMobile.Core.Data;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is WorkForceActivityStatus)
            {

                switch ((WorkForceActivityStatus)value)
                {
                    case WorkForceActivityStatus.New:
                        return Color.White;
                    case WorkForceActivityStatus.Completed:
                        return (Color)Application.Current.Resources["AndroidEventInfoColor"];
                    case WorkForceActivityStatus.Failed:
                        return (Color)Application.Current.Resources["AndroidEventErrorColor"];
                    case WorkForceActivityStatus.WithDrawal:
                        return (Color)Application.Current.Resources["AndroidEventWarningColor"];
                }
            }
            else if (value is DbMassiveWorkForceDataReadingOrder)
            {
                switch ((MassiveWorkForceDataReadingOrderStatus)value)
                {
                    case MassiveWorkForceDataReadingOrderStatus.New:
                        return Color.White;
                    case MassiveWorkForceDataReadingOrderStatus.Completed:
                        return (Color)Application.Current.Resources["AndroidEventInfoColor"];
                    case MassiveWorkForceDataReadingOrderStatus.Failed:
                        return (Color)Application.Current.Resources["AndroidEventErrorColor"];
                    case MassiveWorkForceDataReadingOrderStatus.Cancelled:
                        return (Color)Application.Current.Resources["AndroidEventWarningColor"];
                }
            }
            else if (value is WorkForceDataReadingActivityStatus)
            {
                switch ((WorkForceDataReadingActivityStatus)value)
                {
                    case WorkForceDataReadingActivityStatus.NotCompleted:
                        return (Color)Application.Current.Resources["AndroidEventErrorColor"];
                    case WorkForceDataReadingActivityStatus.Completed:
                        return (Color)Application.Current.Resources["AndroidEventInfoColor"];
                    case WorkForceDataReadingActivityStatus.CompletedWithErrors:
                        return (Color)Application.Current.Resources["AndroidEventWarningColor"];
                }
            }
            return Color.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
