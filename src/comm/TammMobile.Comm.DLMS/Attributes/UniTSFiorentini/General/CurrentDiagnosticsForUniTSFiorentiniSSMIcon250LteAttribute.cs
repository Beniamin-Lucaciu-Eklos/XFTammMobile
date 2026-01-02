using System.Text;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.General
{
    public class CurrentDiagnosticsForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_FIORENTINI_SSM_ICON250_LTE };

        public CurrentDiagnosticsForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(new byte[] { 7, 0, 96, 5, 1, 255 }, 3, 2, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            ushort content = (ushort)value;

            SetValue(FiorentiniSSMIcon250LteHelper.ConvertToCurrentDiagnosticsFlags(content));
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

            if (Value.GetFlag(CurrentDiagnosticsValue.UNITSDeviceStatusModified))
                sbValue.AppendWithSeparator("UNITSDeviceStatusModified", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent))
                sbValue.AppendWithSeparator("BatteryLevelLessThan10Percent", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical))
                sbValue.AppendWithSeparator("BatteryLevelCritical", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.TamperingDetected))
                sbValue.AppendWithSeparator("TamperingDetected", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.AirInGasPipe))
                sbValue.AppendWithSeparator("AirInGasPipe", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.ValveErrorClosing))
                sbValue.AppendWithSeparator("ValveErrorClosing", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationOngoing))
                sbValue.AppendWithSeparator("ClockSynchronizationOngoing", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.PressureOutOfRange))
                sbValue.AppendWithSeparator("PressureOutOfRange", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.EarthquakeEvent))
                sbValue.AppendWithSeparator("EarthquakeEvent", DLMSDescriptionsHelper.ValuesSeparator);

            return sbValue.ToString();
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}

