using System;
using System.Globalization;
using System.Text;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Valve
{
    public class ValveClosureCauseForUniTSAttribute : DLMSAttribute<DLMSValveClosureCause>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE };

        public ValveClosureCauseForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 7, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSValveClosureCause();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveClosureCauseForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value.Content = (DLMSValveClosureCauseFlags)Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveClosedDueToCommunicationAbsenceForFewDays.SetValue(Value.ValveClosedDueToCommunicationAbsenceForFewDays, ValueException);
            valuesForReading.ValveClosedDueToFewTamperingAttempts.SetValue(Value.ValveClosedDueToFewTamperingAttempts, ValueException);
            valuesForReading.ValveClosedDueToBatteryLevelBelowDefinedValue.SetValue(Value.ValveClosedDueToBatteryLevelBelowDefinedValue, ValueException);
            valuesForReading.ValveClosedDueToUnauthorizedBatteryChange.SetValue(Value.ValveClosedDueToUnauthorizedBatteryChange, ValueException);
            valuesForReading.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.SetValue(Value.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit, ValueException);
            valuesForReading.ValveClosedDueToMeasuringSystemFault.SetValue(Value.ValveClosedDueToMeasuringSystemFault, ValueException);
            valuesForReading.ValveClosedDueToRemoteOrLocalCommand.SetValue(Value.ValveClosedDueToRemoteOrLocalCommand, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveClosedDueToCommunicationAbsenceForFewDays.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToFewTamperingAttempts.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToBatteryLevelBelowDefinedValue.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToUnauthorizedBatteryChange.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToMeasuringSystemFault.Invalidate(exInvalidate);
            valuesForReading.ValveClosedDueToRemoteOrLocalCommand.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            StringBuilder sbValue = new StringBuilder();

            if (values.ValveClosedDueToCommunicationAbsenceForFewDays.Value)
                sbValue.AppendWithSeparator("ValveClosedDueToCommunicationAbsenceForFewDays", DLMSDescriptionsHelper.ValuesSeparator);
            if (values.ValveClosedDueToCommunicationAbsenceForFewDays.Value)
                sbValue.AppendWithSeparator("ValveClosedDueToCommunicationAbsenceForFewDays", DLMSDescriptionsHelper.ValuesSeparator);
            if (values.ValveClosedDueToFewTamperingAttempts.Value)
                sbValue.AppendWithSeparator("ValveClosedDueToFewTamperingAttempts", DLMSDescriptionsHelper.ValuesSeparator);
            if (values.ValveClosedDueToBatteryLevelBelowDefinedValue.Value)
                sbValue.AppendWithSeparator("ValveClosedDueToBatteryLevelBelowDefinedValue", DLMSDescriptionsHelper.ValuesSeparator);
            if (values.ValveClosedDueToUnauthorizedBatteryChange.Value)
                sbValue.AppendWithSeparator("ValveClosedDueToUnauthorizedBatteryChange", DLMSDescriptionsHelper.ValuesSeparator);
            if (values.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Value)
                sbValue.AppendWithSeparator("ValveClosedDueToBatteryChangeTimeExceededMaximumLimit", DLMSDescriptionsHelper.ValuesSeparator);
            if (values.ValveClosedDueToMeasuringSystemFault.Value)
                sbValue.AppendWithSeparator("ValveClosedDueToMeasuringSystemFault", DLMSDescriptionsHelper.ValuesSeparator);
            if (values.ValveClosedDueToRemoteOrLocalCommand.Value)
                sbValue.AppendWithSeparator("ValveClosedDueToRemoteOrLocalCommand", DLMSDescriptionsHelper.ValuesSeparator);

            return sbValue.ToString();
        }

        public override DLMSValveClosureCause Value { get; protected set; }
    }
}