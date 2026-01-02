using System.Collections.Generic;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Core.Devices.Values.Historical;

namespace TammMobile.Core.Devices
{
    public class DeviceMeasure : DeviceHistorical
    {
        public DeviceMeasure()
        {
            Data = new List<DeviceMeasureSample>();
            Statistics = new LoadProfileStatistics();
        }

        public DeviceMeasureSamplingKind SamplingKind { get; set; }

        public DeviceDataKind DataKind { get; set; }

        public List<DeviceMeasureSample> Data { get; }

        public CurrentDiagnosticsFlags Diagnostics { get; set; }

        public LoadProfileStatistics Statistics { get; set; }

        public object RawData { get; set; }
    }
}
