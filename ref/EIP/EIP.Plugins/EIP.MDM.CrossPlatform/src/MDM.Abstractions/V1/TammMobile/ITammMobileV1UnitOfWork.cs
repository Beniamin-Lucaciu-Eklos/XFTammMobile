using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile
{
    public interface ITammMobileV1UnitOfWork : IMdmUnitOfWork
    {
        ITammMobileLicenseV1Service TammMobileLicenseService { get; }

        IWorkOrderV1Service WorkOrderService { get; }
    }
}
