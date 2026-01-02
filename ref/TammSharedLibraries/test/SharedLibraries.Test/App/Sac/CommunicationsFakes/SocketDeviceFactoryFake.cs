using SACObjects.Communications.Devices;
using System.Net.Sockets;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class SocketDeviceFactoryFake : ISocketDeviceFactory
{
    public ISocketDevice Create(Socket socket) => new SocketDeviceFake();
}
