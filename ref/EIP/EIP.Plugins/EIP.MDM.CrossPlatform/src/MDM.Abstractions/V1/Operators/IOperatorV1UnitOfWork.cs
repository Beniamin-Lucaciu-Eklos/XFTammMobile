using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators
{
    public interface IOperatorV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, OperatorV1Filters>
    {
        IOperatorV1Service OperatorV1Service { get; }
    }
}
