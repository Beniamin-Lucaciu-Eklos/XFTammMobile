using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Ctr.Types
{
    public class InboundData
    {
        public byte Month { get; set; }
        public ushort Delay { get; set; }
        public byte Method { get; set; }
        public byte Retry { get; set; }
    }
}
