using System.Collections;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.General
{
    public class CurrentDiagnosticsForItronGallusAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS };

        public CurrentDiagnosticsForItronGallusAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForItronGallusAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(new byte[] { 7, 0, 96, 5, 1, 255 }, 3, 2, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            BitArray baValue = (BitArray)value;

            var flags = new CurrentDiagnosticsFlags();

            flags.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed, baValue.Get(0));
            flags.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, baValue.Get(1));
            flags.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent, baValue.Get(2));
            flags.SetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError, baValue.Get(3));
            flags.SetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError, baValue.Get(4));
            flags.SetFlag(CurrentDiagnosticsValue.OverOrReverseFlow, baValue.Get(5));
            flags.SetFlag(CurrentDiagnosticsValue.MemoryError, baValue.Get(6));
            flags.SetFlag(CurrentDiagnosticsValue.CopyOfLeastSignificantBitOfUNITSDeviceStatus, baValue.Get(7));
            flags.SetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, baValue.Get(8));
            flags.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, baValue.Get(9));
            flags.SetFlag(CurrentDiagnosticsValue.TamperingDetected, baValue.Get(10));
            flags.SetFlag(CurrentDiagnosticsValue.DaylightSavingsActive, baValue.Get(11));
            flags.SetFlag(CurrentDiagnosticsValue.ValveError, baValue.Get(12));
            flags.SetFlag(CurrentDiagnosticsValue.Sync, baValue.Get(13));
            flags.SetFlag(CurrentDiagnosticsValue.ValveCloseWithLeak, baValue.Get(14));
            flags.SetFlag(CurrentDiagnosticsValue.Reserved3, baValue.Get(15));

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

            //TMBL !!!!!!!!!!!!!!!!
            if (Value.GetFlag(CurrentDiagnosticsValue.Sync))
                sbValue.AppendWithSeparator("Sync", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.ValveCloseWithLeak))
                sbValue.AppendWithSeparator("ValveCloseWithLeak", DLMSDescriptionsHelper.ValuesSeparator);

            return sbValue.ToString();
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}