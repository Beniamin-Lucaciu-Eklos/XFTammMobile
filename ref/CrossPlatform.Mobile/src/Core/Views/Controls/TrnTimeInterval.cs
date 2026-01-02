using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public class TrnTimeInterval : TrnTimePicker
    {
        public static readonly BindableProperty IsHoursVisibleProperty = BindableProperty.Create(nameof(IsHoursVisible), typeof(bool), typeof(TrnValidatedIntervalPicker), true);

        public static readonly BindableProperty IsSecondsVisibleProperty = BindableProperty.Create(nameof(IsSecondsVisible), typeof(bool), typeof(TrnValidatedIntervalPicker), true);

        public bool IsHoursVisible
        {
            get { return (bool)GetValue(IsHoursVisibleProperty); }
            set { SetValue(IsHoursVisibleProperty, value); }
        }

        public bool IsSecondsVisible
        {
            get { return (bool)GetValue(IsSecondsVisibleProperty); }
            set { SetValue(IsSecondsVisibleProperty, value); }
        }
    }
}
