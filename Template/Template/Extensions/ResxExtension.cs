

namespace Terranova.CrossPlatform.Mobile.Template
{

    public static class ResxExtension
    {
        public static string GetClientResource(this string key)
        {
            return TemplateResourceManager.Instance.GetResource(key);
        }
    }
}

