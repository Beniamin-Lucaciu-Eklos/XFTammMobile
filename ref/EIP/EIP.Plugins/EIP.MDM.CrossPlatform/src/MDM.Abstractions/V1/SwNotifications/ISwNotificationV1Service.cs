using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications
{
    public interface ISwNotificationV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(SwNotificationV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwNotificationV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(SwNotificationV1Filters filters);

        TrnDataOutcome<SwNotificationV1> Update(SwNotificationV1 dto);

        TrnDataOutcome<List<SwNotificationV1>> UpdateForDataSet(List<SwNotificationV1> dtos);

        SwNotificationV1 Create(NotificationInfoV1 notification);
        TrnDataOutcome<SwNotificationV1> CreateAndDispatch(string userId, NotificationInfoV1 dto, bool removeSameNotifications, IGeneralNotificationV1Broadcaster notificationBroadcaster);
    }
}