using System.ComponentModel;
using Terranova.CrossPlatform.Mobile.UWP.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.UWP;

[assembly: ExportRenderer(typeof(Picker), typeof(TrnPickerRenderer))]
namespace Terranova.CrossPlatform.Mobile.UWP.Renderers
{
    public class TrnPickerRenderer : PickerRenderer
    {
        public static void Init() { }
        protected override void OnElementChanged(ElementChangedEventArgs<Picker> e)
        {
            base.OnElementChanged(e);

            if (Control is not null)
            {
                Control.BorderThickness = new Windows.UI.Xaml.Thickness(0);
                Control.Margin = new Windows.UI.Xaml.Thickness(0);
                Control.Padding = new Windows.UI.Xaml.Thickness(0);
                Control.Background = null;
                Control.Style = Windows.UI.Xaml.Application.Current.Resources["TrnPickerStyle"] as Windows.UI.Xaml.Style;
            }
        }

#pragma warning disable CS0169 // The field 'TrnPickerRenderer._background' is never used
        Windows.UI.Xaml.Media.Brush _background;
#pragma warning restore CS0169 // The field 'TrnPickerRenderer._background' is never used

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);
            if (e.PropertyName == Picker.IsEnabledProperty.PropertyName)
            {
                Control.Background = null;
            }

        }
    }

}
