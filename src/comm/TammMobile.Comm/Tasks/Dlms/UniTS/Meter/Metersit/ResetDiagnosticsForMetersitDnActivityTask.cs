using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class ResetDiagnosticsForMetersitDnActivityTask : DeviceActivityTaskForDlms
    {
        public ResetDiagnosticsForMetersitDnActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IDeviceOperation opeStartDiagnosticsReset = null;
                IDeviceOperation opeStartMetrologicalReset = null;
                IDeviceOperation opeStartNonMetrologicalReset = null;

                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                    .ConfigureAwait(false);

                IDeviceValues valuesForWriting = Activity.ValuesForWriting;

                if (valuesForWriting.IsCurrentDiagnosticsToBeReset.Value)
                {
                    opeStartDiagnosticsReset = Activity.CurrentSequence.Add(DeviceOperationKind.RSD_A);
                    await PerformOperationAsync(opeStartDiagnosticsReset).ConfigureAwait(false);
                }

                if (valuesForWriting.IsMetrologicalEventToBeReset.Value)
                {
                    opeStartMetrologicalReset = Activity.CurrentSequence.Add(DeviceOperationKind.RLM_A);
                    await PerformOperationAsync(opeStartMetrologicalReset).ConfigureAwait(false);
                }
                
                if (valuesForWriting.IsNonMetrologicalEventToBeReset.Value)
                {
                    opeStartNonMetrologicalReset = Activity.CurrentSequence.Add(DeviceOperationKind.RLE_A);
                    await PerformOperationAsync(opeStartNonMetrologicalReset).ConfigureAwait(false);
                }

                PreparePendingOperations();
                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                //Non valutare l'esito perchè il dispositivo va in stabilized
                if (valuesForWriting.IsCurrentDiagnosticsToBeReset.Value)
                    opeStartDiagnosticsReset.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("ActivityPerformedSuccessfully"));

                if (valuesForWriting.IsMetrologicalEventToBeReset.Value)
                    opeStartMetrologicalReset.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("ActivityPerformedSuccessfully"));

                if (valuesForWriting.IsNonMetrologicalEventToBeReset.Value)
                    opeStartNonMetrologicalReset.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("ActivityPerformedSuccessfully"));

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

            //Rilettura
            if (valuesForWriting.IsMetrologicalEventToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.LBM_G, true);

            if (valuesForWriting.IsNonMetrologicalEventToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.LBE_G, true);

            if (valuesForWriting.IsCurrentDiagnosticsToBeReset.Value)
            {
                IDeviceOperation opeDiag = PreparePendingOperation(DeviceOperationKind.DCO_G, true);
                opeDiag.IsCritical = false;
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}