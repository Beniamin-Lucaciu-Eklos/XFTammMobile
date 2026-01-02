using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class RemoveTransformerFromHesElectricCommandContentExtendedV1 : RemoveTransformerFromHesElectricCommandContentV1, IRemoveTransformerFromHesElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
