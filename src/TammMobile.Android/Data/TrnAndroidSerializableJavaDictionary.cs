using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Droid
{
    public class TrnAndroidSerializableJavaDictionary : Android.Runtime.JavaDictionary<string, object>, Java.IO.ISerializable
    {
        public TrnAndroidSerializableJavaDictionary()
        {
        }

        public TrnAndroidSerializableJavaDictionary(IDictionary<string, object> values)
            : base(values)
        {
        }

        public TrnAndroidSerializableJavaDictionary(IntPtr handle, Android.Runtime.JniHandleOwnership transfer)
            : base(handle, transfer)
        {
        }
    }
}