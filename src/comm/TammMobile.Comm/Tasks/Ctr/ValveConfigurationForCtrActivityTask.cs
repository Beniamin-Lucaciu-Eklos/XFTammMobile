using System;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr
{
    public class ValveConfigurationForCtrActivityTask : DeviceActivityTaskForCtr
    {
        public ValveConfigurationForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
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

                await Adapter.ConnectAsync(DeviceAssociationKind.Public,
                                            Adapter.Device.CommSessionData.CurrentBaudRate,
                                            CtrSettings.DefaultStopBits,
                                            CtrSettings.DefaultOpenTimeout,
                                            CtrSettings.DefaultResponseTimeout,
                                            CtrSettings.DefaultCloseTimeout,
                                            CtrSettings.DefaultRetries,
                                            false,
                                            CancellationToken)
                                .ConfigureAwait(false);

                if (!CanPerform(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.PGV_S), 20))
                    throw new TaskCanceledException();

                IDeviceSequence sequence = CreateTemporarySequence();

                IDeviceOperation ope = sequence.Add(DeviceOperationKind.PGS_A);
                if (!CanPerform(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.PGV_S), 30))
                {
                    throw new TaskCanceledException();
                }
                await PerformOperationAsync(ope).ConfigureAwait(false);

                if (!CanPerform(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.PGV_S), 50))
                    throw new TaskCanceledException();

                PreparePendingOperations();
                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                await WaitWithProgressAsync(5, ClientResources.GetLocalizedDBDescription(DeviceOperationKind.PGV_S)).ConfigureAwait(false);

                IDeviceOperation ope1 = sequence.Add(DeviceOperationKind.PGB_A);
                await PerformOperationAsync(ope1).ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                try
                {
                    await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                }
                catch
                {
                    //intentionally empty
                }
                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            ITMDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationKind.PGV_S,
                                    valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value != device.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value
                                    || valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value != device.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value
                                    || valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.Value != device.ValveMustBeClosedWhenCriticalBatteryLevel.Value
                                    || valuesForWriting.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value != device.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value
                                    || valuesForWriting.ValveMustBeClosedWhenTooLongBatteryChange.Value != device.ValveMustBeClosedWhenTooLongBatteryChange.Value
                                    || valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.Value != device.ValveMustBeClosedWhenMeasuringSystemFault.Value
                                    || valuesForWriting.ValveCannotBeClosedOnSpecialDays.Value != device.ValveCannotBeClosedOnSpecialDays.Value
                                    || valuesForWriting.ValveMandatoryTestOnLossInOpening.Value != device.ValveMandatoryTestOnLossInOpening.Value
                                    || (valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value
                                        && valuesForWriting.ValveTamperingAttemptsThreshold.Value != device.ValveTamperingAttemptsThreshold.Value)
                                    || (valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value
                                        && valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value != device.ValveNumberOfDaysWithoutCommsThreshold.Value)
                                    || valuesForWriting.LeakageTestDuration.Value != device.LeakageTestDuration.Value
                                    || valuesForWriting.LeakageGasFlow.Value != device.LeakageGasFlow.Value
                                    || valuesForWriting.ValveClosedDueToExhaustedPasswordAttempts.Value != device.ValveClosedDueToExhaustedPasswordAttempts.Value
                                    || valuesForWriting.ValveClosedDueToExhaustedOpenAttempsDuringLeak.Value != device.ValveClosedDueToExhaustedOpenAttempsDuringLeak.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }

    }
}
