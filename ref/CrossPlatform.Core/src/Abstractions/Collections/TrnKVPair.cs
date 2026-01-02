using System;
using System.Runtime.Serialization;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [DataContract]
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface)]
    public class TrnKVPair<K, T>
    {
        /// <summary>
        /// TrnKVPair
        /// </summary>
        public TrnKVPair()
        {
        }

        /// <summary>
        /// TrnKVPair
        /// </summary>
        /// <param name="key">K key</param>
        /// <param name="value">T value</param>
        public TrnKVPair(K key, T value)
        {
            Key = key;
            Value = value;
        }

        /// <summary>
        /// Key
        /// </summary>
        [DataMember]
        public K Key { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        [DataMember]
        public T Value { get; set; }

        /// <summary>
        /// ToString
        /// </summary>
        /// <returns>Key:{KeyValue}|Value:{ValueVal}</returns>
        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Key), Key).Add(nameof(Value), Value);
        }
    }
}