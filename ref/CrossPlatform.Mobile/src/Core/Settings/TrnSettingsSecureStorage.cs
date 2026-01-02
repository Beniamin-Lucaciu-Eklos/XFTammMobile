using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Xamarin.Essentials;

namespace Terranova.CrossPlatform.Mobile.Core.Settings
{
    public static class TrnSettingsSecureStorage
    {
        public static async Task<T> GetAsync<T>(string key)
        {
            string value = await SecureStorage.GetAsync(key).ConfigureAwait(false);
            return value.TryDeserializeJson<T>(TrnJsonSettings.Default, null);
        }

        public static Task SetAsync<T>(string key, T value) => SecureStorage.SetAsync(key, value.SerializeAsJson(TrnJsonSettings.Default));

        public static bool Remove(string key)
        {
            bool result = SecureStorage.Remove(key);
            return result;
        }
    }
}
