using System.Collections;
using System.Collections.Generic;
using Terranova.CrossPlatform.Mobile.MVVM.Common;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

namespace Terranova.CrossPlatform.Mobile.Core.Navigation
{
    public interface ITrnNavigationParameters : INavigationParameters, IDialogParameters
    {
        T TryGetValue<T>(string key);

        new ITrnNavigationParameters Add(string key, object value);

        NavigationMode GetNavigationMode();
    }

    public abstract class TrnNavigationParameters : ITrnNavigationParameters
    {
        private static readonly string PageNameKey = "PageName";

        public abstract NavigationMode GetNavigationMode();

        public string PageName
        {
            get => TryGetValue<string>(PageNameKey);
            set => Add(PageNameKey, value);
        }

        public abstract bool ContainsKey(string key);

        public abstract T GetValue<T>(string key);

        public abstract T TryGetValue<T>(string key);

        public abstract bool TryGetValue<T>(string key, out T value);

        public abstract IEnumerable<T> GetValues<T>(string key);

        public abstract ITrnNavigationParameters Add(string key, object value);

        void IParameters.Add(string key, object value)
        {
            Add(key, value);
        }

        public abstract int Count { get; }

        public abstract IEnumerable<string> Keys { get; }

        public abstract object this[string key] { get; }

        public abstract IEnumerator<KeyValuePair<string, object>> GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}