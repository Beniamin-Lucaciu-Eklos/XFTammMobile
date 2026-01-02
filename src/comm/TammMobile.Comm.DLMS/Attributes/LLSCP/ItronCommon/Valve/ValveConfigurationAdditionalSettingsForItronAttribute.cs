using System.Collections;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.Valve
{
    public class ValveConfigurationAdditionalSettingsForItronAttribute : DLMSAttribute<BitArray>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON };

        public ValveConfigurationAdditionalSettingsForItronAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 4, 1, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveConfigurationAdditionalSettingsForItronAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsBitString(Value); } }

        protected override void OnAcquireValue(object value)
        {
            SetValue((BitArray)value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            BitArray ba = new BitArray(8);
            ba.Set(0, valuesForWriting.ValveMustBeClosedWhenTamperingEvent.Value);
            ba.Set(1, valuesForWriting.ValveMustBeClosedWhenOverflowEvent.Value);
            ba.Set(2, valuesForWriting.ValveMustBeClosedWhenBackflowEvent.Value);
            ba.Set(3, valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.Value);

            SetValue(ba);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenTamperingEvent.SetValue(Value.Get(0), ValueException);
            valuesForReading.ValveMustBeClosedWhenOverflowEvent.SetValue(Value.Get(1), ValueException);
            valuesForReading.ValveMustBeClosedWhenBackflowEvent.SetValue(Value.Get(2), ValueException);
            valuesForReading.ValveMustBeClosedWhenBatteryLowEvent.SetValue(Value.Get(3), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveMustBeClosedWhenTamperingEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenTamperingEvent.Value, valuesForWriting.ValveMustBeClosedWhenTamperingEvent.ValueException);
            valuesForReading.ValveMustBeClosedWhenOverflowEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenOverflowEvent.Value, valuesForWriting.ValveMustBeClosedWhenOverflowEvent.ValueException);
            valuesForReading.ValveMustBeClosedWhenBackflowEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenBackflowEvent.Value, valuesForWriting.ValveMustBeClosedWhenBackflowEvent.ValueException);
            valuesForReading.ValveMustBeClosedWhenBatteryLowEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.Value, valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenTamperingEvent.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenOverflowEvent.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenBackflowEvent.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenBatteryLowEvent.Invalidate(exInvalidate);
        }

        public override BitArray Value { get; protected set; }
    }
}