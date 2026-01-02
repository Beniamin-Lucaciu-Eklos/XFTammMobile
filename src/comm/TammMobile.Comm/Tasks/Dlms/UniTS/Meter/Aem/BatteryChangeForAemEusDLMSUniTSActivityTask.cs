using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Aem
{
    public class BatteryChangeForAemEusDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        public BatteryChangeForAemEusDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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
            if (Activity.Device.Status.Value != DeviceStatus.Maintenance)
            {
                IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SNM_A);
                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Maintenance);
                DeviceStatusForUniTSMethod methDeviceStatus = new DeviceStatusForUniTSMethod(Adapter.Device);
                await PerformOperationAsync(opeSetStatus, methDeviceStatus).ConfigureAwait(false);
            }

            PreparePendingOperation(DeviceOperationKind.BTA_S, true);

            await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);
        }

        private async Task PerformBatteryChangeInitializeAndRevokeAuthorizationAsync()
        {
            PreparePendingOperation(DeviceOperationKind.BCR_A, true);

            await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

            if (Activity.Device.Status.Value != DeviceStatus.Normal)
            {
                IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SMN_A);
                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
                DeviceStatusForUniTSMethod methDeviceStatus = new DeviceStatusForUniTSMethod(Adapter.Device);
                await PerformOperationAsync(opeSetStatus, methDeviceStatus).ConfigureAwait(false);
            }
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}