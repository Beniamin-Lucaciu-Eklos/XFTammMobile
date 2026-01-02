using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 : WorkOrderSupplyActivationPostArrearageElectricContentV1
    {
        public uint? ReductionFactor { get; set; }

        public MdmSupplyStatus? SupplyStatus { get; set; }

        public string CompanyCode { get; set; }
    }
}
