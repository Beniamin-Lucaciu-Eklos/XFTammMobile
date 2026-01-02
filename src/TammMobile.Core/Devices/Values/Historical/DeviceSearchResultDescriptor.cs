using System;
using TammMobile.Core.Devices.Models;

namespace TammMobile.Core.Devices
{
    public abstract class DeviceSearchResultDescriptor
    {
        public string OperatorId { get; set; }

        public string SerialNumber { get; set; }

        public string SupplyPointCode { get; set; }

        public DeviceModelKind ModelKind { get; set; }

        public UnitMeasure UnitOfMeasure { get; set; }

        public DateTime SearchTimestamp { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
