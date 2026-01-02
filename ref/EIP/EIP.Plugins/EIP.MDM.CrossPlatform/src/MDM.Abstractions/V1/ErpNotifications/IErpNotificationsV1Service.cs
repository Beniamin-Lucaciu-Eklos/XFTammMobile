using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    public interface IErpNotificationsV1Service : IMdmService<IMdmUnitOfWork>
    {
        ErpNotificationMainInfoV1 Create(ErpNotificationRequestV1 request);
    }
}
