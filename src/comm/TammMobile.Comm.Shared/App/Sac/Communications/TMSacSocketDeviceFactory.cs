using SACObjects.Communications.Devices;
using System.Net.Sockets;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacSocketDeviceFactory : ISocketDeviceFactory
{
    public ISocketDevice Create(Socket socket) => new TMSacSocketDevice();
}
