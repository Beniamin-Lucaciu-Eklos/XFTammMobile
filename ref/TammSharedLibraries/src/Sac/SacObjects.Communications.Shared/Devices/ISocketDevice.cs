using System.Net.Sockets;

namespace SACObjects.Communications.Devices
{
    public interface ISocketDevice : IBaseDevice
    {
        Socket Sock { get; }
        int ReceiveByteArrayDelimiter(out byte[] data, byte[] byteArrStartDelimiter, byte[] byteArrEndDelimiter, int timeout);
    }
}