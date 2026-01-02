using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class AddTransformerToHesElectricCommandContentExtendedV1 : AddTransformerToHesElectricCommandContentV1, IAddTransformerToHesElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
