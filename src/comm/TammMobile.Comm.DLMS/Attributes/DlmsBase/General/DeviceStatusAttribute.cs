using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class DeviceStatusAttribute : DLMSAttribute<DeviceStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.UNITS_STATUS };

        public DeviceStatusAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            var status = ExtractStatus(value as byte?);

            SetValue(status);
        }

        private DeviceStatus ExtractStatus(byte? content)
        {
            if (content == 0x0)
                return DeviceStatus.Normal;
            else if (content == 0x1)
                return DeviceStatus.Maintenance;
            else if (content == 0x3)
                return DeviceStatus.NotConfigured;
            else
                return DeviceStatus.InError;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Status.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Status.SetValue(Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Status.Invalidate(exInvalidate);
        }

        public override DeviceStatus Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value != DeviceStatus.InError; } }
    }
}
