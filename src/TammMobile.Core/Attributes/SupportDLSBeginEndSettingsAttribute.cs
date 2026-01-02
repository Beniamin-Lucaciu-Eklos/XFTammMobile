using System;

namespace TammMobile.Core
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class SupportDLSBeginEndSettingsAttribute : Attribute
    {
        public bool Value { get; private set; }

        public SupportDLSBeginEndSettingsAttribute(bool support)
        {
            Value = support;
        }
    }
}
