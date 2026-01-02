using System.Globalization;

namespace TammMobile.Resources
{
    public static class ResourcesHelper
    {
        public static string GetResourceString(string resourceKey)
        {
            return GetResourceString(resourceKey, CultureInfo.CurrentCulture);
        }

        public static string GetResourceString(string resourceKey, CultureInfo culture)
        {
            return Client.Resources.ResourceManager.GetString(resourceKey, culture);
        }

        public static string GetMaskResource(string resourceKey, params object[] args)
        {
            return GetMaskResource(resourceKey, CultureInfo.CurrentCulture, args);
        }

        public static string GetMaskResource(string resourceKey, CultureInfo ci, params object[] args)
        {
            return string.Format(ci, GetResourceString(resourceKey), args);
        }

        public static string GetLocalizedDBDescription<T>(T enumEntry, CultureInfo culture = null)
        {
            return GetLocalizedDBDescription(Client.Resources.ResourceManager, enumEntry, culture);
        }

        public static string GetLocalizedDBDescription<T>(System.Resources.ResourceManager resourceManager, T enumEntry, CultureInfo culture)
        {
            return GetLocalizedDBDescription(resourceManager, enumEntry, null, culture);
        }

        public static string GetLocalizedDBDescription<T>(T enumEntry, string tag)
        {
            return GetLocalizedDBDescription(Client.Resources.ResourceManager, enumEntry, tag, null);
        }

        public static string GetLocalizedDBDescription<T>(System.Resources.ResourceManager resourceManager, T enumEntry, string tag, CultureInfo culture)
        {
            string outputTag = string.IsNullOrWhiteSpace(tag) ? null : string.Format("_{0}", tag);
            string resourceName = string.Format("{0}_{1}{2}", typeof(T).Name, enumEntry.ToString(), outputTag);
            return resourceManager.GetString(resourceName, culture ?? CultureInfo.CurrentCulture);
        }

        public static string GetConstantResource(string constantName, string constantValue)
        {
            string resource = GetConstantResource(constantName, constantValue, null);
            return resource;
        }

        public static string GetConstantResource(string constantName, string constantValue, string constantTag)
        {
            string resourceName = $"{constantName}_{constantValue}";
            if (!string.IsNullOrEmpty(constantTag))
                resourceName = $"{resourceName}_{constantTag}";

            string resource = GetResourceString(resourceName);
            if (!string.IsNullOrEmpty(resource))
                return resource;

            return null;
        }
    }
}
