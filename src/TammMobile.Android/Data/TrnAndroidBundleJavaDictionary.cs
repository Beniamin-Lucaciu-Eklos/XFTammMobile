using Android.Runtime;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Droid
{
    public class TrnAndroidBundleJavaDictionary : TrnBundleDictionary, ITrnSerializableBundle
    {
        private readonly TrnAndroidSerializableJavaDictionary _underlyingValue;

        public TrnAndroidBundleJavaDictionary()
            : this(new TrnAndroidSerializableJavaDictionary())
        {
        }

        public TrnAndroidBundleJavaDictionary(IDictionary<string, object> values)
        {
            _underlyingValue = new TrnAndroidSerializableJavaDictionary(values);
        }

        public TrnAndroidBundleJavaDictionary(IntPtr handle, JniHandleOwnership transfer)
        {
            _underlyingValue = new TrnAndroidSerializableJavaDictionary(handle, transfer);
        }

        public override bool ContainsKey(string key) => _underlyingValue.ContainsKey(key);

        public override string TryGetString(string key) => ContainsKey(key) ? _underlyingValue[key]?.ToString() : null;

        public override void PutString(string key, string value) => _underlyingValue.Add(key, value);

        public override void PutStringArray(string key, string[] value) => _underlyingValue.Add(key, value);

        public override int? TryGetInt(string key) => TryGetString(key).TryParseAsIntInvariant();

        public override void PutInt(string key, int value) => _underlyingValue.Add(key, value);

        public override double? TryGetDouble(string key) => TryGetString(key).TryParseAsDoubleInvariant();

        public override void PutDouble(string key, double value) => _underlyingValue.Add(key, value);

        public override bool? TryGetBoolean(string key) => TryGetString(key).TryParseAsBoolean();

        public override void PutBoolean(string key, bool value) => _underlyingValue.Add(key, value);

        public override void PutBundle(string key, ITrnBundle value)
        {
            if (!(value is TrnAndroidBundle androidBundle))
                throw new ArgumentException(nameof(TrnAndroidBundle));

            _underlyingValue.Add(key, androidBundle);
        }

        public override Dictionary<string, object> ToDictionary()
        {
            var dictionary = new Dictionary<string, object>(_underlyingValue.Keys.Select(x => KeyValuePair.Create(x, _underlyingValue[x])));
            return dictionary;
        }

        public override string SerializeAsJson()
        {
            var dictionary = ToDictionary();
            var json = dictionary.SerializeAsJson(TrnJsonSettings.Default.With(x => x.NullValueHandling(NullValueHandling.Ignore)));
            return json;
        }

        public override string ToString() => $"{_underlyingValue}";

        public override string[] TryGetStringArray(string key)
        {
            throw new NotImplementedException();
        }

        public override byte[] TryGetByteArray(string key)
        {
            throw new NotImplementedException();
        }

        public override void PutByteArray(string key, byte[] value)
        {
            throw new NotImplementedException();
        }

        public static implicit operator TrnAndroidSerializableJavaDictionary(TrnAndroidBundleJavaDictionary value)
        {
            return value._underlyingValue;
        }
    }
}