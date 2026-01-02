using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications
{
    public interface IGeneralNotificationV1Broadcaster
    {
        void Broadcast(NotificationInfoV1 data, TrnDtoSettings settings);
        void BroadcastUser(NotificationInfoV1 data, TrnDtoSettings settings, string userId);
        void BroadcastUser(NotificationInfoV1 data, bool showNotify, TrnDtoSettings settings, string userId);
    }
}
