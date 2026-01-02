using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class CurrentDiagnosticsForUniTSAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS };

        public CurrentDiagnosticsForUniTSAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForUniTSAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(new byte[] { 7, 0, 96, 5, 1, 255 }, 3, 2, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            ushort content = (ushort)value;

            Value = new CurrentDiagnosticsFlags();

            Value.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed, (content & (1 << 0)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, (content & (1 << 1)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent, (content & (1 << 2)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError, (content & (1 << 3)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError, (content & (1 << 4)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.OverOrReverseFlow, (content & (1 << 5)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.MemoryError, (content & (1 << 6)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.CopyOfLeastSignificantBitOfUNITSDeviceStatus, (content & (1 << 7)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, (content & (1 << 8)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, (content & (1 << 9)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.TamperingDetected, (content & (1 << 10)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.DaylightSavingsActive, (content & (1 << 11)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.ValveError, (content & (1 << 12)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.Sync, (content & (1 << 13)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.ValveCloseWithLeak, (content & (1 << 14)) != 0);
            Value.SetFlag(CurrentDiagnosticsValue.Reserved3, (content & (1 << 15)) != 0);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentDiagnostics.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            StringBuilder sbValue = new StringBuilder();

            if (Value.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed))
                sbValue.AppendWithSeparator("ClockSynchronizationFailed", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete))
                sbValue.AppendWithSeparator("MetrologicalEventLogComplete", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent))
                sbValue.AppendWithSeparator("MetrologicalEventLogEqualOrMoreThan90Percent", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError))
                sbValue.AppendWithSeparator("MeasurementAlgorithmInError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError))
                sbValue.AppendWithSeparator("GenericFailureOrSevereSoftwareError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.OverOrReverseFlow))
                sbValue.AppendWithSeparator("OverOrReverseFlow", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MemoryError))
                sbValue.AppendWithSeparator("MemoryError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent))
                sbValue.AppendWithSeparator("BatteryLevelLessThan10Percent", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical))
                sbValue.AppendWithSeparator("BatteryLevelCritical", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.TamperingDetected))
                sbValue.AppendWithSeparator("TamperingDetected", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.ValveError))
                sbValue.AppendWithSeparator("ValveError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.Sync))
                sbValue.AppendWithSeparator("Sync", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.ValveCloseWithLeak))
                sbValue.AppendWithSeparator("ValveCloseWithLeak", DLMSDescriptionsHelper.ValuesSeparator);

            return sbValue.ToString();
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}