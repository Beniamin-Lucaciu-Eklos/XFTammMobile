using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Batteries
{
    public abstract class Battery0RemainingUseTimeBaseAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.BATTERY_0 };

        public Battery0RemainingUseTimeBaseAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Battery0.SetValue(new BatteryInfo(new EstimatedSeconds(Value)), ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Battery0.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.Battery0.Value, false);
        }
    }
}