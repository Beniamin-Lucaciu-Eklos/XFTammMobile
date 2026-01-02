using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Meter
{
    public class ValveConfigurationForMeterDLMSActivityTask : DeviceActivityTaskForDlms
    {
        public ValveConfigurationForMeterDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            PreparePendingOperation(DeviceOperationKind.PGV_S, valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value != device.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value != device.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.Value != device.ValveMustBeClosedWhenCriticalBatteryLevel.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value != device.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenTooLongBatteryChange.Value != device.ValveMustBeClosedWhenTooLongBatteryChange.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.Value != device.ValveMustBeClosedWhenMeasuringSystemFault.Value
                                                                || valuesForWriting.ValveCannotBeClosedOnSpecialDays.Value != device.ValveCannotBeClosedOnSpecialDays.Value
                                                                || valuesForWriting.ValvePINNeededForOpening.Value != device.ValvePINNeededForOpening.Value
                                                                || valuesForWriting.ValveMandatoryTestOnLossInOpening.Value != device.ValveMandatoryTestOnLossInOpening.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenBackflowEvent.Value != device.ValveMustBeClosedWhenBackflowEvent.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.Value != device.ValveMustBeClosedWhenBatteryLowEvent.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenOverflowEvent.Value != device.ValveMustBeClosedWhenOverflowEvent.Value
                                                                || valuesForWriting.ValveMustBeClosedWhenTamperingEvent.Value != device.ValveMustBeClosedWhenTamperingEvent.Value);


            PreparePendingOperation(DeviceOperationKind.SGC_S, valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value
                                                                && valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value != device.ValveNumberOfDaysWithoutCommsThreshold.Value);

            PreparePendingOperation(DeviceOperationKind.VEP_S, valuesForWriting.ValvePINNeededForOpening.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
