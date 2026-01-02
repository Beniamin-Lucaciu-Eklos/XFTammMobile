using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Cewe.Firmware
{
    public class IEC21CeweFWMetrologiclaVersion : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_M };

        public IEC21CeweFWMetrologiclaVersion(ITMDevice device)
            : base("10DA00", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweFWMetrologiclaVersion), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.MetrologicalFirmwareVersion.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalFirmwareVersion.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalFirmwareVersion.Invalidate(exInvalidate);
        }
    }
}
