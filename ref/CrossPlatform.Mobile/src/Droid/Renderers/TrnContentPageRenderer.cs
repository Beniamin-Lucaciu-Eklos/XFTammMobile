using Android.Content;
using Android.Views;
using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.CrossPlatform.Mobile.Droid.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(TrnContentPage), typeof(TrnContentPageRenderer))]
namespace Terranova.CrossPlatform.Mobile.Droid.Renderers
{
    public class TrnContentPageRenderer : PageRenderer
    {
        private bool _loaded = false;

        public TrnContentPageRenderer(Context context)
            : base(context)
        {
        }

        public override bool OnInterceptTouchEvent(MotionEvent ev)
        {
            try
            {
                if (ev?.Action == MotionEventActions.Up)
                {
                    var page = Element as TrnContentPage;
                    if (page.IsEnabled && page.IsEnabledTrackTouch)
                        page.TouchCount += 1;
                    else
                        page.TouchCount = 0;
                }

                return base.OnInterceptTouchEvent(ev);
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        protected override void OnElementChanged(ElementChangedEventArgs<Page> e)
        {
            try
            {
                base.OnElementChanged(e);

                if (Element is not null)
                {
                    EventHandler ehGlobalLayout = null;
                    ehGlobalLayout = async delegate
                    {
                        Xamarin.Essentials.Platform.CurrentActivity.Window.DecorView.RootView.ViewTreeObserver.GlobalLayout -= ehGlobalLayout;

                        await Task.Delay(100);

                        if (_loaded)
                            return;

                        if (Element is TrnContentPage page)
                        {
                            page.Load();
                            _loaded = true;
                        }
                    };

                    Xamarin.Essentials.Platform.CurrentActivity.Window.DecorView.RootView.ViewTreeObserver.GlobalLayout += ehGlobalLayout;
                }
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }
    }
}