using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.IEC21.Layers;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Tsm.Comm;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21
{
    public class PingDeviceForIEC21ActivityTask : DeviceActivityTaskForIEC21
    {
        public PingDeviceForIEC21ActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Adapter.Device.Keys.User0Password,
                    Adapter.Device.Keys.User0PasswordTypeId,
                    false,
                    StopBits.One,
                    false,
                    IEC21Settings.DefaultOpenTimeout,
                    IEC21Settings.DefaultResponseTimeout,
                    IEC21Settings.DefaultCloseTimeout,
                    IEC21Settings.DefaultRetries,
                    CancellationToken
                  )
                    .ConfigureAwait(false);

                PreparePendingOperations();
                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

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
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PNG_G);
        }

        protected override Exception DefaultResult { get { return null; } }
    }
}