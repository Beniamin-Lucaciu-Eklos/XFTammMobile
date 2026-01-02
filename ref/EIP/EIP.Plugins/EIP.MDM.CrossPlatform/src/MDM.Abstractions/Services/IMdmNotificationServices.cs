using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmNotificationServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        ErpNotificationMainInfoV1 Create(ErpNotificationRequestV1 dto);
    }
}
