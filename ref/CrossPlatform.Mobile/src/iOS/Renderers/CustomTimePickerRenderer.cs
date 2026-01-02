using UIKit;
using Xamarin.Forms;
using Xamarin.Forms.Platform.iOS;

namespace Terranova.CrossPlatform.Mobile.iOS.Renderers
{
    public class CustomTimePickerRenderer : TimePickerRenderer
    {
        protected override void OnElementChanged(ElementChangedEventArgs<TimePicker> e)
        {
            base.OnElementChanged(e);
            if (e.OldElement is null)
            {
                Control.Background = null;
                Control.BorderStyle = UITextBorderStyle.None;
                var inputView = Control.InputView as UIDatePicker;
            }
        }
    }
}

