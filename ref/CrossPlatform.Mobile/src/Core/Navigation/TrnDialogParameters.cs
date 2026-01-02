using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using System.Collections.Generic;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

namespace Terranova.CrossPlatform.Mobile.Core.Navigation
{
    public class TrnDialogParameters : TrnNavigationParameters
    {
        protected readonly IDialogParameters _internalParameters;

        public TrnDialogParameters()
            : this(new DialogParameters())
        {
        }

        public TrnDialogParameters(string query)
           : this(new DialogParameters(query))
        {
        }

        public TrnDialogParameters(IDialogParameters parameters)
        {
            _internalParameters = parameters;
        }

        public override bool ContainsKey(string key) => _internalParameters.ContainsKey(key);

        public override T GetValue<T>(string key) => _internalParameters.GetValue<T>(key);

        public override IEnumerable<T> GetValues<T>(string key) => _internalParameters.GetValues<T>(key);

        public override T TryGetValue<T>(string key) => _internalParameters.TryGetValue(key, out T value) ? value : default;

        public override bool TryGetValue<T>(string key, out T value) => _internalParameters.TryGetValue<T>(key, out value);

        public override object this[string key] => _internalParameters.GetValue<object>(key);

        public override ITrnNavigationParameters Add(string key, object value)
        {
            _internalParameters.Add(key, value);
            return this;
        }

        public override IEnumerable<string> Keys => _internalParameters.Keys;

        public override int Count => _internalParameters.Count;

        public override IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            return _internalParameters.GetEnumerator();
        }

        public override NavigationMode GetNavigationMode() => NavigationMode.New;
    }
}