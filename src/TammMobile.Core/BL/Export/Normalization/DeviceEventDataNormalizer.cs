using System.Collections.Generic;
using TammMobile.Core.Devices;

namespace TammMobile.Core.BL.Export
{
    public class DeviceEventDataNormalizer : DeviceDataNormalizer<DeviceEvent, DeviceEventSearchResultDescriptor>
    {
        public override List<DeviceEventSearchResultDescriptor> Normalize(List<DeviceEvent> samples)
        {
            var outcome = samples?.BuildEvents(Context) ?? new List<DeviceEventSearchResultDescriptor>();

            return outcome;
        }
    }
}