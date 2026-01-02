using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class AddDeviceToHesCommandContentExtendedV1 : AddDeviceToHesCommandContentV1, IAddDeviceToHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
