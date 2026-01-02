using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Attributes
{
    [Serializable]
    public class WSValueAttribute : Attribute
    {
        public string Value { get; private set; }

        public WSValueAttribute(string wsValue)
        {
            Value = wsValue;
        }
    }
}
