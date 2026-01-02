using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class EventTriggerForProcessingV1 : EventTriggerV1
    {
        /// <summary>
        /// IsUnique == false if i have many rows in Mtrig with same KSRC, IDN and ACTIOn. In this case i must elaborate only last row, the other triggers are old
        /// </summary>
        public bool IsLastTrigger { get; set; }

        public MdmServiceKind? ServiceKind;
    }
}
