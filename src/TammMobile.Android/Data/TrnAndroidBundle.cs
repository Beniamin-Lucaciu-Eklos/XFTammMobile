using Android.Runtime;
using Org.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Droid
{
    public class TrnAndroidBundle : TrnBundle
    {
        private readonly Lazy<Android.OS.Bundle> _underlyingBundle;

        public TrnAndroidBundle()
            : this(new Android.OS.Bundle())
        {
        }

        public TrnAndroidBundle(Android.OS.Bundle underlyingBundle)
        {
            _underlyingBundle = new Lazy<Android.OS.Bundle>(() =>
            {
                var bundle = underlyingBundle ?? throw new ArgumentNullException($"Invalid underlying bundle");
                return bundle.EnsureIsLoaded();
            });
        }

        public override bool ContainsKey(string key) => _underlyingBundle.Value.ContainsKey(key);

        public override byte[] TryGetByteArray(string key) => ContainsKey(key) ? _underlyingBundle.Value.GetByteArray(key) : null;

        public override void PutByteArray(string key, byte[] value) => _underlyingBundle.Value.PutByteArray(key, value);

        public override string TryGetString(string key) => ContainsKey(key) ? _underlyingBundle.Value.GetString(key) : null;

        public override void PutString(string key, string value) => _underlyingBundle.Value.PutString(key, value);

        public override string[] TryGetStringArray(string key) => ContainsKey(key) ? _underlyingBundle.Value.GetStringArray(key) : null;

        public override void PutStringArray(string key, string[] value) => _underlyingBundle.Value.PutStringArray(key, value);

        public override int? TryGetInt(string key) => ContainsKey(key) ? _underlyingBundle.Value.GetInt(key) : (int?)null;

        public override void PutInt(string key, int value) => _underlyingBundle.Value.PutInt(key, value);

        public override double? TryGetDouble(string key) => ContainsKey(key) ? _underlyingBundle.Value.GetDouble(key) : (double?)null;

        public override void PutDouble(string key, double value) => _underlyingBundle.Value.PutDouble(key, value);

        public override bool? TryGetBoolean(string key) => ContainsKey(key) ? _underlyingBundle.Value.GetBoolean(key) : (bool?)null;

        public override void PutBoolean(string key, bool value) => _underlyingBundle.Value.PutBoolean(key, value);

        public override ITrnSerializableBundle TryGetSerializableItem(string key)
        {
            var jniHashMap = _underlyingBundle.Value.GetSerializable(key);

            if (jniHashMap is not null)
                return new TrnAndroidBundleJavaDictionary(jniHashMap.Handle, JniHandleOwnership.DoNotRegister);

            return null;
        }

        public override void PutSerializableItem(string key, ITrnSerializableBundle value)
        {
            if (!(value is TrnAndroidBundleJavaDictionary androidJavaDictionary))
                throw new ArgumentException(nameof(TrnAndroidBundleJavaDictionary));

            var serializable = (TrnAndroidSerializableJavaDictionary)androidJavaDictionary;

            _underlyingBundle.Value.PutSerializable(key, serializable);
        }

        public override ITrnBundle TryGetBundle(string key) => ContainsKey(key) ? (TrnAndroidBundle)_underlyingBundle.Value.GetBundle(key) : (TrnAndroidBundle)null;

        public override void PutBundle(string key, ITrnBundle value)
        {
            if (!(value is TrnAndroidBundle androidBundle))
                throw new ArgumentException(nameof(TrnAndroidBundle));

            _underlyingBundle.Value.PutBundle(key, androidBundle);
        }

        public override Dictionary<string, object> ToDictionary()
        {
            var dictionary = _underlyingBundle.Value
                                .KeySet()
                                .ToDictionary<string, string, object>
                                (
                                    key => key,
                                    key => TraverseValue(_underlyingBundle.Value.Get(key))
                                    //key => _underlyingBundle.Get(key)
                                );
            return dictionary;
        }

        private static object TraverseValue(object obj)
        {
            if (obj is Android.OS.Bundle bundle)
            {
                var dictionary = bundle
                                    .KeySet()
                                    .ToDictionary<string, string, object>
                                    (
                                        key => key,
                                        key => TraverseValue(bundle.Get(key))
                                    );
                return dictionary;
            }
            else
                return obj;
        }

        public override string SerializeAsJson()
        {
            JSONObject jsonObject = SerializeAsJson(_underlyingBundle.Value);
            var json = jsonObject.ToString();
            return json;
        }

        private static JSONObject SerializeAsJson(Android.OS.Bundle bundle)
        {
            JSONObject json = new JSONObject();

            var keys = bundle.KeySet();

            foreach (var key in keys)
            {
                var value = bundle.Get(key);

                if (value is Android.OS.Bundle nestedBundle)
                    json.Put(key, SerializeAsJson(nestedBundle));
                else
                    json.Put(key, JSONObject.Wrap(value));
            }

            return json;
        }

        public override string ToString() => $"{_underlyingBundle?.Value}";

        public static implicit operator Android.OS.Bundle(TrnAndroidBundle bundle) => bundle?._underlyingBundle?.Value;

        public static implicit operator TrnAndroidBundle(Android.OS.Bundle bundle) => new TrnAndroidBundle(bundle);
    }
}