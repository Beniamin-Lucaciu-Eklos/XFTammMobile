using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users
{
    public interface IUserV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, UserV1Filters>
    {
        IUserV1Service UserV1Service { get; }
    }
}
