using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Abstractions.Adapters
{
    public interface IListAdapter<T> : IEnumerable<T>
    {
        void Add(T item);

        void AddRange(IEnumerable<T> collection);

        void ClearAndAddRange(IEnumerable<T> collection);

        T FindLast(Predicate<T> match);

        int RemoveAll(Predicate<T> match);

        int Count { get; }
    }

    public class ListAdapter<T, TDerived> : IListAdapter<T>
        where TDerived : T
    {
        private readonly List<TDerived> _items;

        public ListAdapter(List<TDerived> items)
        {
            _items = items;
        }

        public void Add(T item) => _items.Add((TDerived)item);

        public void AddRange(IEnumerable<T> collection) => _items.AddRange(collection.Cast<TDerived>());

        public void ClearAndAddRange(IEnumerable<T> collection)
        {
            _items.Clear();
            AddRange(collection);
        }

        public T FindLast(Predicate<T> match) => _items.Cast<T>().ToList().FindLast(match);

        public int RemoveAll(Predicate<T> match)
        {
            Predicate<TDerived> filter = x => match.Invoke(x);
            return _items.RemoveAll(filter);
        }

        public int Count => _items.Count;

        public IEnumerator<T> GetEnumerator() => _items.Cast<T>().GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
