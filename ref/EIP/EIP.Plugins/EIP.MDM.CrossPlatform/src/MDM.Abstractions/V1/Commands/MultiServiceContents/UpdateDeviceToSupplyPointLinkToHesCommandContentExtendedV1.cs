using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class UpdateDeviceToSupplyPointLinkToHesCommandContentExtendedV1 : UpdateDeviceToSupplyPointLinkToHesCommandContentV1, IUpdateDeviceToSupplyPointLinkToHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
