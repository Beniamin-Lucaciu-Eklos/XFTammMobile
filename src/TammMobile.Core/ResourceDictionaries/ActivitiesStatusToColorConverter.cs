using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TammMobile.Core.Data;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class ActivitiesStatusToColorConverter : IMultiValueConverter
    {


        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is not null && values[1] is not null)
            {
                DbMassiveWorkForceDataReadingOrder _order = values[0] is DbMassiveWorkForceDataReadingOrder ? (DbMassiveWorkForceDataReadingOrder)values[0] : (DbMassiveWorkForceDataReadingOrder)values[1];
                IList<DbWorkForceDataReadingActivity> _activities = values[0] is IList<DbWorkForceDataReadingActivity> ? (IList<DbWorkForceDataReadingActivity>)values[0] : (IList<DbWorkForceDataReadingActivity>)values[1];

                var percentage = _activities.Where(a => a.Status != WorkForceDataReadingActivityStatus.NotCompleted).Count() * 100 / _activities.Count;

                if (percentage >= _order.PercentageCompletionThreshold)
                    return (Color)Application.Current.Resources["AndroidEventInfoColor"];
                else if (percentage > 0.0)
                    return (Color)Application.Current.Resources["AndroidYellowColor"];
                return Color.White;
            }
            return Color.White;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

