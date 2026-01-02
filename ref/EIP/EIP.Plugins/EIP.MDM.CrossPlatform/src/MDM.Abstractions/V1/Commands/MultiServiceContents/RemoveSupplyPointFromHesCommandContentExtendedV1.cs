using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class RemoveSupplyPointFromHesCommandContentExtendedV1 : RemoveSupplyPointFromHesCommandContentV1, IRemoveSupplyPointFromHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
