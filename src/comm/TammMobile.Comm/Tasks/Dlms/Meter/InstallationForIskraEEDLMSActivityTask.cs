using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Meter
{
    public class InstallationForIskraEEDLMSActivityTask : DeviceActivityTaskForDlms
    {
        public InstallationForIskraEEDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            PreparePendingOperation(DeviceOperationKind.MPI_S, valuesForWriting.SupplyPointCode.Value != device.SupplyPointCode.Value);
            IDeviceOperation opeClock = PreparePendingOperation(DeviceOperationKind.CLO_S, true);
            PreparePendingOperation(DeviceOperationKind.DST_S, true);

            valuesForWriting.ModemStatus.SetValue(ModemStatus.On);
            PreparePendingOperation(DeviceOperationKind.SMO_S, valuesForWriting.ModemStatus.IsValid && (valuesForWriting.ModemStatus.Value != device.ModemStatus.Value));

            PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);
            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationKind.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                               || valuesForWriting.Password.Value != device.Password.Value);


            bool sacOpeNeeded = (valuesForWriting.IPAddress.IsValid && valuesForWriting.IPAddress.Value != device.IPAddress.Value)
                               || (valuesForWriting.Port.IsValid && valuesForWriting.Port.Value != device.Port.Value);

            PreparePendingOperation(DeviceOperationKind.SAC_S, sacOpeNeeded);

            bool isINROpeNeeded = (valuesForWriting.InternalIPAddress.IsValid && valuesForWriting.InternalIPAddress.Value != device.InternalIPAddress.Value)
                                    || (valuesForWriting.InternalPort.IsValid && valuesForWriting.InternalPort.Value != device.InternalPort.Value);
            PreparePendingOperation(DeviceOperationKind.INR_S, isINROpeNeeded);

            bool wakeUpOpeNeeded = (valuesForWriting.PushFrequency1.IsValid && valuesForWriting.PushFrequency1.Value != device.PushFrequency1.Value)
                                    || (valuesForWriting.PushFrequency2.IsValid && valuesForWriting.PushFrequency2.Value != device.PushFrequency2.Value);
            PreparePendingOperation(DeviceOperationKind.CAL_S, wakeUpOpeNeeded);

            PreparePendingOperation(DeviceOperationKind.LPS_S, valuesForWriting.TraceLoadProfilePeriod.IsValid && valuesForWriting.TraceLoadProfilePeriod.Value != device.TraceLoadProfilePeriod.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}