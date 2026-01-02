using Microsoft.AspNet.SignalR.Hubs;

namespace Terranova.EIP.Plugin.MDM.RealTime.Notifications
{
    /// <summary>
    /// Hub utilizzato per inviare le notifiche in push
    /// </summary>
    [HubName("NotificationHub")]
    public class NotificationHub : MdmBaseHub
    {
    }
}