using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Attributes
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class MeteringPointIDMaxLengthAttribute : Attribute
    {
        public MeteringPointIDMaxLengthAttribute(int pdrMaxLength, int podMaxLength)
        {
            this.PdrMaxLength = pdrMaxLength;
            this.PodMaxLength = podMaxLength;
        }

        public int PdrMaxLength { get; protected set; }
        public int PodMaxLength { get; protected set; }
    }
}
