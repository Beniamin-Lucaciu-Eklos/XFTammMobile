using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class InterruptionsReadingElectricCommandContentExtendedV1 : InterruptionsReadingElectricCommandContentV1, IInterruptionsReadingElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
