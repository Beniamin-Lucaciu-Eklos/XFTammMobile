using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.iOS.Data
{
	public class TrniOSBundleDictionary : TrnBundleDictionary, ITrnSerializableBundle
    {
		public TrniOSBundleDictionary()
		{
		}

        public override bool ContainsKey(string key)
        {
            return false;
        }

        public override void PutBoolean(string key, bool value)
        {
            
        }

        public override void PutBundle(string key, ITrnBundle value)
        {
           
        }

        public override void PutByteArray(string key, byte[] value)
        {
        }

        public override void PutDouble(string key, double value)
        {
           
        }

        public override void PutInt(string key, int value)
        {
          
        }

        public override void PutString(string key, string value)
        {
            
        }

        public override void PutStringArray(string key, string[] value)
        {

        }

        public override string SerializeAsJson()
        {
            return null;
        }

        public override Dictionary<string, object> ToDictionary()
        {
            return new Dictionary<string, object>();
        }

        public override bool? TryGetBoolean(string key)
        {
            return null;
        }

        public override byte[] TryGetByteArray(string key)
        {
            throw new NotImplementedException();
        }

        public override double? TryGetDouble(string key)
        {
            return null;
        }

        public override int? TryGetInt(string key)
        {
            return null;
        }

        public override string TryGetString(string key)
        {
            return null;
        }

        public override string[] TryGetStringArray(string key)
        {
            return null;
        }
    }
}

