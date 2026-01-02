using System;
using System.Diagnostics;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.Tasks.IEC21;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Metersit
{
    public class AdvancedSettingsForIEC21MetersitActivityTask : DeviceActivityTaskForIEC21
    {
        public AdvancedSettingsForIEC21MetersitActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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

                await Adapter
                    .ConnectAsync(Adapter.Device.Model.User0Password, Adapter.Device.Model.User0PasswordTypeId, 
                                    withAuthentication: true, CancellationToken)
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
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDeviceValues device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.CST_A, valuesForWriting.Status.Value != device.Status.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
