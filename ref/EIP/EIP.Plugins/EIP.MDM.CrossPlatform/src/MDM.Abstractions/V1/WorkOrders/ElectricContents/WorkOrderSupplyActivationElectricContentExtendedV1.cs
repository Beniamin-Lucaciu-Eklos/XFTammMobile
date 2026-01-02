using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderSupplyActivationElectricContentExtendedV1 : WorkOrderSupplyActivationElectricContentV1
    {
        public uint? AllowancePower { get; set; }

        public uint? ReductionFactor { get; set; }

        public MdmSupplyStatus? SupplyStatus { get; set; }

        public string CompanyCode { get; set; }
    }
}
