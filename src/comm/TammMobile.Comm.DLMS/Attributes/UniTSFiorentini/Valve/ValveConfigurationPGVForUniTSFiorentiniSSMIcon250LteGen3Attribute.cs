using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTSFiorentini.Valve
{
    public class ValveConfigurationPGVForUniTSFiorentiniSSMIcon250LteGen3Attribute : DLMSAttribute<DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV_FIORENTINI_SSM_ICON250_LTE_GEN3 };

        public ValveConfigurationPGVForUniTSFiorentiniSSMIcon250LteGen3Attribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 3, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveConfigurationPGVForUniTSFiorentiniSSMIcon250LteGen3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsLongUnsigned((ushort)Value.Content); } }

        protected override void OnAcquireValue(object value)
        {
            ushort pgvFlag = (ushort)value;

            var valveConfiguration = new DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE();

            valveConfiguration.Content = (DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags)pgvFlag;

            SetValue(valveConfiguration);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ToValveConfigurationPGVFlagsForFiorentiniSSMIcon250LTE());
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(Value.MustBeClosedWhenCommAbsenceForAConfigurableTime, ValueException);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(Value.MustBeClosedWhenTamperingAttemptsAboveThreshold, ValueException);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.SetValue(Value.MustBeClosedWhenCriticalBatteryLevel, ValueException);
            valuesForReading.ValveMustBeCloseWhenPowerRestoredAfterInterruption.SetValue(Value.MustBeCloseWhenPowerRestoredAfterInterruption, ValueException);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.SetValue(Value.MustBeClosedWhenMeasuringSystemFault, ValueException);
            valuesForReading.ValveMustBeClosedWhenEnableLeakageTestAndFail.SetValue(Value.MustBeClosedWhenEnableLeakageTestAndFail, ValueException);
            valuesForReading.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.SetValue(Value.MustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute, ValueException);
            valuesForReading.ValveMustBeClosedWhenPressureIsOutOfRange.SetValue(Value.MustBeClosedWhenPressureIsOutOfRange, ValueException);
            valuesForReading.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.SetValue(Value.MustBeClosedWhenGasTemperatureIsOutOfRange, ValueException);
            valuesForReading.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.SetValue(Value.MustBeClosedWhenAmbientTemperatureIsOutOfRange, ValueException);
            valuesForReading.ValveMustBeClosedWhenAirDetectedIntoGasPipe.SetValue(Value.MustBeClosedWhenAirDetectedIntoGasPipe, ValueException);
            valuesForReading.ValveMustBeClosedWhenEarthquakeIsDetected.SetValue(Value.MustBeClosedWhenEarthquakeIsDetected, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE pgv = Value;

            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value, valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.ValueException);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value, valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.ValueException);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.SetValue(valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.Value, valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.ValueException);
            valuesForReading.ValveMustBeCloseWhenPowerRestoredAfterInterruption.SetValue(valuesForWriting.ValveMustBeCloseWhenPowerRestoredAfterInterruption.Value, valuesForWriting.ValveMustBeCloseWhenPowerRestoredAfterInterruption.ValueException);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.SetValue(valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.Value, valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.ValueException);
            valuesForReading.ValveMustBeClosedWhenEnableLeakageTestAndFail.SetValue(valuesForWriting.ValveMustBeClosedWhenEnableLeakageTestAndFail.Value, valuesForWriting.ValveMustBeClosedWhenEnableLeakageTestAndFail.ValueException);
            valuesForReading.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.SetValue(valuesForWriting.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Value, valuesForWriting.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.ValueException);
            valuesForReading.ValveMustBeClosedWhenPressureIsOutOfRange.SetValue(valuesForWriting.ValveMustBeClosedWhenPressureIsOutOfRange.Value, valuesForWriting.ValveMustBeClosedWhenPressureIsOutOfRange.ValueException);
            valuesForReading.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.SetValue(valuesForWriting.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Value, valuesForWriting.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.ValueException);
            valuesForReading.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.SetValue(valuesForWriting.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Value, valuesForWriting.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.ValueException);
            valuesForReading.ValveMustBeClosedWhenAirDetectedIntoGasPipe.SetValue(valuesForWriting.ValveMustBeClosedWhenAirDetectedIntoGasPipe.Value, valuesForWriting.ValveMustBeClosedWhenAirDetectedIntoGasPipe.ValueException);
            valuesForReading.ValveMustBeClosedWhenEarthquakeIsDetected.SetValue(valuesForWriting.ValveMustBeClosedWhenEarthquakeIsDetected.Value, valuesForWriting.ValveMustBeClosedWhenEarthquakeIsDetected.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeCloseWhenPowerRestoredAfterInterruption.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenEnableLeakageTestAndFail.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenPressureIsOutOfRange.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenAirDetectedIntoGasPipe.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenEarthquakeIsDetected.Invalidate(exInvalidate);
        }

        public override DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE Value { get; protected set; }
    }
}
