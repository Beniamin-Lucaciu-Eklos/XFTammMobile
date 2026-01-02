using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Batteries
{
    public class Battery1RemainingUseTimeForItronRF1sVGAttribute : DLMSIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BATTERY_1_PERCENTAGE };

        public Battery1RemainingUseTimeForItronRF1sVGAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public Battery1RemainingUseTimeForItronRF1sVGAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(new byte[] { 0, 0, 96, 6, 6, 255 }, 3, 2, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery1RemainingUseTimeForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            ushort typedValue = (ushort)value;
            SetValue((int)typedValue / 100);
        }
        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.BatteryPerc1.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.BatteryPerc1.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.BatteryPerc1.Value, false);
        }
    }
}