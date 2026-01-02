using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class PinForNBIoTUniTSAttribute : PinForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PIN_NBIOT };

        public PinForNBIoTUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 25, 4, 0, 255 }, 45, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PinForNBIoTUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
