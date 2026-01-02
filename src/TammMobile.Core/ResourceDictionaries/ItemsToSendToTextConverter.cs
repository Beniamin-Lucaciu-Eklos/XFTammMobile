using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TammMobile.Core.App;
using Xamarin.Forms;

namespace TammMobile.Core.ResourceDictionaries
{
    public class ItemsToSendToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
          if (!(value is long))
                return null;

            if (((long)value) == 0)
                return TammMobile.Resources.Client.Resources.DataArchiveSynchronizationCompleted; 

            return TammMobile.Resources.Client.Resources.DataArchiveSynchronizationToBeCompleted;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
