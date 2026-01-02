using Terranova.CrossPlatform.Mobile.iOS.Renderers;
using UIKit;
using Xamarin.Forms;
using Xamarin.Forms.Platform.iOS;

[assembly: ExportRenderer(typeof(DatePicker), typeof(CustomDatePickerRenderer))]
namespace Terranova.CrossPlatform.Mobile.iOS.Renderers
{
    public class CustomDatePickerRenderer: DatePickerRenderer
	{
        protected override void OnElementChanged(ElementChangedEventArgs<DatePicker> e)
        {
            base.OnElementChanged(e);
            if (e.OldElement is null)
            {
                Control.Background = null;
                Control.BorderStyle = UITextBorderStyle.None;
            }
        }
    }
}

