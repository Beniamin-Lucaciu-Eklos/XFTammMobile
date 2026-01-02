using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini
{
    public class AdvancedSettingsForFiorentiniIcon250LteDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private bool IsManagementAssociationNeeded { get; set; }

        public AdvancedSettingsForFiorentiniIcon250LteDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                PreparePendingOperations();

                var associationKind = IsManagementAssociationNeeded ? DeviceAssociationKind.Management : Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind();

                await Adapter.ConnectAsync(associationKind, CancellationToken)
                        .ConfigureAwait(false);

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

            bool isNeeded;

            isNeeded = valuesForWriting.Status.Value != device.Status.Value;
            PreparePendingOperation(DeviceOperationKind.CST_A, isNeeded);

            if (valuesForWriting.PM1NetworkStatus.IsValid)
            {
                isNeeded = valuesForWriting.PM1NetworkStatus.Value.IfNotNull(x => x.GetFlag(DLMSPM1NetworkStatusMode.Orfano))
                            != device.PM1NetworkStatus.Value.IfNotNull(x => x.GetFlag(DLMSPM1NetworkStatusMode.Orfano));

                PreparePendingOperation(DeviceOperationKind.MCO_A, isNeeded);
            }

            IsManagementAssociationNeeded = false;

            var opePpn = PreparePendingOperation(DeviceOperationKind.PPN_S, valuesForWriting.ProverPulsesNumber.Value != device.ProverPulsesNumber.Value);
            IsManagementAssociationNeeded |= opePpn is not null
                                             && opePpn.IsPending
                                             && device.Model.Supports(TammDeviceFieldModelParam.PROVER_PULSES_NUMBER_WITH_KEYC);

            var opePpd = PreparePendingOperation(DeviceOperationKind.PPD_S, valuesForWriting.ProverPulseDuration.Value != device.ProverPulseDuration.Value);
            IsManagementAssociationNeeded |= opePpd is not null
                                             && opePpd.IsPending
                                             && device.Model.Supports(TammDeviceFieldModelParam.PROVER_PULSE_DURATION_WITH_KEYC);

            var opeCmk = PreparePendingOperation(DeviceOperationKind.CMK_A, !valuesForWriting.Keys.KeyC.IsNullOrWhiteSpace());
            IsManagementAssociationNeeded |= opeCmk is not null && opeCmk.IsPending;

            var opeCik = PreparePendingOperation(DeviceOperationKind.CIK_A, !valuesForWriting.Keys.KeyT.IsNullOrWhiteSpace());
            IsManagementAssociationNeeded |= opeCik is not null && opeCik.IsPending;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
