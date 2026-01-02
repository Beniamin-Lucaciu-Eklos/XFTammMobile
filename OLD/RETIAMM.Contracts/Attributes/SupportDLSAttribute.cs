using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Attributes
{
    [Serializable]
    public class SupportDLSAttribute : Attribute
    {
        public bool Value { get; private set; }

        public SupportDLSAttribute(bool supportDLS)
        {
            Value = supportDLS;
        }
    }
}
