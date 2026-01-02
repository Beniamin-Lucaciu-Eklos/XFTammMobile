//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Collections.ObjectModel;
//using System.Linq;
//using System.Runtime.Serialization;
//using System.Text;

//namespace Terranova.CrossPlatform.Core.Abstractions
//{
//    public class TrnKVPairCollection<TKey, TValue> : IEnumerable<TrnKVPair<TKey, TValue>>, IEnumerable
//    {
//        //private readonly Collection<TrnKVPair<TKey, TValue>> _underlyingData = new Collection<TrnKVPair<TKey, TValue>>();
//        private readonly Dictionary<TKey, TrnKVPair<TKey, TValue>> _underlyingDictionary = new Dictionary<TKey, TrnKVPair<TKey, TValue>>();
//        private readonly ICollection<TrnKVPair<TKey, TValue>> _underlyingCollection;

//        public TrnKVPairCollection()
//        {
//            _underlyingCollection = (ICollection<TrnKVPair<TKey, TValue>>)_underlyingDictionary;
//        }


//        public TValue this[TKey key]
//        {
//            get { return _underlyingDictionary[key].Value; }
//            set { _underlyingDictionary[key].Value = value; }
//        }

//        public TValue? TryGetValue(TKey key, out TValue value)
//        {
//            return _underlyingDictionary.TryGetValue(key, out value);
//        }

//        public bool Contains(TrnKVPair<TKey, TValue> item)
//        {
//            a.co
//                return _underlyingData.Contains(item);
//        }

//        public bool ContainsKey(TKey key)
//        {
//            return _underlyingData.Any(x => x.Key == key);
//        }

//        public void Add(TKey key, TValue value)
//        {
//            _underlyingData.Add(key, value);
//        }

//        public void Add(TrnKVPair<TKey, TValue> item)
//        {
//            Add(item.Key, item.Value);
//        }

//        public bool Remove(TKey key)
//        {
//            var item = _underlyingData.r
//            return _underlyingData.Remove(key);
//        }

//        public bool Remove(TrnKVPair<TKey, TValue> item)
//        {
//            return ((IDictionary<TKey, TValue>)_underlyingData).Remove(item);
//        }

//        public void Clear()
//        {
//            _underlyingData.Clear();
//        }

//        public int Count { get { return _underlyingData.Count; } }

//        public IEnumerator<TrnKVPair<TKey, TValue>> GetEnumerator()
//        {
//            return _underlyingData.GetEnumerator();
//        }

//        IEnumerator IEnumerable.GetEnumerator()
//        {
//            return _underlyingData.GetEnumerator();
//        }
//    }
//}