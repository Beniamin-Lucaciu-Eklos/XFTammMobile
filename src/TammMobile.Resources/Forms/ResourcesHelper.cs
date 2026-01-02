using System.Globalization;

namespace TammMobile.Resources.Forms
{
    public static class ResourcesHelper
    {
        public static string GetLocalizedDBDescription<T>(T enumEntry, CultureInfo culture)
        {
            return TammMobile.Resources.ResourcesHelper.GetLocalizedDBDescription(TammMobile.Resources.Forms.Resources.ResourceManager, enumEntry, culture);
        }
    }
}
