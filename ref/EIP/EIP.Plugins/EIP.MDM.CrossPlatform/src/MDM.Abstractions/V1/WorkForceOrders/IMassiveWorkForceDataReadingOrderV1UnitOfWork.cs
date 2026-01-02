using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    public interface IMassiveWorkForceDataReadingOrderV1UnitOfWork : IReportV1UnitOfWork<TrnConstraints, MassiveWorkForceDataReadingOrderV1Filters>
    {
        IMassiveWorkForceDataReadingOrderV1Service WorkForceDataReadingOrderV1Service { get; }
    }
}