using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class CommunicationManagementForDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        public CommunicationManagementForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            IDeviceOperation opeSacComm = PreparePendingOperation(DeviceOperationKind.CAS_S, valuesForWriting.IsSacCommunicationEnabled.IsValid
                                                                  && valuesForWriting.IsSacCommunicationEnabled.Value != device.IsSacCommunicationEnabled.Value);

            PreparePendingOperation(DeviceOperationKind.CAL_S, (valuesForWriting.AwakeningTime1.Value.TryPackTimeHHmm() != device.AwakeningTime1.Value.TryPackTimeHHmm()
                                    || valuesForWriting.AwakeningTime2.Value.TryPackTimeHHmm() != device.AwakeningTime2.Value.TryPackTimeHHmm()
                                    || valuesForWriting.AwakeningTime3.Value.TryPackTimeHHmm() != device.AwakeningTime3.Value.TryPackTimeHHmm()
                                    || valuesForWriting.AwakeningTime4.Value.TryPackTimeHHmm() != device.AwakeningTime4.Value.TryPackTimeHHmm())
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

            PreparePendingOperation(DeviceOperationKind.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            PreparePendingOperation(DeviceOperationKind.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationKind.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                               || valuesForWriting.Password.Value != device.Password.Value);
            PreparePendingOperation(DeviceOperationKind.PLM_S, valuesForWriting.PLMN.Value != device.PLMN.Value);

            bool planNeeded = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan.Value, device.PhysicalChannelInformationPlan.Value);
            bool plan2Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan2.Value, device.PhysicalChannelInformationPlan2.Value);
            bool plan3Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan3.Value, device.PhysicalChannelInformationPlan3.Value);
            bool plan4Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan4.Value, device.PhysicalChannelInformationPlan4.Value);
            bool plan5Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan5.Value, device.PhysicalChannelInformationPlan5.Value);
            bool plan6Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan6.Value, device.PhysicalChannelInformationPlan6.Value);

            PreparePendingOperation(DeviceOperationKind.CHP_S, planNeeded || plan2Needed || plan3Needed || plan4Needed || plan5Needed || plan6Needed);
            PreparePendingOperation(DeviceOperationKind.MAP_S, true);

            PreparePendingOperation(DeviceOperationKind.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                    || valuesForWriting.Port.Value != device.Port.Value);

            PreparePendingOperation(DeviceOperationKind.MRF_A, valuesForWriting.PM1NetworkStatus.Value is not null
                                    && device.PM1NetworkStatus.Value is not null
                                    && valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode)
                                    != device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode));

            PreparePendingOperation(DeviceOperationKind.PCN_S, valuesForWriting.CommunicationPrioritySsmIcon250Lte.Value != device.CommunicationPrioritySsmIcon250Lte.Value);

            PreparePendingOperation(DeviceOperationKind.NBM_S, valuesForWriting.NBIoTMode.Value != device.NBIoTMode.Value);

            PreparePendingOperation(DeviceOperationKind.PCM_S, valuesForWriting.PairingCommunicationModule.Value != device.CurrentPairingCommunicationModule.ToPairingCommunicationModuleWriting());

            PreparePendingOperation(DeviceOperationKind.CBS_S,
                                    valuesForWriting.SetCommunicationBandCatMLte01.Value != device.SetCommunicationBandCatMLte01.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte02.Value != device.SetCommunicationBandCatMLte02.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte03.Value != device.SetCommunicationBandCatMLte03.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte04.Value != device.SetCommunicationBandCatMLte04.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte05.Value != device.SetCommunicationBandCatMLte05.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte08.Value != device.SetCommunicationBandCatMLte08.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte12.Value != device.SetCommunicationBandCatMLte12.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte13.Value != device.SetCommunicationBandCatMLte13.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte18.Value != device.SetCommunicationBandCatMLte18.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte19.Value != device.SetCommunicationBandCatMLte19.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte20.Value != device.SetCommunicationBandCatMLte20.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte25.Value != device.SetCommunicationBandCatMLte25.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte26.Value != device.SetCommunicationBandCatMLte26.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte31.Value != device.SetCommunicationBandCatMLte31.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte66.Value != device.SetCommunicationBandCatMLte66.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte72.Value != device.SetCommunicationBandCatMLte72.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte73.Value != device.SetCommunicationBandCatMLte73.Value
                                    || valuesForWriting.SetCommunicationBandCatMLte85.Value != device.SetCommunicationBandCatMLte85.Value

                                    || valuesForWriting.SetCommunicationBandNBIoTLte01.Value != device.SetCommunicationBandNBIoTLte01.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte02.Value != device.SetCommunicationBandNBIoTLte02.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte03.Value != device.SetCommunicationBandNBIoTLte03.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte04.Value != device.SetCommunicationBandNBIoTLte04.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte05.Value != device.SetCommunicationBandNBIoTLte05.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte08.Value != device.SetCommunicationBandNBIoTLte08.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte12.Value != device.SetCommunicationBandNBIoTLte12.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte13.Value != device.SetCommunicationBandNBIoTLte13.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte18.Value != device.SetCommunicationBandNBIoTLte18.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte19.Value != device.SetCommunicationBandNBIoTLte19.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte20.Value != device.SetCommunicationBandNBIoTLte20.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte25.Value != device.SetCommunicationBandNBIoTLte25.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte28.Value != device.SetCommunicationBandNBIoTLte28.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte31.Value != device.SetCommunicationBandNBIoTLte31.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte66.Value != device.SetCommunicationBandNBIoTLte66.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte71.Value != device.SetCommunicationBandNBIoTLte71.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte72.Value != device.SetCommunicationBandNBIoTLte72.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte73.Value != device.SetCommunicationBandNBIoTLte73.Value
                                    || valuesForWriting.SetCommunicationBandNBIoTLte85.Value != device.SetCommunicationBandNBIoTLte85.Value);
        }

        private bool PhysicalChannelInformationPlanNeeded(PhysicalChannelInformationPlan planForWriting, PhysicalChannelInformationPlan planInDevice)
        {
            return planForWriting is not null && planInDevice is not null && (planForWriting.GetChannelBaudRate(PhysicalChannel.Channel_1a) != planInDevice.GetChannelBaudRate(PhysicalChannel.Channel_1a)
                                  || planForWriting.GetChannelBaudRate(PhysicalChannel.Channel_1b) != planInDevice.GetChannelBaudRate(PhysicalChannel.Channel_1b)
                                  || planForWriting.GetChannelBaudRate(PhysicalChannel.Channel_2a) != planInDevice.GetChannelBaudRate(PhysicalChannel.Channel_2a)
                                  || planForWriting.GetChannelBaudRate(PhysicalChannel.Channel_2b) != planInDevice.GetChannelBaudRate(PhysicalChannel.Channel_2b)
                                  || planForWriting.GetChannelBaudRate(PhysicalChannel.Channel_3a) != planInDevice.GetChannelBaudRate(PhysicalChannel.Channel_3a)
                                  || planForWriting.GetChannelBaudRate(PhysicalChannel.Channel_3b) != planInDevice.GetChannelBaudRate(PhysicalChannel.Channel_3b));
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
