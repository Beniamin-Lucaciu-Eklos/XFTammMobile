using System.ComponentModel;
using System.Linq;
using TammMobile.UI.Effects;
using Terranova.CrossPlatform.Mobile.Core.Effects;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Windows.UI.Xaml.Controls;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Platform.UWP;

[assembly: ResolutionGroupName("TammMobile")]
[assembly: ExportEffect(typeof(TooltipPlatformEffect), nameof(TooltipEffect))]
namespace TammMobile.UI.Effects
{
    [Preserve]
    public class TooltipPlatformEffect : PlatformEffect
    {
        private ToolTip _tooltip;
        
        protected override void OnAttached()
        {
            var view = Control ?? Container;

            var element = Element as TrnValidationControl ;

            _tooltip = new ToolTip();
            if (element is not null && element.Error is not null )
                _tooltip.Content = element.Error.Message;
 
            ToolTipService.SetToolTip(view, _tooltip);

            //var effect = Element.Effects.OfType<TooltipEffect>().FirstOrDefault();
            //if (!string.IsNullOrWhiteSpace(effect?.Tooltip) && view is not null)
            //{
            //
            //}
        }

        protected override void OnDetached()
        {

        }

        protected override void OnElementPropertyChanged(PropertyChangedEventArgs args)
        {
            base.OnElementPropertyChanged(args);
            switch (args.PropertyName)
            {
                case "Results":
                    var element = Element as TrnValidationControl;
                    if (element is not null && element.Error is not null )
                        _tooltip.Content = element.Error.Message;
                    break;
            }
        }
    }
}