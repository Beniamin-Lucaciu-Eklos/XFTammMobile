using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.Abstractions
{
    public interface IDeviceRawInfo : ITrnDto
    {
        string DeviceSerialNumber { get; set; }

        string RemoteReadingId { get; set; }
    }
}
