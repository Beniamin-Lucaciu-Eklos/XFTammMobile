using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class AddDeviceToSupplyPointLinkToHesCommandContentExtendedV1 : AddDeviceToSupplyPointLinkToHesCommandContentV1, IAddDeviceToSupplyPointLinkToHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
