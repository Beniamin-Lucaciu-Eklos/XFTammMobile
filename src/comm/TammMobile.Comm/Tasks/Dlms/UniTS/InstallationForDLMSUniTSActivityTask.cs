using System;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class InstallationForDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        public InstallationForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                if (Activity.Device.Model.Kind == DeviceModelKind.MetersitDomusNextGprsDlms
                    && Activity.CurrentSequence.Any(x => x.Result == DeviceOperationResult.Successful && x.IsExecuted))
                {
                    var opeResetDiagnostics = Activity.CurrentSequence.FirstOrDefault(DeviceOperationKind.RSD_A);
                    if (opeResetDiagnostics is not null)
                        opeResetDiagnostics.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("ActivityPerformedSuccessfully"));
                }

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                        throw new TaskCanceledException();

                    await PerformChangeDeviceStatusToNormalOperationAsync().ConfigureAwait(false);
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

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.RSD_A, true);

            PreparePendingOperation(DeviceOperationKind.PDR_S, valuesForWriting.SupplyPointCode.Value != device.SupplyPointCode.Value);
            PreparePendingOperation(DeviceOperationKind.DIS_S, valuesForWriting.Disco.Value != device.Disco.Value);
            PreparePendingOperation(DeviceOperationKind.TZO_S, valuesForWriting.TimeZone.Value != device.TimeZone.Value);
            PreparePendingOperation(DeviceOperationKind.DST_S, true);
            if (valuesForWriting.TimeZone.Value is not null && valuesForWriting.TimeZone.Value.SupportsDLSBeginEndSettings())
            {
                IDeviceOperation opeDSS = PreparePendingOperation(DeviceOperationKind.DSS_S, true);
                if (opeDSS is not null)
                    opeDSS.IsCritical = false;
            }

            IDeviceOperation opeClock = PreparePendingOperation(DeviceOperationKind.CLO_S, true);
            if (opeClock is not null)
                opeClock.IsCritical = device.Status.Value == DeviceStatus.NotConfigured;

            PreparePendingOperation(DeviceOperationKind.GAS_S, valuesForWriting.StartOfConventionalGasDay.Value.TryPackTimeHHmm() != device.StartOfConventionalGasDay.Value.TryPackTimeHHmm());

            PreparePendingOperation(DeviceOperationKind.CAL_S, valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm()
                                    || valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm()
                                    || valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm()
                                    || valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm()
                                    || valuesForWriting.WakeUpDurationMinutes.Value != device.WakeUpDurationMinutes.Value);

            PreparePendingOperation(DeviceOperationKind.PS1_S, valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm()
                                    || valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm()
                                    || valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm()
                                    || valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm()
                                    || valuesForWriting.PM1RandomAwakeningTime.Value.TryPackTimeHHmm() != device.PM1RandomAwakeningTime.Value.TryPackTimeHHmm()

                                    || valuesForWriting.PushSchedulerSettings1OnOpenedAndClosedValve.Value != device.PushSchedulerSettings1OnOpenedAndClosedValve.Value
                                    || valuesForWriting.PushSchedulerSettings2OnOpenedAndClosedValve.Value != device.PushSchedulerSettings2OnOpenedAndClosedValve.Value
                                    || valuesForWriting.PushSchedulerSettings3OnOpenedAndClosedValve.Value != device.PushSchedulerSettings3OnOpenedAndClosedValve.Value
                                    || valuesForWriting.PushSchedulerSettings4OnOpenedAndClosedValve.Value != device.PushSchedulerSettings4OnOpenedAndClosedValve.Value
                                    || valuesForWriting.PushSchedulerSettings1OnClosedValve.Value != device.PushSchedulerSettings1OnClosedValve.Value
                                    || valuesForWriting.PushSchedulerSettings2OnClosedValve.Value != device.PushSchedulerSettings2OnClosedValve.Value
                                    || valuesForWriting.PushSchedulerSettings3OnClosedValve.Value != device.PushSchedulerSettings3OnClosedValve.Value
                                    || valuesForWriting.PushSchedulerSettings4OnClosedValve.Value != device.PushSchedulerSettings4OnClosedValve.Value
                                    || valuesForWriting.PushSchedulerSettings1OnOrphanState.Value != device.PushSchedulerSettings1OnOrphanState.Value
                                    || valuesForWriting.PushSchedulerSettings2OnOrphanState.Value != device.PushSchedulerSettings2OnOrphanState.Value
                                    || valuesForWriting.PushSchedulerSettings3OnOrphanState.Value != device.PushSchedulerSettings3OnOrphanState.Value
                                    || valuesForWriting.PushSchedulerSettings4OnOrphanState.Value != device.PushSchedulerSettings4OnOrphanState.Value

                                    || valuesForWriting.PushSetupRandomisationStartIntervalOnOpenedAndClosedValve.Value.TryPackTimeHHmm()
                                                        != device.PushSetupRandomisationStartIntervalOnOpenedAndClosedValve.Value.TryPackTimeHHmm()
                                    || valuesForWriting.PushSetupRandomisationStartIntervalOnClosedValve.Value.TryPackTimeHHmm()
                                                        != device.PushSetupRandomisationStartIntervalOnClosedValve.Value.TryPackTimeHHmm()
                                    || valuesForWriting.PushSetupRandomisationStartIntervalOnOrphanState.Value.TryPackTimeHHmm()
                                                        != device.PushSetupRandomisationStartIntervalOnOrphanState.Value.TryPackTimeHHmm()

                                    || valuesForWriting.PushSchedulerSettings1OnScheduler1.Value != device.PushSchedulerSettings1OnScheduler1.Value
                                    || valuesForWriting.PushSchedulerSettings2OnScheduler1.Value != device.PushSchedulerSettings2OnScheduler1.Value
                                    || valuesForWriting.PushSchedulerSettings3OnScheduler1.Value != device.PushSchedulerSettings3OnScheduler1.Value
                                    || valuesForWriting.PushSchedulerSettings1OnScheduler2.Value != device.PushSchedulerSettings1OnScheduler2.Value
                                    || valuesForWriting.PushSchedulerSettings2OnScheduler2.Value != device.PushSchedulerSettings2OnScheduler2.Value
                                    || valuesForWriting.PushSchedulerSettings3OnScheduler2.Value != device.PushSchedulerSettings3OnScheduler2.Value
                                    || valuesForWriting.PushSchedulerSettings1OnScheduler3.Value != device.PushSchedulerSettings1OnScheduler3.Value
                                    || valuesForWriting.PushSchedulerSettings2OnScheduler3.Value != device.PushSchedulerSettings2OnScheduler3.Value
                                    || valuesForWriting.PushSchedulerSettings3OnScheduler3.Value != device.PushSchedulerSettings3OnScheduler3.Value

                                    || valuesForWriting.PushSetupRandomisationStartIntervalOnScheduler1.Value.TryPackTimeHHmm()
                                                        != device.PushSetupRandomisationStartIntervalOnScheduler1.Value.TryPackTimeHHmm()
                                    || valuesForWriting.PushSetupRandomisationStartIntervalOnScheduler2.Value.TryPackTimeHHmm()
                                                        != device.PushSetupRandomisationStartIntervalOnScheduler2.Value.TryPackTimeHHmm()
                                    || valuesForWriting.PushSetupRandomisationStartIntervalOnScheduler3.Value.TryPackTimeHHmm()
                                                        != device.PushSetupRandomisationStartIntervalOnScheduler3.Value.TryPackTimeHHmm());


            PreparePendingOperation(DeviceOperationKind.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value || valuesForWriting.Port.Value != device.Port.Value);

            valuesForWriting.IsSacCommunicationEnabled.SetValue(true);
            PreparePendingOperation(DeviceOperationKind.CAS_S, valuesForWriting.IsSacCommunicationEnabled.Value != device.IsSacCommunicationEnabled.Value);

            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationKind.PPP_S, valuesForWriting.Username.Value != device.Username.Value || valuesForWriting.Password.Value != device.Password.Value);
            PreparePendingOperation(DeviceOperationKind.PLM_S, valuesForWriting.PLMN.Value != device.PLMN.Value);

            PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            PreparePendingOperation(DeviceOperationKind.PRT_S, valuesForWriting.MinimumPressureThreshold.Value != device.MinimumPressureThreshold.Value
                                                               || valuesForWriting.MaximumPressureThreshold.Value != device.MaximumPressureThreshold.Value
                                                               || valuesForWriting.LowPressureThreshold.Value != device.LowPressureThreshold.Value
                                                               || valuesForWriting.HighPressureThreshold.Value != device.HighPressureThreshold.Value);

            UniTSPM1NetworkStatusModeFlags rfFlag = new UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode.RFMode, true);
            valuesForWriting.PM1NetworkStatus.SetValue(rfFlag);
            PreparePendingOperation(DeviceOperationKind.MRF_A, device.PM1NetworkStatus.Value is null
                                    || (valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode) != device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode)));

            PreparePendingOperation(DeviceOperationKind.NBM_S, valuesForWriting.NBIoTMode.Value != device.NBIoTMode.Value);
            PreparePendingOperation(DeviceOperationKind.PCM_S, valuesForWriting.PairingCommunicationModule.Value != device.CurrentPairingCommunicationModule.ToPairingCommunicationModuleWriting());

            IDeviceOperation opeDiag = PreparePendingOperation(DeviceOperationKind.DCO_G, true);
            opeDiag.IsCritical = false;
        }

        private async Task PerformChangeDeviceStatusToNormalOperationAsync()
        {
            IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SCN_A);

            if (!CanPerform(opeSetStatus.Description))
                throw new TaskCanceledException();

            if (Activity.Device.Status.Value != DeviceStatus.Normal)
            {
                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
                DeviceStatusForUniTSMethod methDeviceStatus = new DeviceStatusForUniTSMethod(Adapter.Device);

                await PerformOperationAsync(opeSetStatus, methDeviceStatus).ConfigureAwait(false);

                if (Activity.Device.Model.Kind == DeviceModelKind.MetersitDomusNextGprsDlms)
                {
                    opeSetStatus.SetResultAsNotApplicable();
                }
            }
            else
            {
                opeSetStatus.SetResultAsSkipped();
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
