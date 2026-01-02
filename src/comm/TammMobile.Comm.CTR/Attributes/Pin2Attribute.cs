using SACObjects.Communications.Protocols;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class Pin2Attribute : PinBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PIN_2 };

        public Pin2Attribute(ITMDevice device)
            : base(CtrObj.Pin_DCE2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Pin2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> GetValueForWritingPin(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.SimPin;
        }

        protected override IDeviceValue<string> GetValueForReadingPin(IDeviceValues valuesForReading)
        {
            return valuesForReading.SimPin2;
        }
    }
}
