using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class InternalCommunicationSequenceInfoV1
    {
        public string DeviceId { get; set; }
        public string CompanyId { get; set; }
        public bool IsFirstSequence { get; set; }
        public List<InternalCommunicationForAlarmProcessingV1> CurrentSequence { get; set; }
        public MdmDeviceCommunicationResult CurrentSequenceResult { get; set; }
        public AlarmInProgressTimingInfoV1 LastProcessingAlarmTiming { get; set; }
    }
}
