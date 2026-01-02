using System.Collections.Generic;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;

namespace TammMobile.Core.Devices
{
    /// <summary>
    /// Normalized Measure Statistics to be stored on Csv and on database
    /// </summary>
    public class DeviceMeasureStatisticsSearchResultDescriptor : DeviceSearchResultDescriptor
    {
        public DeviceMeasureStatisticsSearchResultDescriptor()
        {
            Statistics = new LoadProfileStatistics();
        }

        public LoadProfileStatistics Statistics { get; set; }
    }
}
