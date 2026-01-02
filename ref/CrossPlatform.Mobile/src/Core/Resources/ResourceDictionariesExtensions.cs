using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries
{
    public static class ResourceDictionariesExtensions
    {
        public static void SetItem<T>(this ResourceDictionary dictionary, string key, T value)
        {
            dictionary.Remove(key);
            dictionary.Add(key, value);
        }
    }
}
