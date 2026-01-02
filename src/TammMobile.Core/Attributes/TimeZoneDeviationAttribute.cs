using System;

namespace TammMobile.Core.Attributes
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class TimeZoneDeviationAttribute : Attribute
    {
        public short Value { get; private set; }

        public TimeZoneDeviationAttribute(short deviation)
        {
            Value = deviation;
        }
    }
}
