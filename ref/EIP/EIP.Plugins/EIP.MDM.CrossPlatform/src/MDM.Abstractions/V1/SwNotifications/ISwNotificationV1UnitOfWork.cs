using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications
{
    public interface ISwNotificationV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, SwNotificationV1Filters>
    {
        ISwNotificationV1Service SwNotificationV1Service { get; }
    }
}
