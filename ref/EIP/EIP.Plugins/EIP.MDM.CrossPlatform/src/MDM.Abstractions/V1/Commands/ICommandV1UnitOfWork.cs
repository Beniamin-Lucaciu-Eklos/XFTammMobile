using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public interface ICommandV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, StandAloneCommandV1Filters>
    {
        ICommandV1Service CommandV1Service { get; }
    }
}