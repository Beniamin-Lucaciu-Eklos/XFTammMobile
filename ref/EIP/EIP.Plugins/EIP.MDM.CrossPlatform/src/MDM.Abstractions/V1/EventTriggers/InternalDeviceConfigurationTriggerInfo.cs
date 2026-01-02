using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceConfigurationTriggerInfo : InternalTriggerMainInfo
    {
        public DateTime? OldRemovalDate { get; set; }
        public DateTime? RemovalDate { get; set; }
    }
}
