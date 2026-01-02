using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Attributes
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class MaxLengthAttribute : Attribute
    {
        public MaxLengthAttribute(int maxLength)
        {
            this.MaxLength = maxLength;
        }

        public int MaxLength { get; protected set; }
    }
}
