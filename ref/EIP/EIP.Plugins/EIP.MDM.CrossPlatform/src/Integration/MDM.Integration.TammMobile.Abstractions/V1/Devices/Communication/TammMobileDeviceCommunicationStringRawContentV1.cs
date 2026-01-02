using System.Diagnostics.CodeAnalysis;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices
{
    [ExcludeFromCodeCoverage]
    public class TammMobileDeviceCommunicationStringRawContentV1
    {
        public TammMobileDeviceCommunicationStringRawContentFormat? Format { get; set; }
        public string Value { get; set; }
    }
}