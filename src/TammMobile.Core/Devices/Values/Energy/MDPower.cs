using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Devices.Values.Energy
{
    public class MDPower
    {
        public string Id { get; set; }

        public DeviceMeasureKind MeasureKind { get; set; }

        public IDeviceValue<double?> Value { get; set; }

        public DateTime? TimeStamp { get; set; }
    }
}
