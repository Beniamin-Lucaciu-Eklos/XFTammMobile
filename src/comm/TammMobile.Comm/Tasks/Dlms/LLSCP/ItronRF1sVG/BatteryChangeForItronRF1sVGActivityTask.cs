using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronRF1sVG
{
    public class BatteryChangeForItronRF1sVGActivityTask : DeviceActivityTaskForDlms
    {
        public BatteryChangeForItronRF1sVGActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                await PerformBatteryChangeInitializeAsync().ConfigureAwait(false);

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

        private Task PerformBatteryChangeInitializeAsync()
        {
            BatteryChangeSettings btcSett = Activity.ValuesForWriting.BatteryChangeSettings.Value;

            if (btcSett.ContainsKey(DeviceBattery.Battery0))
                PreparePendingOperation(DeviceOperationKind.BC0_A, true);

            if (btcSett.ContainsKey(DeviceBattery.Battery1))
                PreparePendingOperation(DeviceOperationKind.BC1_A, true);

            return PerformPendingSequenceOperationsAsync();
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}