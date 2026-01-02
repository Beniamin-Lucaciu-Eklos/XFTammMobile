using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols;
using System.Net.Sockets;

namespace SACObjects.Communications.Devices
{
    //TODO [SAC_SHARED] to be registered
    public interface ISocketDeviceWrapperFactory
    {
        ISocketDeviceWrapper Create(Socket socket, BaseProtocol.TraficMeter traficMeter);
    }
}