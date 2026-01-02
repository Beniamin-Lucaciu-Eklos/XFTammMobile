using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class FirmwareUpdateGasCommandContentExtendedV1 : FirmwareUpdateGasCommandContentV1
    {
        public string ContentId { get; set; }

        public MdmDeviceFirmwareStatus? Status { get; set; }
    }
}
