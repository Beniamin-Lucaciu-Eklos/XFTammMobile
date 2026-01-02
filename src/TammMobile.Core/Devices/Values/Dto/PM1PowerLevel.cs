using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Core.Devices
{
    public abstract class PM1PowerLevel
    {
        protected PM1PowerLevel(byte content)
        {
            PowerLevel = content;
            PowerdBm = ComputePowerdBm();
        }

        protected abstract int ComputePowerdBm();

        public int PowerdBm { get; private set; }

        protected byte PowerLevel { get; private set; }

        public abstract override string ToString();
    }
}