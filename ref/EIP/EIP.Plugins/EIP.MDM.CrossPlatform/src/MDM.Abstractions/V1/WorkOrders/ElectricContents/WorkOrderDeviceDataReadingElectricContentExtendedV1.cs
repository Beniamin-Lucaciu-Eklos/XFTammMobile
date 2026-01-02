using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderDeviceDataReadingElectricContentExtendedV1 : WorkOrderDeviceDataReadingElectricContentV1
    {
        public string CompanyCode { get; set; }
    }
}
