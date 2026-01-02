using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class DeviceDisplayReprogrammingElectricCommandContentExtendedV1 : DeviceDisplayReprogrammingElectricCommandContentV1
    {
        public string CompanyCode { get; set; }
    }
}
