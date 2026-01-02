using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceInstallationTriggerInfo : InternalTriggerMainInfo
    {
        public DateTime? OldRemovalDate { get; set; }
        public DateTime? RemovalDate { get; set; }
    }
}