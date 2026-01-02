using PersistentStore;
using SACObjects.Communications.Devices;
using System.Collections.Generic;
using System.Net.Sockets;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class SocketDeviceFake : ISocketDevice
{
    public Socket Sock => null;

    public ConnectionType ConnectionType { get; set; }

    public int ErrorCode => 0;

    public string LocalAddress => null;

    public string RemoteAddress => null;

    public string sHeaderLog { get; set; }

    public void CloseComm()
    {
    }

    public void DiscardInBuffer(int Timeout)
    {
    }

    public bool HasInitMessage() => false;

    public bool Receive(out byte[] data, byte byStartDelimiter, byte byEndDelimiter, int timeout)
    {
        data = null;
        return false;
    }

    public bool Receive(out byte[] data, byte[] byStartDelimiter, byte[] byEndDelimiter, int timeout)
    {
        data = null;
        return false;
    }

    public int Receive(out byte[] data, int timeout)
    {
        data = null;
        return 0;
    }

    public int Receive(out byte[] data, int expectedLen, int timeout)
    {
        data = null;
        return 0;
    }

    public int ReceiveByteArrayDelimiter(out byte[] data, byte[] byteArrStartDelimiter, byte[] byteArrEndDelimiter, int timeout)
    {
        data = null;
        return 0;
    }

    public bool ReceiveMultiplePacketData(out List<byte[]> data, byte byStartDelimiter, byte byEndDelimiter, int Quantity, int timeout)
    {
        data = null;
        return false;
    }

    public bool ReceiveNestedDelimiter(out byte[] data, byte byStartDelimiter, byte byEndDelimiter, int timeout)
    {
        data = null;
        return false;
    }

    public void Send(byte[] data)
    {
    }
}
