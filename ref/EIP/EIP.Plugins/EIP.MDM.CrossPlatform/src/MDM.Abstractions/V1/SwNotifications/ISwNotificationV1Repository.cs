using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications
{
    public interface ISwNotificationV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwNotificationV1 Load(string id);

        List<SwNotificationV1> Search( SwNotificationV1Filters filters, TrnSearchSettingsV1 settings);
        List<SwNotificationV1> Search(string userId, SwNotificationV1Filters filters, TrnSearchSettingsV1 settings);

        SwNotificationV1 Create(NotificationInfoV1 notification);
        SwNotificationV1 Create(NotificationInfoV1 notification, string userId);

        SwNotificationV1 Update(SwNotificationV1 dto);
        int Delete(string userID, TrnNotificationArea area, TrnNotificationDetail detail);
    }
}