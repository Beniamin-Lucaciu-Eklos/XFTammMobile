using PersistentStore;
using System.Collections.Generic;

namespace SACObjects.Communications.Devices
{
    public interface IBaseDevice
    {
        ConnectionType ConnectionType { get; set; }
        int ErrorCode { get; }
        string LocalAddress { get; }
        string RemoteAddress { get; }

        string sHeaderLog { get; set; }

        void CloseComm();
        void DiscardInBuffer(int Timeout);
        bool HasInitMessage();
        bool Receive(out byte[] data, byte byStartDelimiter, byte byEndDelimiter, int timeout);
        bool Receive(out byte[] data, byte[] byStartDelimiter, byte[] byEndDelimiter, int timeout);
        int Receive(out byte[] data, int timeout);
        int Receive(out byte[] data, int expectedLen, int timeout);
        bool ReceiveMultiplePacketData(out List<byte[]> data, byte byStartDelimiter, byte byEndDelimiter, int Quantity, int timeout);
        bool ReceiveNestedDelimiter(out byte[] data, byte byStartDelimiter, byte byEndDelimiter, int timeout);
        void Send(byte[] data);
    }
}