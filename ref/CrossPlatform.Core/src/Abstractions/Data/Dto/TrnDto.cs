using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [ExcludeFromCodeCoverage]
    public class TrnDto : IDictionary<string, object>, ISerializable, IDeserializationCallback
    {
        private readonly Dictionary<string, object> _underlyingData = new Dictionary<string, object>();
        private readonly TrnDtoSettings _dtoSettings;

        /// <summary>
        /// TrnDto withTerranovaJsonDefaults
        /// </summary>
        public TrnDto()
            : this(TrnDtoSettings.Default)
        {
        }

        /// <summary>
        /// TrnDto
        /// </summary>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        public TrnDto(TrnDtoSettings dtoSettings)
        : this(new Dictionary<string, object>(), dtoSettings)
        {
        }

        /// <summary>
        /// TrnDto
        /// </summary>
        /// <param name="members">IDictionary string, object members</param>
        /// <param name="dtoSettings">TrnDtoSettings dtoSettings</param>
        public TrnDto(IDictionary<string, object> members, TrnDtoSettings dtoSettings)
        {
            _dtoSettings = dtoSettings;

            foreach (var member in members)
            {
                Add(member.Key, member.Value);
            }
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected TrnDto(SerializationInfo info, StreamingContext context)
        {
            _underlyingData.GetObjectData(info, context);
        }

        /// <summary>
        /// Index
        /// </summary>
        /// <param name="key">string key</param>
        /// <returns>object</returns>
        public object this[string key]
        {
            get { return _underlyingData[AdjustCasing(key)]; }
            set { _underlyingData[AdjustCasing(key)] = value; }
        }

        public bool TryGetValue(string key, out object value)
        {
            return _underlyingData.TryGetValue(AdjustCasing(key), out value);
        }

        public bool Contains(KeyValuePair<string, object> item)
        {
            return _underlyingData.Contains(item);
        }

        public bool ContainsKey(string key)
        {
            return _underlyingData.ContainsKey(AdjustCasing(key));
        }

        public void Add(string key, object value)
        {
            _underlyingData.Add(AdjustCasing(key), value);
        }

        public void Add(KeyValuePair<string, object> item)
        {
            Add(item.Key, item.Value);
        }

        public bool Remove(string key)
        {
            return _underlyingData.Remove(AdjustCasing(key));
        }

        public bool Remove(KeyValuePair<string, object> item)
        {
            return ((IDictionary<string, object>)_underlyingData).Remove(item);
        }

        public void Clear()
        {
            _underlyingData.Clear();
        }

        public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
        {
            ((IDictionary<string, object>)_underlyingData).CopyTo(array, arrayIndex);
        }

        public T ConvertTo<T>()
        {
            var json = this.SerializeAsJson(TrnJsonSettings.Legacy);
            T entity = json.DeserializeJson<T>(TrnJsonSettings.Legacy);
            return entity;
        }

        private string AdjustCasing(string value)
        {
            value = _dtoSettings.Json.IsCamelCase ? value.ToCamelCase() : value;
            return value;
        }

        public ICollection<string> Keys { get { return _underlyingData.Keys; } }

        public ICollection<object> Values { get { return _underlyingData.Values; } }

        public int Count { get { return _underlyingData.Count; } }

        public bool IsReadOnly => ((IDictionary<string, object>)_underlyingData).IsReadOnly;

        public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            return ((IDictionary<string, object>)_underlyingData).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IDictionary<string, object>)_underlyingData).GetEnumerator();
        }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            _underlyingData.GetObjectData(info, context);
        }

        public void OnDeserialization(object sender)
        {
            _underlyingData.OnDeserialization(sender);
        }
    }
}