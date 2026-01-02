using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 : WorkOrderSupplyReductionForArrearageElectricContentV1
    {
        public MdmSupplyStatus? SupplyStatus { get; set; }

        public string CompanyCode { get; set; }
    }
}
