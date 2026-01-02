using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class UpdateSubstationToHesElectricCommandContentExtendedV1 : UpdateSubstationToHesElectricCommandContentV1, IUpdateSubstationToHesElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
