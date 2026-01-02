using System.Globalization;

namespace TammMobile.Resources.Common
{
    public static class ResourcesHelper
    {
        public static string GetLocalizedDBDescription<T>(T enumEntry, CultureInfo culture)
        {
            return TammMobile.Resources.ResourcesHelper.GetLocalizedDBDescription(TammMobile.Resources.Common.Resources.ResourceManager, enumEntry, culture);
        }
    }
}
