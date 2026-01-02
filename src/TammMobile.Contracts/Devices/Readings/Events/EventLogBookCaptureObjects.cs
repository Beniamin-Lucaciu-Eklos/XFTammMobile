using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public abstract class EventLogBookCaptureObjects : EventCaptureObjects
    {
        public EventLogBookCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }

        public override DeviceEvent ToDeviceEvent()
        {
            throw new NotImplementedException();
        }
    }
}
