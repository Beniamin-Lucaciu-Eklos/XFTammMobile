using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmAccountNotificationServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        SwNotificationV1 CreateSwNotification(NotificationInfoV1 notification);
        void SendFrontEndNotification(NotificationInfoV1 notification);
    }
}