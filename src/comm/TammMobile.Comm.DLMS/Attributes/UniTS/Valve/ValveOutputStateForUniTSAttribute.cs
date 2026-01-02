using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using CommResources = TammMobile.Resources.Comm.ResourcesHelper;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Valve
{
    public class ValveOutputStateForUniTSAttribute : DLMSBoolAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_STATE };

        public ValveOutputStateForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 3, 10, 255 }, 70, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveOutputStateForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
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
    }
}