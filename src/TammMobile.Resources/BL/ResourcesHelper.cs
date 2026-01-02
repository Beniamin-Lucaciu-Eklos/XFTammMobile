using System.Globalization;

namespace TammMobile.Resources.BL
{
    public static class ResourcesHelper
    {
        public static string GetLocalizedDBDescription<T>(T enumEntry, CultureInfo culture)
        {
            return TammMobile.Resources.ResourcesHelper.GetLocalizedDBDescription(TammMobile.Resources.BL.Resources.ResourceManager, enumEntry, culture);
        }
    }
}
