using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.IEC21.Attributes.Metersit.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Metersit
{
    public class InstallationForIEC21MetersitNBIoTActivityTask : DeviceActivityTaskForIEC21
    {
        public const int MajorMetersitFirmwareVersion191 = 191;

        public InstallationForIEC21MetersitNBIoTActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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

                await Adapter.ConnectAsync(Adapter.Device.Model.User0Password, Adapter.Device.Model.User0PasswordTypeId,
                                            withAuthentication: true, CancellationToken)
                                .ConfigureAwait(false);

                PreparePendingOperations();

                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                        throw new TaskCanceledException();

                    await PerformChangeDeviceStatusOperationAsync().ConfigureAwait(false);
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

            PreparePendingOperation(DeviceOperationKind.PDR_S, valuesForWriting.SupplyPointCode.Value != device.SupplyPointCode.Value);

            IDeviceOperation opeDst = PreparePendingOperation(DeviceOperationKind.DST_S, true);
            if (opeDst != null)
                opeDst.IsCritical = false;

            valuesForWriting.LocalDateTime.SetValue(DateTime.Now);
            PreparePendingOperation(DeviceOperationKind.CLO_S, true);
            PreparePendingOperation(DeviceOperationKind.APM_G, true);
            //I dati del profilo passivo vanno sempre riscritti tutti, mantenere l'ordinamento
            PreparePendingOperation(DeviceOperationKind.APN_S, true);
            PreparePendingOperation(DeviceOperationKind.PPP_S, true);
            PreparePendingOperation(DeviceOperationKind.SAC_S, true);
            PreparePendingOperation(DeviceOperationKind.PIN_S, true);

            PreparePendingOperation(DeviceOperationKind.PLM_S, valuesForWriting.PLMN.Value != device.PLMN.Value);
            //Aggiornamento orario da scrivere, serve per attivare il profilo
            PreparePendingOperation(DeviceOperationKind.APG_A, true);
            //Tutto ciò che è orario va messo dopo la set del clock sennò li calcola male il device		

            PreparePendingOperation(DeviceOperationKind.PS1_S,
                valuesForWriting.PM1RandomAwakeningTime.Value.TryPackTimeHHmm() != device.PM1RandomAwakeningTime.Value.TryPackTimeHHmm() ||
                valuesForWriting.PushSchedulerSettings1OnOpenedAndClosedValve.Value != device.PushSchedulerSettings1OnOpenedAndClosedValve.Value ||
                valuesForWriting.PushSchedulerSettings2OnOpenedAndClosedValve.Value != device.PushSchedulerSettings2OnOpenedAndClosedValve.Value ||
                valuesForWriting.PushSchedulerSettings3OnOpenedAndClosedValve.Value != device.PushSchedulerSettings3OnOpenedAndClosedValve.Value ||
                valuesForWriting.PushSchedulerSettings4OnOpenedAndClosedValve.Value != device.PushSchedulerSettings4OnOpenedAndClosedValve.Value ||
                valuesForWriting.PushSchedulerSettings1OnClosedValve.Value != device.PushSchedulerSettings1OnClosedValve.Value ||
                valuesForWriting.PushSchedulerSettings2OnClosedValve.Value != device.PushSchedulerSettings2OnClosedValve.Value ||
                valuesForWriting.PushSchedulerSettings3OnClosedValve.Value != device.PushSchedulerSettings3OnClosedValve.Value ||
                valuesForWriting.PushSchedulerSettings4OnClosedValve.Value != device.PushSchedulerSettings4OnClosedValve.Value ||
                valuesForWriting.PushSchedulerSettings1OnOrphanState.Value != device.PushSchedulerSettings1OnOrphanState.Value ||
                valuesForWriting.PushSchedulerSettings2OnOrphanState.Value != device.PushSchedulerSettings2OnOrphanState.Value ||
                valuesForWriting.PushSchedulerSettings3OnOrphanState.Value != device.PushSchedulerSettings3OnOrphanState.Value ||
                valuesForWriting.PushSchedulerSettings4OnOrphanState.Value != device.PushSchedulerSettings4OnOrphanState.Value ||
                valuesForWriting.PushSetupRandomisationStartIntervalOnOpenedAndClosedValve.Value.TryPackTimeHHmm() != device.PushSetupRandomisationStartIntervalOnOpenedAndClosedValve.Value.TryPackTimeHHmm() ||
                valuesForWriting.PushSetupRandomisationStartIntervalOnClosedValve.Value.TryPackTimeHHmm() != device.PushSetupRandomisationStartIntervalOnClosedValve.Value.TryPackTimeHHmm() ||
                valuesForWriting.PushSetupRandomisationStartIntervalOnOrphanState.Value.TryPackTimeHHmm() != device.PushSetupRandomisationStartIntervalOnOrphanState.Value.TryPackTimeHHmm() ||
                valuesForWriting.PushSetupRandomisationStartIntervalOnScheduler1.Value.TryPackTimeHHmm() != device.PushSetupRandomisationStartIntervalOnScheduler1.Value.TryPackTimeHHmm() ||
                valuesForWriting.PushSetupRandomisationStartIntervalOnScheduler2.Value.TryPackTimeHHmm() != device.PushSetupRandomisationStartIntervalOnScheduler2.Value.TryPackTimeHHmm() ||
                valuesForWriting.PushSetupRandomisationStartIntervalOnScheduler3.Value.TryPackTimeHHmm() != device.PushSetupRandomisationStartIntervalOnScheduler3.Value.TryPackTimeHHmm() ||
                valuesForWriting.PushSchedulerSettings1OnScheduler1.Value != device.PushSchedulerSettings1OnScheduler1.Value ||
                valuesForWriting.PushSchedulerSettings2OnScheduler1.Value != device.PushSchedulerSettings2OnScheduler1.Value ||
                valuesForWriting.PushSchedulerSettings3OnScheduler1.Value != device.PushSchedulerSettings3OnScheduler1.Value ||
                valuesForWriting.PushSchedulerSettings1OnScheduler2.Value != device.PushSchedulerSettings1OnScheduler2.Value ||
                valuesForWriting.PushSchedulerSettings2OnScheduler2.Value != device.PushSchedulerSettings2OnScheduler2.Value ||
                valuesForWriting.PushSchedulerSettings3OnScheduler2.Value != device.PushSchedulerSettings3OnScheduler2.Value ||
                valuesForWriting.PushSchedulerSettings1OnScheduler3.Value != device.PushSchedulerSettings1OnScheduler3.Value ||
                valuesForWriting.PushSchedulerSettings2OnScheduler3.Value != device.PushSchedulerSettings2OnScheduler3.Value ||
                valuesForWriting.PushSchedulerSettings3OnScheduler3.Value != device.PushSchedulerSettings3OnScheduler3.Value);

            PreparePendingOperation(DeviceOperationKind.CAL_S,
                (valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm() ||
                valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm() ||
                valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm() ||
                valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm()) ||
                valuesForWriting.WakeUpDurationMinutes.Value != device.WakeUpDurationMinutes.Value);
        }

        private async Task PerformChangeDeviceStatusOperationAsync()
        {
            IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationKind.SCN_A);

            if (!CanPerform(opeSetStatus.Description, 100))
                throw new TaskCanceledException();

            if (Activity.Device.Status.Value != DeviceStatus.Normal)
            {
                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
                IEC21MetersitDeviceStatusAttribute methDeviceStatus = new IEC21MetersitDeviceStatusAttribute(Activity.Device);
                await PerformOperationAsync(opeSetStatus, methDeviceStatus).ConfigureAwait(false);
            }
            else
            {
                opeSetStatus.SetResultAsSkipped();
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
