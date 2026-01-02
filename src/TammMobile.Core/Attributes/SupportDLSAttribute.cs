using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class SupportDLSAttribute : Attribute
    {
        public bool Value { get; private set; }

        public SupportDLSAttribute(bool supportDLS)
        {
            Value = supportDLS;
        }
    }
}
