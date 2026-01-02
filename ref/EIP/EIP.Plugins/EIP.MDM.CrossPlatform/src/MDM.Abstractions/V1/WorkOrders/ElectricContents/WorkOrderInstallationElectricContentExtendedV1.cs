using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderInstallationElectricContentExtendedV1 : WorkOrderInstallationElectricContentV1
    {
        public uint? AllowancePower { get; set; }

        public MdmSupplyStatus? SupplyStatus { get; set; }

        public string CompanyCode { get; set; }
    }
}
