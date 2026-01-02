using TammMobile.Core.Devices;
using CommResources = TammMobile.Resources.Comm.ResourcesHelper;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Valve
{
    public class IEC21MetersitValveOutputStateAttribute : IEC21TMDeviceField<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_STATE };

        public IEC21MetersitValveOutputStateAttribute(ITMDevice device)
            : base("4", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitValveOutputStateAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            const string OpenedValveValue = "2";
            const string ClosedValveValue = "1";

            string textValue = value[0];

            if ((textValue != OpenedValveValue) && (textValue != ClosedValveValue))
            {
                SetValue(false, new TammCriticalDeviceValueException("Unknown Valve Output State"));
            }
            else
            {
                bool isOpenValve = textValue == OpenedValveValue;
                SetValue(isOpenValve);
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveState.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveState.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return CommResources.GetValveOutputStateDescription(values.ValveState.Value);
        }

        public override bool Value { get; protected set; }
    }
}