using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.UWP.Renderers
{
    public static class RenderersInitializer
    {
        public static void Initialize()
        {
            DependencyService.Register<BorderlessEntryRenderer>();
            DependencyService.Register<RingActivityIndicatorRenderer>();
            DependencyService.Register<DatePickerRenderer>();
            DependencyService.Register<TimePickerRenderer>();
            DependencyService.Register<TrnContentPageRenderer>();
            DependencyService.Register<TrnPickerRenderer>();
            DependencyService.Register<TrnCarouselViewRenderer>();

            var styles = new Windows.UI.Xaml.ResourceDictionary();
            styles.Source = new System.Uri("ms-appx:///Terranova.CrossPlatform.Mobile.UWP/Styles/CoreStyles.xaml");
            Windows.UI.Xaml.Application.Current.Resources.MergedDictionaries.Add(styles);
        }
    }
}