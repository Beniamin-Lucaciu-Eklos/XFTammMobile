using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Meter
{
    public class ResetDiagnosticsForMeterDLMSActivityTask : DeviceActivityTaskForDlms
    {
        private static readonly TimeSpan ResetTimeout = TimeSpan.FromMilliseconds(30000);
        private const int ResetRetry = 3;

        public ResetDiagnosticsForMeterDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            //reset
            if (valuesForWriting.IsCurrentDiagnosticsToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.RSD_A, true);

            if (valuesForWriting.IsMetrologicalEventToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.RLM_A, true);

            if (valuesForWriting.IsNonMetrologicalEventToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.RLE_A, true);

            //Rilettura
            if (valuesForWriting.IsMetrologicalEventToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.LBM_G, true);

            PreparePendingOperation(DeviceOperationKind.LBE_G, true);
            IDeviceOperation opeDiag = PreparePendingOperation(DeviceOperationKind.DCO_G, true);
            opeDiag.IsCritical = false;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}