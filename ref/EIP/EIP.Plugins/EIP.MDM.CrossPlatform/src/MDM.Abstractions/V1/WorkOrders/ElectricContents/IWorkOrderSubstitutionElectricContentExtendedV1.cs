using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public interface IWorkOrderSubstitutionElectricContentExtendedV1 : IWorkOrderSubstitutionElectricContentV1
    {
        uint? AllowancePower { get; set; }

        MdmSupplyStatus? SupplyStatus { get; set; }

        string CompanyCode { get; set; }
    }
}
