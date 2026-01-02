using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TammMobile.Resources
{
    [ContentProperty("Key")]
    public class TrnLocalizeExtension : IMarkupExtension
    {
        //Do not use this
        //private const string BusinessDictionaryName = "BL.Resources";
        private const string ClientDictionaryName = "Client.Resources";

        public static readonly Assembly ResourcesAssembly = typeof(TammMobile.Resources.ResourcesHelper).GetTypeInfo().Assembly;
        public static readonly string ResourcesAssemblyName = ResourcesAssembly.GetName().Name;

        public TrnLocalizeExtension()
        {
            // _ci = DependencyService.Get<ILocalize>().GetCurrentCultureInfo();
        }

        public object ProvideValue(IServiceProvider serviceProvider)
        {
            var translation = GetText(Dictionary, Key, Thread.CurrentThread.CurrentCulture);
            return translation;
        }

        //Do not use this
        //public static string GetBusinessResource(string key)
        //{
        //    return GetText(BusinessDictionaryName, key);
        //}

        public static string GetClientResource(string key)
        {
            return GetClientResource(key, CultureInfo.CurrentCulture);
        }

        public static string GetClientResource(string key, CultureInfo ci)
        {
            return GetText(ClientDictionaryName, key, ci);
        }

        public static string GetText(string dictionary, string key, CultureInfo ci)
        {
            if (string.IsNullOrWhiteSpace(dictionary) || string.IsNullOrWhiteSpace(key))
                return string.Empty;

            ResourceManager resmgr = new ResourceManager($"{ResourcesAssemblyName}.{dictionary}", ResourcesAssembly);

            var translation = resmgr.GetString(key, ci);

            if (translation == null)
            {
#if  DEBUG_TEST_FEATURES
                throw new ArgumentException($"Key '{key}' was not found in resources '{ResourcesAssemblyName}.{dictionary}' for culture '{ci.Name}'");
#else
                translation = key; // returns the key, which gets displayed to the user
#endif
            }

            return translation;
        }

        public string Key { get; set; }

        public string Dictionary { get; set; }
    }

    public static class TrnLocalizeExtensions
    {
        //Do not use this
        //public static string GetBusinessResource(this string key)
        //{
        //    return TrnLocalizeExtension.GetBusinessResource(key);
        //}

        public static string GetClientResource(this string key)
        {
            return TrnLocalizeExtension.GetClientResource(key);
        }

        public static string GetClientResource(this string key, CultureInfo ci)
        {
            return TrnLocalizeExtension.GetClientResource(key, ci);
        }
    }
}