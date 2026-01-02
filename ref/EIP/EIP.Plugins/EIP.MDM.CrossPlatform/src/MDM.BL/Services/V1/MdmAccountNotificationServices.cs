using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwNotifications;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class MdmAccountNotificationServices : IMdmAccountNotificationServices
    {
        private Lazy<ISwNotificationV1Service> _svcNotificationV1;

        public SwNotificationV1 CreateSwNotification(NotificationInfoV1 notification)
        {
            return _svcNotificationV1.Value.Create(notification);
        }

        public void SendFrontEndNotification(NotificationInfoV1 notification)
        {
            // return _svcNotificationV1Service.Value.CreateByNotificationInfo(notification);
        }

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            var repositoryNotification = new Lazy<ISwNotificationV1Repository>(() => new SwNotificationV1DbRepository());

            _svcNotificationV1 = new Lazy<ISwNotificationV1Service>(() => new SwNotificationV1Service(repositoryNotification.Value)
            { UnitOfWork = dependency.Value });
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }
    }
}
