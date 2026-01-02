using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.WebApi.RealTime;

namespace Terranova.EIP.Plugin.MDM.RealTime.Notifications
{
    public class NotificationBroadcaster : TrnBroadcaster<NotificationHub, NotificationInfoV1>, IGeneralNotificationV1Broadcaster
    {
        public override void Broadcast(NotificationInfoV1 data, TrnDtoSettings settings)
        {
            var dto = data.FilterProperties(settings);
            HubContext.Clients.All.notify(dto);
        }

        public override void BroadcastUser(NotificationInfoV1 data, TrnDtoSettings settings, string userId)
        {
            var signalRDto = new TammNotificationInfoV1() { Notification = data, ShowNotification = true };
            var dto = signalRDto.FilterProperties(settings);
            HubContext.Clients.Group(MdmBaseHub.GroupNameFromUserId(userId)).notify(dto);
        }

        public void BroadcastUser(NotificationInfoV1 data, bool showNotification, TrnDtoSettings settings, string userId)
        {
            var signalRDto = new TammNotificationInfoV1() { Notification = data, ShowNotification = showNotification };
            var dto = signalRDto.FilterProperties(settings);
            HubContext.Clients.Group(MdmBaseHub.GroupNameFromUserId(userId)).notify(dto);
        }
    }
}