using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class SupplyPointCodeMaxLengthAttribute : Attribute
    {
        public SupplyPointCodeMaxLengthAttribute(int pdrMaxLength, int podMaxLength)
        {
            PdrMaxLength = pdrMaxLength;
            PodMaxLength = podMaxLength;
        }

        public int PdrMaxLength { get; protected set; }
        public int PodMaxLength { get; protected set; }
    }
}
