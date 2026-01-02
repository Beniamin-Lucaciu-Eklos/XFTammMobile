using System;

namespace Terranova.Tamm.Protocols.Abstractions.MeterBus.Water
{
    public class WaterMeterBusData
    {
        public string DeviceSerialNumber { get; set; }

        public DateTime? ReceivedTimestamp { get; set; }

        public DateTime? Timestamp { get; set; }

        public double? Totalizer { get; set; }
    }
}
