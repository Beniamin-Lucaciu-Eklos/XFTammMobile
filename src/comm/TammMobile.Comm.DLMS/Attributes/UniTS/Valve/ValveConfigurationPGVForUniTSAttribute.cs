using TammMobile.Comm.Shared.Types.Valve;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Valve
{
    public class ValveConfigurationPGVForUniTSAttribute : DLMSAttribute<ValveConfigurationPGV>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV };

        public ValveConfigurationPGVForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 3, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new ValveConfigurationPGV();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveConfigurationPGVForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsLongUnsigned((ushort)Value.Content); } }

        protected override void OnAcquireValue(object value)
        {
            ushort pgvFlag = (ushort)value;
            Value.Content = (ValveConfigurationPGVFlags)pgvFlag;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ToValveConfigurationPGVFlags());
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(Value.MustBeClosedWhenCommAbsenceForAConfigurableTime, ValueException);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(Value.MustBeClosedWhenTamperingAttemptsAboveThreshold, ValueException);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.SetValue(Value.MustBeClosedWhenCriticalBatteryLevel, ValueException);
            valuesForReading.ValveMustBeClosedWhenUnauthorizedBatteryChange.SetValue(Value.MustBeClosedWhenUnauthorizedBatteryChange, ValueException);
            valuesForReading.ValveMustBeClosedWhenTooLongBatteryChange.SetValue(Value.MustBeClosedWhenTooLongBatteryChange, ValueException);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.SetValue(Value.MustBeClosedWhenMeasuringSystemFault, ValueException);
            valuesForReading.ValveCannotBeClosedOnSpecialDays.SetValue(Value.CannotBeClosedOnSpecialDays, ValueException);
            valuesForReading.ValvePINNeededForOpening.SetValue(Value.PINNeededForOpening, ValueException);
            valuesForReading.ValveMandatoryTestOnLossInOpening.SetValue(Value.MandatoryTestOnLossInOpening, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value, valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.ValueException);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value, valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.ValueException);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.SetValue(valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.Value, valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.ValueException);
            valuesForReading.ValveMustBeClosedWhenUnauthorizedBatteryChange.SetValue(valuesForWriting.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value, valuesForWriting.ValveMustBeClosedWhenUnauthorizedBatteryChange.ValueException);
            valuesForReading.ValveMustBeClosedWhenTooLongBatteryChange.SetValue(valuesForWriting.ValveMustBeClosedWhenTooLongBatteryChange.Value, valuesForWriting.ValveMustBeClosedWhenTooLongBatteryChange.ValueException);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.SetValue(valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.Value, valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.ValueException);
            valuesForReading.ValveCannotBeClosedOnSpecialDays.SetValue(valuesForWriting.ValveCannotBeClosedOnSpecialDays.Value, valuesForWriting.ValveCannotBeClosedOnSpecialDays.ValueException);
            valuesForReading.ValvePINNeededForOpening.SetValue(valuesForWriting.ValvePINNeededForOpening.Value, valuesForWriting.ValvePINNeededForOpening.ValueException);
            valuesForReading.ValveMandatoryTestOnLossInOpening.SetValue(valuesForWriting.ValveMandatoryTestOnLossInOpening.Value, valuesForWriting.ValveMandatoryTestOnLossInOpening.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenUnauthorizedBatteryChange.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenTooLongBatteryChange.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.Invalidate(exInvalidate);
            valuesForReading.ValveCannotBeClosedOnSpecialDays.Invalidate(exInvalidate);
            valuesForReading.ValvePINNeededForOpening.Invalidate(exInvalidate);
            valuesForReading.ValveMandatoryTestOnLossInOpening.Invalidate(exInvalidate);
        }

        public override ValveConfigurationPGV Value { get; protected set; }
    }
}