using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderDeviceReprogrammingElectricContentExtendedV1 : WorkOrderDeviceReprogrammingElectricContentV1
    {
        public uint? AllowancePower { get; set; }
    }
}
