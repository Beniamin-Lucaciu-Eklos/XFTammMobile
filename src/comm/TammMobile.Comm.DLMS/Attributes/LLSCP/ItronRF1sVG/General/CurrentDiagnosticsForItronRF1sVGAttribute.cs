using System.Collections;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.General
{
    public class CurrentDiagnosticsForItronRF1sVGAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS };

        public CurrentDiagnosticsForItronRF1sVGAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForItronRF1sVGAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(new byte[] { 7, 0, 96, 5, 1, 255 }, 3, 2, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            BitArray baValue = (BitArray)value;

            var flags = new CurrentDiagnosticsFlags();

            flags.SetFlag(CurrentDiagnosticsValue.GenericFailure, baValue.Get(0));
            flags.SetFlag(CurrentDiagnosticsValue.ConversionError, baValue.Get(1));
            flags.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed, baValue.Get(2));
            flags.SetFlag(CurrentDiagnosticsValue.TamperingDetected, baValue.Get(3));
            flags.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, baValue.Get(8));
            flags.SetFlag(CurrentDiagnosticsValue.MeasureOutOfPhysicalWorkingRange, baValue.Get(10));
            flags.SetFlag(CurrentDiagnosticsValue.TamperBatteryCover, baValue.Get(12));
            flags.SetFlag(CurrentDiagnosticsValue.ExternalMeasureConversionUnitFailure, baValue.Get(13));
            flags.SetFlag(CurrentDiagnosticsValue.TamperMagnet, baValue.Get(14));
            flags.SetFlag(CurrentDiagnosticsValue.TamperMetrological, baValue.Get(15));

            SetValue(flags);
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

            if (Value.GetFlag(CurrentDiagnosticsValue.GenericFailure))
                sbValue.AppendWithSeparator("GenericSevereCondition", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.ConversionError))
                sbValue.AppendWithSeparator("VolumeConversionAlgorithmFailure", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed))
                sbValue.AppendWithSeparator("ClockSynchronizationFailed", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.TamperingDetected))
                sbValue.AppendWithSeparator("FraudCondition", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete))
                sbValue.AppendWithSeparator("MetrologicalEventRegisterComplete", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MeasureOutOfPhysicalWorkingRange))
                sbValue.AppendWithSeparator("MeasureOutOfPhysicalWorkingRange", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.TamperBatteryCover))
                sbValue.AppendWithSeparator("TamperBatteryCover", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.ExternalMeasureConversionUnitFailure))
                sbValue.AppendWithSeparator("ExternalMeasureConversionUnitFailure", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.TamperMagnet))
                sbValue.AppendWithSeparator("TamperMagnet", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.TamperMetrological))
                sbValue.AppendWithSeparator("TamperMetrological", DLMSDescriptionsHelper.ValuesSeparator);

            return sbValue.ToString();
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}