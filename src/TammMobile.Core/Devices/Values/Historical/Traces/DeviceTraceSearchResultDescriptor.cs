using System.Collections.Generic;

namespace TammMobile.Core.Devices
{
    /// <summary>
    /// Normalized Trace Data to be stored on Csv and on database
    /// </summary>
    public class DeviceTraceSearchResultDescriptor : DeviceSearchResultDescriptor
    {
        public DeviceMeasureKind MeasureKind { get; set; }

        public DeviceMeasureRepresentation Representation { get; set; }

        public List<DeviceMeasureSampleMainInfo> TraceSamples { get; set; } = new List<DeviceMeasureSampleMainInfo>();

        public DeviceMeasureSamplingKind SamplingKind { get; set; }
    }
}
