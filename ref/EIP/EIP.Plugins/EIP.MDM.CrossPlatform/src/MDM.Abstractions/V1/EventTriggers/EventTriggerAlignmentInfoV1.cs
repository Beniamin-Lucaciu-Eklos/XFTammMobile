using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    public class EventTriggerAlignmentInfoV1
    {
        public MdmHesMasterfilesTriggerAlignmentMode TriggerAlignmentMode { get; set; }

        public List<string> DeviceIds { get; set; }
    }
}
