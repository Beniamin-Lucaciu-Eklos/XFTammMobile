using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderEndDeviceConfigurationElectricContentExtendedV1 : WorkOrderEndDeviceConfigurationElectricContentV1
    {
        public string CompanyCode { get; set; }

        public string UserId { get; set; }
    }
}
