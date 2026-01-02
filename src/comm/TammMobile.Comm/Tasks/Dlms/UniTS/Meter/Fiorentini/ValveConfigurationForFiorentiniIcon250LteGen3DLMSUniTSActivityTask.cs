using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini
{
    public class ValveConfigurationForFiorentiniIcon250LteGen3DLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private bool IsManagementAssociationNeeded { get; set; }

        public ValveConfigurationForFiorentiniIcon250LteGen3DLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            PreparePendingOperation(DeviceOperationKind.PGV_S,
                                    valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value != device.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value
                                    || valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value != device.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value
                                    || valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.Value != device.ValveMustBeClosedWhenCriticalBatteryLevel.Value
                                    || valuesForWriting.ValveMustBeCloseWhenPowerRestoredAfterInterruption.Value != device.ValveMustBeCloseWhenPowerRestoredAfterInterruption.Value
                                    || valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.Value != device.ValveMustBeClosedWhenMeasuringSystemFault.Value
                                    || valuesForWriting.ValveMustBeClosedWhenEnableLeakageTestAndFail.Value != device.ValveMustBeClosedWhenEnableLeakageTestAndFail.Value
                                    || valuesForWriting.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Value != device.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Value
                                    || valuesForWriting.ValveMustBeClosedWhenPressureIsOutOfRange.Value != device.ValveMustBeClosedWhenPressureIsOutOfRange.Value
                                    || valuesForWriting.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Value != device.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Value
                                    || valuesForWriting.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Value != device.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Value
                                    || valuesForWriting.ValveMustBeClosedWhenAirDetectedIntoGasPipe.Value != device.ValveMustBeClosedWhenAirDetectedIntoGasPipe.Value
                                    || valuesForWriting.ValveMustBeClosedWhenEarthquakeIsDetected.Value != device.ValveMustBeClosedWhenEarthquakeIsDetected.Value);

            var opeTatSet = PreparePendingOperation(DeviceOperationKind.TAT_S,
                                    valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value
                                    && valuesForWriting.ValveTamperingAttemptsThreshold.Value != device.ValveTamperingAttemptsThreshold.Value);
            IsManagementAssociationNeeded = opeTatSet is not null && opeTatSet.IsPending;

            PreparePendingOperation(DeviceOperationKind.SGC_S,
                                    valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value
                                    && valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value != device.ValveNumberOfDaysWithoutCommsThreshold.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
