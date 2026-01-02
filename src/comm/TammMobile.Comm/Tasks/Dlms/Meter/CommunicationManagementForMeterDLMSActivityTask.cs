using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Meter
{
    public class CommunicationManagementForMeterDLMSActivityTask : DeviceActivityTaskForDlms
    {
        public CommunicationManagementForMeterDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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
            ITMDevice device = Activity.Device;

            bool enableSacCommunicationNeeded = valuesForWriting.IsSacCommunicationEnabled.IsValid && valuesForWriting.IsSacCommunicationEnabled.Value != device.IsSacCommunicationEnabled.Value;

            IDeviceOperation opeSacComm = PreparePendingOperation(DeviceOperationKind.CAS_S, enableSacCommunicationNeeded);

            bool wakeUpNeeded = valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm()
                || valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm()
                || valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm()
                || valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm()
                || valuesForWriting.WakeUpDurationMinutes.Value != device.WakeUpDurationMinutes.Value;

            PreparePendingOperation(DeviceOperationKind.CAL_S, wakeUpNeeded || (enableSacCommunicationNeeded && opeSacComm is null));


            PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationKind.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                                || valuesForWriting.Password.Value != device.Password.Value);

            PreparePendingOperation(DeviceOperationKind.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                                                || valuesForWriting.Port.Value != device.Port.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
