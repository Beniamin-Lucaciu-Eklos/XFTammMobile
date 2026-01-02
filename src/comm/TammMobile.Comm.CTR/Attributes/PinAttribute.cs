using SACObjects.Communications.Protocols;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class PinAttribute : PinBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PIN };

        public PinAttribute(ITMDevice device)
            : base(CtrObj.Pin_DCE1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PinAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> GetValueForWritingPin(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.SimPin;
        }

        protected override IDeviceValue<string> GetValueForReadingPin(IDeviceValues valuesForReading)
        {
            return valuesForReading.SimPin;
        }
    }
}