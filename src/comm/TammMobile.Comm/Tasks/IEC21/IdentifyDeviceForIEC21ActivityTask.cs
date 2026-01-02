using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.IEC21.Layers;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Tsm.Comm;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21
{
    public class IdentifyDeviceForIEC21ActivityTask : DeviceActivityTaskForIEC21
    {
        public IdentifyDeviceForIEC21ActivityTask(IEC21DeviceAdapter adapter)
            : base(adapter, null)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await IdentifyDeviceAsync(CancellationToken).ConfigureAwait(false);

                Adapter.Device.Model.Attach(IEC21OperationMapResolver.DoIt(Adapter.Device.Model.Kind));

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
            //nothing to do here
        }

        private async Task IdentifyDeviceAsync(CancellationToken cancellationToken)
        {
            await Adapter.ConnectAsync(Adapter.Device.Keys.User0Password,
                                Adapter.Device.Keys.User0PasswordTypeId,
                                false,
                                StopBits.One,
                                false,
                                IEC21Settings.DefaultOpenTimeout,
                                IEC21Settings.DefaultResponseTimeout,
                                IEC21Settings.DefaultCloseTimeout,
                                IEC21Settings.DefaultRetries,
                                cancellationToken
                              )
                                .ConfigureAwait(false);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}