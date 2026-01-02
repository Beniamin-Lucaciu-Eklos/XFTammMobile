using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs
{
    public interface IUserAccessLogV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, UserAccessLogV1Filters>
    {
        IUserAccessLogV1Service UserAccessLogV1Service { get; }
    }
}
