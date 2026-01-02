using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceFirmwarePluginV1 : InternalDeviceFirmwareV1
    {
        public InternalDeviceFirmwarePluginV1() { }

        public List<InternalHesPluginMainInfoV1> PluginList { get; set; }
    }
}
