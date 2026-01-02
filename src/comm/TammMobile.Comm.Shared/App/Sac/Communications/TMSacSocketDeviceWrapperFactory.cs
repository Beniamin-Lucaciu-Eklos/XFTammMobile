using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols;
using System.Net.Sockets;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacSocketDeviceWrapperFactory : ISocketDeviceWrapperFactory
{
    public ISocketDeviceWrapper Create(Socket socket, BaseProtocol.TraficMeter traficMeter) => new TMSacSocketDeviceWrapper();
}
