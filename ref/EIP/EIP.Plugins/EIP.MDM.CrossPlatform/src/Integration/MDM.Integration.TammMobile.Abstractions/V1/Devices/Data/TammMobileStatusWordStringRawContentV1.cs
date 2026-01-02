using System.Diagnostics.CodeAnalysis;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices
{
    [ExcludeFromCodeCoverage]
    public class TammMobileStatusWordStringRawContentV1
    {
        public TammMobileStatusWordStringRawContentFormat? Format { get; set; }
        public string Value { get; set; }
    }
}