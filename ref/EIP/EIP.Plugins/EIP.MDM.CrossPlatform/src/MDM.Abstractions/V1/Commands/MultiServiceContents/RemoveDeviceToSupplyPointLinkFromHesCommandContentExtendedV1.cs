using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class RemoveDeviceToSupplyPointLinkFromHesCommandContentExtendedV1 : RemoveDeviceToSupplyPointLinkFromHesCommandContentV1, IRemoveDeviceToSupplyPointLinkFromHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
