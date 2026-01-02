using System.Collections.Generic;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;

namespace TammMobile.Core.Devices
{
    /// <summary>
    /// Normalized Totalizers Data to be stored on Csv and on database
    /// </summary>
    public class DeviceTotalizersSearchResultDescriptor : DeviceSearchResultDescriptor
    {
        public DeviceTotalizersSearchResultDescriptor()
        {
            Diagnostics = new CurrentDiagnosticsFlags();
            Statistics = new LoadProfileStatistics();
        }

        public DeviceMeasureKind MeasureKind { get; set; }

        public DeviceMeasureRepresentation Representation { get; set; }

        public List<DeviceMeasureSampleMainInfo> Totalizers { get; set; }

        public DeviceMeasureSamplingKind SamplingKind { get; set; }

        public CurrentDiagnosticsFlags Diagnostics { get; set; }

        public LoadProfileStatistics Statistics { get; set; }
    }
}
