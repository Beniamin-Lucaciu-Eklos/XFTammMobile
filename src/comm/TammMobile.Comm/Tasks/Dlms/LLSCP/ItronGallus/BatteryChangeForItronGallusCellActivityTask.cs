using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.ItronGallus
{
    public class BatteryChangeForItronGallusCellActivityTask : DeviceActivityTaskForDlms
    {
        public BatteryChangeForItronGallusCellActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                switch (Activity.CurrentSequence.Id)
                {
                    case SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_GRANT_AUTH:
                        await PerformBatteryChangeGrantAuthorizationAsync().ConfigureAwait(false);
                        break;

                    case SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_INITIALIZE_AND_REVOKE_AUTH:
                        await PerformBatteryChangeInitializeAndRevokeAuthorizationAsync().ConfigureAwait(false);
                        break;

                    default:
                        throw new InvalidOperationException();
                }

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

        private async Task PerformBatteryChangeGrantAuthorizationAsync()
        {
            PreparePendingOperation(DeviceOperationKind.BTA_S, true);
            IDeviceValues values = Activity.Device;

            BatteryChangeSettings btcSett = Activity.ValuesForWriting.BatteryChangeSettings.Value;
            if (btcSett.ContainsKey(DeviceBattery.Battery0))
            {
                values.BatteryChangeSettings.SetValue(new BatteryChangeSettings());
                values.BatteryChangeSettings.Value.Add(DeviceBattery.Battery0, new BatteryInfo(true));
            }
            else if (btcSett.ContainsKey(DeviceBattery.Battery1))
            {
                values.BatteryChangeSettings.SetValue(new BatteryChangeSettings());
                values.BatteryChangeSettings.Value.Add(DeviceBattery.Battery1, new BatteryInfo(true));
            }

            await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);
        }

        private async Task PerformBatteryChangeInitializeAndRevokeAuthorizationAsync()
        {
            BatteryChangeSettings btcSett = Activity.Device.BatteryChangeSettings.Value;

            if (btcSett.ContainsKey(DeviceBattery.Battery0))
                PreparePendingOperation(DeviceOperationKind.BC0_A, true);
            if (btcSett.ContainsKey(DeviceBattery.Battery1))
                PreparePendingOperation(DeviceOperationKind.BC1_A, true);

            await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

            //Dà accesso negato ma sembra funzionare, bug Itron: non lo visualizziamo a video
            IDeviceOperation ope = CreateTemporarySequence().Add(DeviceOperationKind.BTA_S);
            if (ope is not null)
            {
                ope.IsCritical = false;
                await PerformOperationAsync(ope).ConfigureAwait(false);
            }
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}