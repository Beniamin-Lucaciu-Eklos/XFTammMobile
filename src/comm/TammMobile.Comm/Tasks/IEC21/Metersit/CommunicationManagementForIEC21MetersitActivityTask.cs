using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Metersit
{
    public class CommunicationManagementForIEC21MetersitActivityTask : DeviceActivityTaskForIEC21
    {
        public CommunicationManagementForIEC21MetersitActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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

                await Adapter
                    .ConnectAsync(Adapter.Device.Model.User0Password, Adapter.Device.Model.User0PasswordTypeId,
                                    withAuthentication: true, CancellationToken)
                    .ConfigureAwait(false);

                PreparePendingOperations();

                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                return new TrnTaskOutcome<Exception>(ex);
            }
            finally
            {
                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
            }
        }

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.PS1_S,
               (valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm() ||
               valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm() ||
               valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm() ||
               valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm()) ||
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

            PreparePendingOperation(DeviceOperationKind.CHP_S, valuesForWriting.RFChannel.Value is not null && device.RFChannel.Value is not null && valuesForWriting.RFChannel.Value != device.RFChannel.Value);

            PreparePendingOperation(DeviceOperationKind.MRF_A, valuesForWriting.PM1NetworkStatus.Value is not null && device.PM1NetworkStatus.Value is not null && valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode)
                                            != device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode));

            PreparePendingOperation(DeviceOperationKind.MRF_S, valuesForWriting.PM1NetworkStatus.Value is not null || valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione)
                                            != device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione));

            bool enableSacCommunicationNeeded = valuesForWriting.IsSacCommunicationEnabled.IsValid && valuesForWriting.IsSacCommunicationEnabled.Value != device.IsSacCommunicationEnabled.Value;

            PreparePendingOperation(DeviceOperationKind.CAS_S, enableSacCommunicationNeeded);

            //I dati del profilo passivo vanno sempre riscritti tutti, mantenere l'ordinamento

            PreparePendingOperation(DeviceOperationKind.APN_S, true);
            PreparePendingOperation(DeviceOperationKind.PPP_S, true);
            PreparePendingOperation(DeviceOperationKind.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                || valuesForWriting.Port.Value != device.Port.Value);
            PreparePendingOperation(DeviceOperationKind.PIN_S, true);

            //Aggiornamento orario da scrivere, serve per attivare il profilo
            valuesForWriting.LocalDateTime.SetValue(DateTime.Now);
            PreparePendingOperation(DeviceOperationKind.APG_A, true);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
