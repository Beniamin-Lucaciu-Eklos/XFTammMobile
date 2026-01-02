using System;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;

namespace TammMobile.Core.Devices
{
    public class DeviceMeasureSampleMainInfo
    {
        public double? Value { get; set; }

        public DeviceMeasureValidity Validity { get; set; }

        public DeviceMeasureTariff? Tariff { get; set; }
    }

    public class DeviceMeasureSample : DeviceMeasureSampleMainInfo
    {
        public DeviceMeasureSample(DeviceMeasureKind kind)
        {
            Kind = kind;
            Tariff = DeviceMeasureTariff.All;
        }

        public DeviceMeasureKind Kind { get; set; }

        public UnitMeasure UnitMeasure { get; set; }

        public DateTime? Timestamp { get; set; }

        public DeviceMeasureRepresentation Representation { get; set; }

        public int? RawPositionIndex { get; set; }
    }
}