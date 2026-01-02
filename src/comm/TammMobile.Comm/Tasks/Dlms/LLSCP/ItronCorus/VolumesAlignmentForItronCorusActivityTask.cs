using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Meter
{
    public class VolumesAlignmentForItronCorusActivityTask : DeviceActivityTaskForDlms
    {
        public VolumesAlignmentForItronCorusActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            PreparePendingOperation(DeviceOperationKind.TVM_S, valuesForWriting.VM.Value != device.VM.Value);

            PreparePendingOperation(DeviceOperationKind.VME_S, valuesForWriting.VME.Value != device.VME.Value);

        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
