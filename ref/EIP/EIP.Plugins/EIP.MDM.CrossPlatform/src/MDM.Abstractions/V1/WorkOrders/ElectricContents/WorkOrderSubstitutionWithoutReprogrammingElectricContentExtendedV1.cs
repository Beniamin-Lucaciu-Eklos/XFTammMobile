using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderSubstitutionWithoutReprogrammingElectricContentExtendedV1 : WorkOrderSubstitutionWithoutReprogrammingElectricContentV1, IWorkOrderSubstitutionElectricContentExtendedV1
    {
        public uint? AllowancePower { get; set; }

        public MdmSupplyStatus? SupplyStatus { get; set; }

        public bool IsTariffCodeRetrievedFromSettings { get; set; }

        public bool IsTariffConfigurationsRetrievedFromSettings { get; set; }

        public string CompanyCode { get; set; }
    }
}
