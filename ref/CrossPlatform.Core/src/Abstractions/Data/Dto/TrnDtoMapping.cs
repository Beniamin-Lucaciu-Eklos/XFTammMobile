using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public abstract class TrnMapActions<TKey, TSource, TTarget> : IReadOnlyDictionary<TKey, Action<TSource, TTarget>>
    {
        private readonly IReadOnlyDictionary<TKey, Action<TSource, TTarget>> _map;

        protected TrnMapActions()
        {
            _map = new ReadOnlyDictionary<TKey, Action<TSource, TTarget>>(GetActions());
        }

        protected abstract IDictionary<TKey, Action<TSource, TTarget>> GetActions();

        public IEnumerable<TKey> Keys => _map.Keys;

        public IEnumerable<Action<TSource, TTarget>> Values => _map.Values;

        public int Count => _map.Count;

        public Action<TSource, TTarget> this[TKey key] => _map[key];

        public bool ContainsKey(TKey key)
        {
            return _map.ContainsKey(key);
        }

        public bool TryGetValue(TKey key, out Action<TSource, TTarget> value)
        {
            return _map.TryGetValue(key, out value);
        }

        public IEnumerator<KeyValuePair<TKey, Action<TSource, TTarget>>> GetEnumerator()
        {
            return _map.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _map.GetEnumerator();
        }
    }

    public abstract class TrnMapFunctions<TKey, TSource, TTarget> : IReadOnlyDictionary<TKey, Func<TSource, TTarget>>
    {
        private readonly IReadOnlyDictionary<TKey, Func<TSource, TTarget>> _map;

        protected TrnMapFunctions()
        {
            _map = new ReadOnlyDictionary<TKey, Func<TSource, TTarget>>(GetFunctions());
        }

        protected abstract IDictionary<TKey, Func<TSource, TTarget>> GetFunctions();

        public IEnumerable<TKey> Keys => _map.Keys;

        public IEnumerable<Func<TSource, TTarget>> Values => _map.Values;

        public int Count => _map.Count;

        public Func<TSource, TTarget> this[TKey key] => _map[key];

        public bool ContainsKey(TKey key)
        {
            return _map.ContainsKey(key);
        }

        public bool TryGetValue(TKey key, out Func<TSource, TTarget> value)
        {
            return _map.TryGetValue(key, out value);
        }

        public IEnumerator<KeyValuePair<TKey, Func<TSource, TTarget>>> GetEnumerator()
        {
            return _map.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _map.GetEnumerator();
        }
    }
}
