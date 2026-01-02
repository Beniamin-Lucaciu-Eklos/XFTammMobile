using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.MeterItalia
{
    public class BatteryChangeForMeterItaliaGsmActivityTask : DeviceActivityTaskForDlms
    {
        public BatteryChangeForMeterItaliaGsmActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

        private Task PerformBatteryChangeGrantAuthorizationAsync()
        {
            BatteryChangeSettings settings = Activity.ValuesForWriting.BatteryChangeSettings.Value;
            IDeviceValues values = Activity.ValuesForWriting;
            IDeviceValues valuesRead = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.BTA_S, true);

            int? deviceBatteryCapacity = Activity.ValuesForWriting.BatteryChangeSettings.Value is not null &&
                Activity.ValuesForWriting.BatteryChangeSettings.Value[DeviceBattery.Battery0].InitialCapacity is not null ? Activity.ValuesForWriting.BatteryChangeSettings.Value[DeviceBattery.Battery0].InitialCapacity : null;
            values.BatteryChangeSettings.Value.Add(DeviceBattery.Battery1, new BatteryInfo(deviceBatteryCapacity.HasValue ? deviceBatteryCapacity : Activity.Device.Model.SecondaryBatteryInitialCapacity, true));
            PreparePendingOperation(DeviceOperationKind.BI1_S, true);

            valuesRead.Battery0.Value.InitialCapacity = deviceBatteryCapacity;

            return PerformPendingSequenceOperationsAsync();
        }

        private Task PerformBatteryChangeInitializeAndRevokeAuthorizationAsync()
        {
            PreparePendingOperation(DeviceOperationKind.BCR_A, true);

            return PerformPendingSequenceOperationsAsync();
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }


}
