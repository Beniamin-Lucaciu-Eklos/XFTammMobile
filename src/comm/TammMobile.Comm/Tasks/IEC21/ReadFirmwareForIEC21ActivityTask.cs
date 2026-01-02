using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21
{
    public class ReadFirmwareForIEC21ActivityTask : DeviceActivityTaskForIEC21
    {
        public ReadFirmwareForIEC21ActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity) : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                PreparePendingOperations();

                await Adapter
                    .ConnectAsync(Activity.Device.Keys.User0Password, Activity.Device.Keys.User0PasswordTypeId, false, CancellationToken)
                    .ConfigureAwait(false);

                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false); // sfrutta il parametro keepConnectionOpen

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false); // sfrutta il parametro keepConnectionOpen

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.FWV_G);
        }
    }
}
