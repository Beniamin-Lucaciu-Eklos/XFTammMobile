using System;

namespace TammMobile.Contracts.Devices.Readings
{
    public class DeviceReadingSample
    {
        public DeviceReadingSample(DeviceReadingKind kind)
        {
            Kind = kind;
            Tariff = DeviceReadingTariff.All;
        }

        public double Value { get; set; }
        public DeviceReadingKind Kind { get; set; }
        public UnitMeasure UnitMeasure { get; set; }
        public DateTime? Timestamp { get; set; }
        public DeviceReadingRepresentation Representation { get; set; }
        public DeviceReadingTariff Tariff { get; set; }
    }
}
