using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Droid.Renderers
{
    public static class RenderersInitializer
    {
        public static void Initialize()
        {
            DependencyService.Register<CustomEditorRenderer>();
            DependencyService.Register<CustomEntryRenderer>();
            DependencyService.Register<CustomPickerRenderer>();
            DependencyService.Register<DatePickerRenderer>();
            DependencyService.Register<TrnTimeIntervalRenderer>();
            DependencyService.Register<TimePickerRenderer>();
            DependencyService.Register<TrnContentPageRenderer>();
            DependencyService.Register<TrnPickerViewRenderer>();
            DependencyService.Register<TrnSearchBarRenderer>();
            DependencyService.Register<TrnNavigationPageRenderer>();
        }
    }
}