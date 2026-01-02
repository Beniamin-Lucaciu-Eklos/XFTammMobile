using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public abstract class PM1PowerLevel
    {
        public PM1PowerLevel(byte content)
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