using Newtonsoft.Json;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [DataContract]
    [TrnJsonIncludePrivateFields]
    public abstract class TrnReadonlyFlagsDictionary<T>
    {
        [DataMember]
        [JsonProperty]
        [JsonInclude]
        protected Dictionary<T, bool> _flags { get; set; }

        /// <summary>
        /// TrnReadonlyFlagsDictionary
        /// </summary>
        protected TrnReadonlyFlagsDictionary()
            : this(null)
        {
        }

        protected TrnReadonlyFlagsDictionary(IEnumerable<T> items)
        {
            _flags = new Dictionary<T, bool>();
            items.Each(x => _flags.Add(x, false));
        }

        /// <summary>
        /// GetFlag
        /// gets the flag by the given key, if Enabled
        /// </summary>
        /// <param name="key">The key of the element.</param>
        /// <returns>gets bool flag if enabled</returns>
        public virtual bool GetFlag(T key)
        {
            return Enabled && Flags[key];
        }

        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public abstract bool Enabled { get; }

        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public virtual IReadOnlyDictionary<T, bool> Flags => _flags;

        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public IEnumerable<T> Keys => _flags.Keys;

        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public IEnumerable<bool> Values => _flags.Values;

        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public int Count => _flags.Count;

        public bool ContainsKey(T key)
        {
            return _flags.ContainsKey(key);
        }

        public IEnumerator<KeyValuePair<T, bool>> GetEnumerator()
        {
            return _flags.GetEnumerator();
        }
    }
}