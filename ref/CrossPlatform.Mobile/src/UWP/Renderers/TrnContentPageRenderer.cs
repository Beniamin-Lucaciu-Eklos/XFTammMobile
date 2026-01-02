using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.CrossPlatform.Mobile.UWP.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.UWP;

[assembly: ExportRenderer(typeof(TrnContentPage), typeof(TrnContentPageRenderer))]
namespace Terranova.CrossPlatform.Mobile.UWP.Renderers
{
    public class TrnContentPageRenderer : PageRenderer
    {
        protected override void OnElementChanged(ElementChangedEventArgs<Page> e)
        {
            base.OnElementChanged(e);

            if (e.NewElement is not null)
                ((TrnContentPage)Element).Load();
            //if (Element is not null)
            //    Loaded += PageLoaded;
        }

        //private void PageLoaded(object sender, Windows.UI.Xaml.RoutedEventArgs e)
        //{
        //    Loaded -= PageLoaded;

        //    ((TrnContentPage)Element).Load();
        //}
    }
}
