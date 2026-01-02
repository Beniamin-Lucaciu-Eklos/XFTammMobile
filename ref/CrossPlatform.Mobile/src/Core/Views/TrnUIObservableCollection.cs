using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Terranova.CrossPlatform.Mobile.Core.Views
{
    public class TrnUIObservableCollection<T> : ObservableCollection<TrnUIValue<T>>
    {
        public void Add(T item, string description)
        {
            Add(new TrnUIValue<T>(item, description));
        }

        public void ClearAndAddRange(IEnumerable<T> source, Func<T, string> description)
        {
            Clear();

            foreach (T item in source)
            {
                Add(item, description(item));
            }
        }
    }
}
