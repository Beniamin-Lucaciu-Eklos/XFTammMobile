using TammMobile.Comm.IEC21.Attributes.IEC21Base;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Iskra
{
    public class SerialNumberForIskraAttribute : IECSerialNumberAttribute
    {
        public SerialNumberForIskraAttribute(ITMDevice device)
            : base("0.0.0", device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SerialNumberForIskraAttribute), SupportedModelParams);
        }
    }
}
