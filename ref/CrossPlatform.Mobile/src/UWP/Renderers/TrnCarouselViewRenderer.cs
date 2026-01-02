using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.UWP.Renderers;
using Windows.UI.Xaml;
using Xamarin.Forms;
using Xamarin.Forms.Platform.UWP;

[assembly: ExportRenderer(typeof(CarouselView), typeof(TrnCarouselViewRenderer))]
namespace Terranova.CrossPlatform.Mobile.UWP.Renderers
{
    public class TrnCarouselViewRenderer : CarouselViewRenderer
    {
        protected override void OnElementChanged(ElementChangedEventArgs<Xamarin.Forms.CarouselView> e)
        {
            base.OnElementChanged(e);

            try
            {
                if (e.NewElement is not null && Control is not null)
                    this.SizeChanged += OnSizeChanged;

                if (e.OldElement is not null && Control is not null)
                    this.SizeChanged -= OnSizeChanged;
            }
            catch (Exception ex)
            {
                //TMBL [CR] to understand the reason of the exception
                System.Diagnostics.Debug.WriteLine($"[{nameof(TrnCarouselViewRenderer)}] Error in OnElementChanged: {ex.Message}");
            }
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                if (Element is not null && Control is not null)
                {
                    var method = typeof(CarouselViewRenderer).GetMethod("InitialSetup", System.Reflection.BindingFlags.NonPublic
                        | System.Reflection.BindingFlags.Instance);
                    method?.Invoke(this, new object[] { sender, e });
                }
            }
            catch (Exception ex)
            {
                //TMBL [CR] to understand the reason of the exception
                System.Diagnostics.Debug.WriteLine($"[{nameof(TrnCarouselViewRenderer)}] Error in InitialSetup: {ex.Message}");
            }
        }

        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && Control is not null)
                {
                    Control.SizeChanged -= OnSizeChanged;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                //intentionally not rethrown
            }

            base.Dispose(disposing);
        }
    }
}
