using System.Net.Sockets;

namespace SACObjects.Communications.Devices
{
    //TODO [SAC_SHARED] to be registered
    public interface ISocketDeviceFactory
    {
        ISocketDevice Create(Socket socket);
    }
}
