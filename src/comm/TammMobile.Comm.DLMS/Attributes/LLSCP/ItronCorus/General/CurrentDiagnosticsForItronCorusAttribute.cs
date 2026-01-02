using System.Collections;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.General
{
    public class CurrentDiagnosticsForItronCorusAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS };

        public CurrentDiagnosticsForItronCorusAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForItronCorusAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(new byte[] { 7, 0, 96, 5, 0, 255 }, 3, 2, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForItronCorusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            BitArray baValue = (BitArray)value;

            var flags = new CurrentDiagnosticsFlags();

            flags.SetFlag(CurrentDiagnosticsValue.GenericFailure, baValue.Get(0));
            flags.SetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError, baValue.Get(1));
            flags.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed, baValue.Get(2));
            flags.SetFlag(CurrentDiagnosticsValue.TamperingDetected, baValue.Get(3));
            flags.SetFlag(CurrentDiagnosticsValue.Mode1, baValue.Get(4));
            flags.SetFlag(CurrentDiagnosticsValue.Mode2, baValue.Get(5));
            flags.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, baValue.Get(8));
            flags.SetFlag(CurrentDiagnosticsValue.MeasureOutOfPhysicalWorkingRange, baValue.Get(10));
            flags.SetFlag(CurrentDiagnosticsValue.SensorBroken, baValue.Get(11));
            flags.SetFlag(CurrentDiagnosticsValue.ExternalMeasureConversionUnitFailure, baValue.Get(13));
            flags.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent, baValue.Get(16));
            flags.SetFlag(CurrentDiagnosticsValue.GasConversionFactorBelowMinimum, baValue.Get(17));
            flags.SetFlag(CurrentDiagnosticsValue.GasFlowRateBelowMinimum, baValue.Get(18));
            flags.SetFlag(CurrentDiagnosticsValue.GasFlowRateAboveMaximum, baValue.Get(19));
            flags.SetFlag(CurrentDiagnosticsValue.GasPressureApplicationLimitAboveMaximum, baValue.Get(20));
            flags.SetFlag(CurrentDiagnosticsValue.GasPressureApplicationLimitBelowMinimum, baValue.Get(21));
            flags.SetFlag(CurrentDiagnosticsValue.GasTemperatureApplicationLimitAboveMaximum, baValue.Get(22));
            flags.SetFlag(CurrentDiagnosticsValue.GasTemperatureApplicationLimitBelowMinimum, baValue.Get(23));
            flags.SetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage, baValue.Get(24));
            flags.SetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, baValue.Get(25));
            flags.SetFlag(CurrentDiagnosticsValue.PowerModemBattery, baValue.Get(26));
            flags.SetFlag(CurrentDiagnosticsValue.MemoryError, baValue.Get(27));
            flags.SetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError, baValue.Get(28));
            flags.SetFlag(CurrentDiagnosticsValue.RemoteCommunicationModuleFailure, baValue.Get(31));
            flags.SetFlag(CurrentDiagnosticsValue.PressureLow, baValue.Get(32));
            flags.SetFlag(CurrentDiagnosticsValue.PressureHigh, baValue.Get(33));
            flags.SetFlag(CurrentDiagnosticsValue.PressureSensor, baValue.Get(34));
            flags.SetFlag(CurrentDiagnosticsValue.TemperatureLow, baValue.Get(35));
            flags.SetFlag(CurrentDiagnosticsValue.TemperatureHigh, baValue.Get(36));
            flags.SetFlag(CurrentDiagnosticsValue.TemperatureSensor, baValue.Get(37));
            flags.SetFlag(CurrentDiagnosticsValue.TamperingDetected, baValue.Get(38));
            flags.SetFlag(CurrentDiagnosticsValue.CRCParam, baValue.Get(39));
            flags.SetFlag(CurrentDiagnosticsValue.CRCIndex, baValue.Get(40));
            flags.SetFlag(CurrentDiagnosticsValue.CRCKernel, baValue.Get(41));
            flags.SetFlag(CurrentDiagnosticsValue.MetrolTask, baValue.Get(42));
            flags.SetFlag(CurrentDiagnosticsValue.EventLogEqualOrMoreThan90Percent, baValue.Get(43));
            flags.SetFlag(CurrentDiagnosticsValue.EventLogComplete, baValue.Get(44));
            flags.SetFlag(CurrentDiagnosticsValue.TimeGreaterThan2h, baValue.Get(45));
            flags.SetFlag(CurrentDiagnosticsValue.LFCoherence, baValue.Get(46));
            flags.SetFlag(CurrentDiagnosticsValue.OnOff1, baValue.Get(47));
            flags.SetFlag(CurrentDiagnosticsValue.OnOff2, baValue.Get(48));
            flags.SetFlag(CurrentDiagnosticsValue.UnconvFlowLow, baValue.Get(49));
            flags.SetFlag(CurrentDiagnosticsValue.UnconvFlowHigh, baValue.Get(50));
            flags.SetFlag(CurrentDiagnosticsValue.ConvFlowLow, baValue.Get(51));
            flags.SetFlag(CurrentDiagnosticsValue.ConvFlowHigh, baValue.Get(52));
            flags.SetFlag(CurrentDiagnosticsValue.CFactorLow, baValue.Get(53));
            flags.SetFlag(CurrentDiagnosticsValue.CFactorHigh, baValue.Get(54));
            flags.SetFlag(CurrentDiagnosticsValue.BatteryLife, baValue.Get(55));
            flags.SetFlag(CurrentDiagnosticsValue.ExternalPower, baValue.Get(56));
            flags.SetFlag(CurrentDiagnosticsValue.ConvConsoHigh, baValue.Get(57));
            flags.SetFlag(CurrentDiagnosticsValue.TemperatureLowWarning, baValue.Get(58));
            flags.SetFlag(CurrentDiagnosticsValue.TemperatureHighWarning, baValue.Get(59));
            flags.SetFlag(CurrentDiagnosticsValue.PressureLowWarning, baValue.Get(60));
            flags.SetFlag(CurrentDiagnosticsValue.PressureHighWarning, baValue.Get(61));
            flags.SetFlag(CurrentDiagnosticsValue.ExternalPower30Min, baValue.Get(62));
            flags.SetFlag(CurrentDiagnosticsValue.Comm, baValue.Get(63));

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
                sbValue.AppendWithSeparator("GenericFailure", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError))
                sbValue.AppendWithSeparator("GenericFailureOrSevereSoftwareError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError))
                sbValue.AppendWithSeparator("MeasurementAlgorithmInError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed))
                sbValue.AppendWithSeparator("ClockSynchronizationFailed", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.TamperingDetected))
                sbValue.AppendWithSeparator("TamperingDetected", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete))
                sbValue.AppendWithSeparator("MetrologicalEventLogComplete", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MeasureOutOfPhysicalWorkingRange))
                sbValue.AppendWithSeparator("MeasureOutOfPhysicalWorkingRange", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent))
                sbValue.AppendWithSeparator("MetrologicalEventLogEqualOrMoreThan90Percent", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.SensorBroken))
                sbValue.AppendWithSeparator("SensorBroken", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.GasFlowRateBelowMinimum))
                sbValue.AppendWithSeparator("GasFlowRateBelowMinimum", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.GasFlowRateAboveMaximum))
                sbValue.AppendWithSeparator("GasFlowRateAboveMaximum", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.GasPressureApplicationLimitBelowMinimum))
                sbValue.AppendWithSeparator("GasPressureApplicationLimitBelowMinimum", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.GasPressureApplicationLimitAboveMaximum))
                sbValue.AppendWithSeparator("GasPressureApplicationLimitAboveMaximum", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.GasTemperatureApplicationLimitBelowMinimum))
                sbValue.AppendWithSeparator("GasTemperatureApplicationLimitBelowMinimum", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.GasTemperatureApplicationLimitAboveMaximum))
                sbValue.AppendWithSeparator("GasTemperatureApplicationLimitAboveMaximum", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage))
                sbValue.AppendWithSeparator("PowerMainPowerOutage", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent))
                sbValue.AppendWithSeparator("BatteryLevelLessThan10Percent", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.MemoryError))
                sbValue.AppendWithSeparator("MemoryError", DLMSDescriptionsHelper.ValuesSeparator);

            if (Value.GetFlag(CurrentDiagnosticsValue.RemoteCommunicationModuleFailure))
                sbValue.AppendWithSeparator("RemoteCommunicationModuleFailure", DLMSDescriptionsHelper.ValuesSeparator);

            return sbValue.ToString();
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}