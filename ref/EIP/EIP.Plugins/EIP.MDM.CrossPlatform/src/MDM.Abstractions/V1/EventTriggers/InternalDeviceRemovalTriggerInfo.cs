using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceRemovalTriggerInfo : InternalTriggerMainInfo
    {
        public DateTime? RemovalDate { get; set; }
        public DateTime? OldRemovalDate { get; set; }
    }
}
