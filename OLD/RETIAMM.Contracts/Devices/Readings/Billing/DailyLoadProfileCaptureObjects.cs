using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Billing
{
    public abstract class DailyLoadProfileCaptureObjects : CaptureObjects
    {
        public DailyLoadProfileCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }

        public uint UnixSeconds { get; protected set; }

        public DateTime UnixTime { get; protected set; }

        public byte Diagnostics { get; protected set; }
        
        public double RawVB { get; protected set; }
        public double VB { get; protected set; }

        public double RawVE { get; protected set; }
        public double VE { get; protected set; }
    }
}
