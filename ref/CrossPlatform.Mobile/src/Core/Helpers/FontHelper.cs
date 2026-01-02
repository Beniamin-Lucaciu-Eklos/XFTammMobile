using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Helpers
{
    public static class FontHelper
    {
        public static double DefaultIconLabelFontSize => Device.RuntimePlatform == Device.Android
            ? Device.GetNamedSize(NamedSize.Large, typeof(Label))
              : Device.GetNamedSize(NamedSize.Small, typeof(Label));

        public static double DefaultIconButtonFontSize => Device.RuntimePlatform == Device.Android
            ? Device.GetNamedSize(NamedSize.Large, typeof(Label))
              : Device.GetNamedSize(NamedSize.Small, typeof(Label));
    }
}
