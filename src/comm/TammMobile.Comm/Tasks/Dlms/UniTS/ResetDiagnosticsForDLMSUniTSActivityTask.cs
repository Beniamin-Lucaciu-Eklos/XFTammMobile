using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class ResetDiagnosticsForDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        public static readonly TimeSpan DefaultGatewayResetResponseTimeout = TimeSpan.FromMilliseconds(45000);

        public ResetDiagnosticsForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                if (Adapter.Device.Model.Kind != Core.Devices.Models.DeviceModelKind.DigicomGateway)
                {
                    await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(),
                                               Activity.Device.Model.CommParameters.LongOperationResponseTimeout,
                                               CancellationToken)
                      .ConfigureAwait(false);
                }
                else
                {
                    await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(),
                                               DefaultGatewayResetResponseTimeout,
                                               CancellationToken)
                      .ConfigureAwait(false);
                }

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

            if (valuesForWriting.IsNotEnrolledListToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.RNE_A, true);

            if (valuesForWriting.IsEnrolledListToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.RED_A, true);

            if (valuesForWriting.IsWhiteListToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.RWH_A, true);

            if (valuesForWriting.IsBlackListToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.RBL_A, true);

            //Rilettura
            if (valuesForWriting.IsMetrologicalEventToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.LBM_G, true);

            if (valuesForWriting.IsNotEnrolledListToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.NED_G, true);

            if (valuesForWriting.IsEnrolledListToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.EDL_G, true);

            if (valuesForWriting.IsWhiteListToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.WHL_G, true);

            if (valuesForWriting.IsBlackListToBeReset.Value)
                PreparePendingOperation(DeviceOperationKind.BLL_G, true);

            PreparePendingOperation(DeviceOperationKind.LBE_G, true);

            IDeviceOperation opeDiag = PreparePendingOperation(DeviceOperationKind.DCO_G, true);
            opeDiag.IsCritical = false;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}