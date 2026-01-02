using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using CommResources = TammMobile.Resources.Comm.ResourcesHelper;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Valve
{
    public class ValveControlStateForUniTSAttribute : DLMSAttribute<ValveControlStateValue>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_CONTROL_STATE };

        public ValveControlStateForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 3, 10, 255 }, 70, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveControlStateForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte stateValve = (byte)value;

            SetValue((ValveControlStateValue)stateValve);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveControlState.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveControlState.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return CommResources.GetLocalizedDBDescription(values.ValveControlState.Value);
        }

        public override ValveControlStateValue Value { get; protected set; }
    }
}