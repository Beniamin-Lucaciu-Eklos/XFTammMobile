using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class RemoveSubstationFromHesElectricCommandContentExtendedV1 : RemoveSubstationFromHesElectricCommandContentV1, IRemoveSubstationFromHesElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
