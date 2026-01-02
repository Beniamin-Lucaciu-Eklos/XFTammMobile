using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.UWP.Data
{
    public class TrnUWPBundle : TrnBundle, ITrnSerializableBundle
    {
        private readonly Dictionary<string, object> _underlyingBundle;

        public TrnUWPBundle()
            : this(new Dictionary<string, object>())
        {
        }

        public TrnUWPBundle(Dictionary<string, object> underlyingBundle)
        {
            _underlyingBundle = underlyingBundle;
        }

        public override bool ContainsKey(string key) => _underlyingBundle.ContainsKey(key);

        public override byte[] TryGetByteArray(string key) => ContainsKey(key) ? _underlyingBundle[key] as byte[] : null;

        public override void PutByteArray(string key, byte[] value) => _underlyingBundle[key] = value;

        public override string TryGetString(string key) => ContainsKey(key) ? _underlyingBundle[key] as string : null;

        public override void PutString(string key, string value) => _underlyingBundle[key] = value;

        public override string[] TryGetStringArray(string key) => ContainsKey(key) ? _underlyingBundle[key] as string[] : null;

        public override void PutStringArray(string key, string[] value) => _underlyingBundle[key] = value;

        public override int? TryGetInt(string key) => ContainsKey(key) ? _underlyingBundle[key] as int? : (int?)null;

        public override void PutInt(string key, int value) => _underlyingBundle[key] = value;

        public override double? TryGetDouble(string key) => ContainsKey(key) ? _underlyingBundle[key] as double? : (double?)null;

        public override void PutDouble(string key, double value) => _underlyingBundle[key] = value;

        public override bool? TryGetBoolean(string key) => ContainsKey(key) ? _underlyingBundle[key] as bool? : (bool?)null;

        public override void PutBoolean(string key, bool value) => _underlyingBundle[key] = value;

        public override ITrnSerializableBundle TryGetSerializableItem(string key)
        {
            var serializableItem = _underlyingBundle[key] as ITrnSerializableBundle;
            return serializableItem;
        }

        public override void PutSerializableItem(string key, ITrnSerializableBundle value)
        {
            if (!(value is TrnUWPBundle uwpBundle))
                throw new ArgumentException(nameof(TrnUWPBundle));

            _underlyingBundle[key] = value;
        }

        public override ITrnBundle TryGetBundle(string key)
        {
            var bundle = _underlyingBundle[key] as ITrnBundle;
            return bundle;
        }

        public override void PutBundle(string key, ITrnBundle value)
        {
            if (!(value is TrnUWPBundle uwpBundle))
                throw new ArgumentException(nameof(TrnUWPBundle));

            _underlyingBundle[key] = value;
        }

        public override Dictionary<string, object> ToDictionary() => _underlyingBundle;

        public override string SerializeAsJson() => _underlyingBundle.SerializeAsJson(TrnJsonSettings.Default);

        public override string ToString() => SerializeAsJson();
    }
}