using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols;
using System.Net.Sockets;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class SocketDeviceWrapperFactoryFake : ISocketDeviceWrapperFactory
{
    public ISocketDeviceWrapper Create(Socket socket, BaseProtocol.TraficMeter traficMeter) => new SocketDeviceWrapperFake();
}
