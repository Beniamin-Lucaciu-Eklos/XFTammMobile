using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class EventTriggerForAlarmProcessingIdV1 : EventTriggerV1
    {
        public string ProcessingAlarmId { get; set; }
    }
}
