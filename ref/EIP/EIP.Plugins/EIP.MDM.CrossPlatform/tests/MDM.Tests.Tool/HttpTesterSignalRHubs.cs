using Microsoft.AspNet.SignalR.Client;
using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public class HttpTesterSignalRHubs
    {
        private HubConnection _hubConnection;
        private IHubProxy _swMassiveOperationHubProxy;
        private IHubProxy _swNotificationHubProxy;

        public HttpTesterSignalRHubs(string userToken)
        {
            Initialize(userToken);
        }

        private void Initialize(string userToken)
        {
            _hubConnection = new HubConnection("http://localhost:8080/signalr", $"tk={Constants.PerpetualUserToken}");
            _swMassiveOperationHubProxy = _hubConnection.CreateHubProxy("SwMassiveOperationHub");
            _swNotificationHubProxy = _hubConnection.CreateHubProxy("NotificationHub");
        }

        public IDisposable OnReportStateChange(Action<SwMassiveOperationInfoV1> onData)
        {
            return _swMassiveOperationHubProxy.On("notifyMassiveOperationChange", onData);
        }

        public IDisposable OnNotification(Action<NotificationInfoV1> onData)
        {
            return _swNotificationHubProxy.On("notify", onData);
        }

        public async Task ConnectAsync(int timeoutMsecs)
        {
            const int stepMsecs = 500;

            do
            {
                try
                {
                    await _hubConnection.Start();
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    //wait for server
                    Thread.Sleep(stepMsecs);
                    timeoutMsecs -= stepMsecs;
                }
            }
            while (timeoutMsecs > 0);
        }

        //private void InitializeSignalRServerSide()
        //{
        //    //BL.SignalR.Broadcaster.iReportHistoryBroadcasterV1 rt = new SignalR.Broadcaster.ReportHistoryBroadcaster();
        //    //rt.BroadcastGroup(null, "pippo");
        //}
    }
}