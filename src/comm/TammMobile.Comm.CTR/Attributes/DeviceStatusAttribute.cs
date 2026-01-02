using SACObjects.Communications.Protocols;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class DeviceStatusAttribute : CtrDeviceField<DeviceStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.UNITS_STATUS };

        public DeviceStatusAttribute(ITMDevice device)
            : base(CtrObj.StatoDispositivo, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var parsedValue = value.CurrentDeviceConfiguration.DeviceStatus;
            var status = ExtractStatus(parsedValue as byte?);

            SetValue(status);
        }

        private DeviceStatus ExtractStatus(byte? content)
        {
            if (content == 0x0)
                return DeviceStatus.NotConfigured;
            else if (content == 0x1)
                return DeviceStatus.Normal;
            else if (content == 0x2)
                return DeviceStatus.Maintenance;
            else
                return DeviceStatus.InError;
        }


        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Status.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Status.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Status.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.Status.ValueToString(false);
            return descriptiveValue;
        }

        public override DeviceStatus Value { get; protected set; }

    }
}