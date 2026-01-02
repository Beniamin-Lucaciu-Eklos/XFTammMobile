using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class EventTriggerForAlarmProcessingV1 : EventTriggerForAlarmProcessingIdV1
    {
        public MdmAlarmSource? AlarmSource { get; set; }

        public string AlarmId { get; set; }

        public DateTime? AlarmStartDate { get; set; }
    }
}
