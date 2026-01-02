using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class VoltageVariationsReadingElectricCommandContentExtendedV1 : VoltageVariationsReadingElectricCommandContentV1, IVoltageVariationsReadingElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
