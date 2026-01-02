using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class PM1PushSetupForDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        public PM1PushSetupForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                    .ConfigureAwait(false);

                CanCancel = false;
                try
                {
                    PreparePendingOperations();
                    await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);
                    await WaitWithProgressAsync(15, ClientResources.GetResourceString("StartPushData"))
                        .ConfigureAwait(false);
                }
                finally
                {
                    CanCancel = true;
                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
                }

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PSH_A);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}