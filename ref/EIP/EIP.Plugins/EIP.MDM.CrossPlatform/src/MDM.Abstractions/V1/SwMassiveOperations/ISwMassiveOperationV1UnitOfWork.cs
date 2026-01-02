using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    public interface ISwMassiveOperationV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, SwMassiveOperationV1Filters>
    {
        ISwMassiveOperationV1Service SwMassiveOperationV1Service { get; }
        IUserFileV1Service UserFileV1Service { get; }
    }
}
