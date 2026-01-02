using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Terranova.CrossPlatform.Mobile.Core.Data
{
    public class TrnValidationResultCollection<TResult> : IEnumerable, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly Dictionary<string, List<TrnValidationResult>> _results;

        public TrnValidationResultCollection(Dictionary<string, List<TrnValidationResult>> results)
        {
            _results = results;
        }

        public ReadOnlyCollection<TrnValidationResult> this[string propertyName]
        {
            get
            {
                _results.TryGetValue(propertyName, out List<TrnValidationResult> results);
                return results is not null ? new ReadOnlyCollection<TrnValidationResult>(results) : null;
            }
        }

        public void OnResultsChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs($"Item[{propertyName}]"));
        }

        public IEnumerator GetEnumerator() => _results.GetEnumerator();
    }
}