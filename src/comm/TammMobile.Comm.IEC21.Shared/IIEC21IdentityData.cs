using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21
{
    public interface IIEC21IdentityData : IDeviceIdentityData
    {
        IEC21StringAttribute SerialNumber { get; }

        bool IsSerialNumberSupported { get; }
    }
}
