using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers
{
    public interface ICustomerV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, CustomerV1Filters>
    {
        ICustomerV1Service CustomerV1Service { get; }
    }

}
