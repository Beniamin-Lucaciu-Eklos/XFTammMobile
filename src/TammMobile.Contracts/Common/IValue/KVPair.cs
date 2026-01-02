using TammMobile.Common.Extensions;

namespace TammMobile.Common.IValue
{
    public class KVPair<K, T>
    {
        public const string DisplayMemberPathValue = "Value";
        public const string DisplayMemberPathKey = "Key";

        public KVPair(K key, T value)
        {
            Key = key;
            Value = value;
        }

        public K Key { get; protected set; }

        public T Value { get; set; }

        public bool IsEmpty { get { return Key.IsNullOrWhiteSpace(); } }
   
        public bool IsAdded { get; set; }

        public string FullDescription { get { return string.Format("{0} {1}", Key, Value).Trim(); } }

        public override string ToString()
        {
            return string.Format("Key:{0}, Value:{1}", Key, Value);
        }
    }

    public class KVStringPair : KVPair<string, string>
    {
        public KVStringPair(string key, string value)
            : base(key, value)
        {
        }

        public static KVStringPair CreateEmptyItem()
        {
            return new KVStringPair(null, null);
        }
    }
}