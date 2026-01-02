using PersistentStore;
using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Tsm;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class SocketDeviceWrapperFake : ISocketDeviceWrapper
{
    public ConnectionType ConnectionType { get; set; }

    public int ErrorCode => 0;

    public string LocalAddress => null;

    public string RemoteAddress => null;

    public string sHeaderLog { get; set; }

    public ILowerLayer LowerLayer => null;

    public IEnumerable<IProtocolLayer> ProtocolStack => null;

    public event EventHandler<DataEventArgs> DataReceived;

    public void CloseComm()
    {
    }

    public void DiscardInBuffer(int Timeout)
    {
    }

    public ValueTask DisposeAsync()
    {
        return new ValueTask();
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

    public int Send(Tsm.Buffer buf) => 0;

    public void Send(byte[] data)
    {
    }

    public Task<Result> SendAsync(Tsm.Buffer buf, CancellationToken cancellationToken) => Task<Result>.FromResult(Result.BadState);
}
