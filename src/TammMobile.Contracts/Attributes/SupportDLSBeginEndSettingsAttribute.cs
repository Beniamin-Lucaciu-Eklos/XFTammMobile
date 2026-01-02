using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Attributes
{
    [Serializable]
    public class SupportDLSBeginEndSettingsAttribute : Attribute
    {
        public bool Value { get; private set; }

        public SupportDLSBeginEndSettingsAttribute(bool support)
        {
            Value = support;
        }
    }
}
