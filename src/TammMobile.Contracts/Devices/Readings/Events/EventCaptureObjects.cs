using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public abstract class EventCaptureObjects : CaptureObjects
    {
        public EventCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }

        public uint UnixSeconds { get; protected set; }

        public DateTime UnixTime { get; protected set; }

        public byte EventCode { get; protected set; }

        public int EventCounter { get; protected set; }

        public abstract DeviceEvent ToDeviceEvent();
    }
}
