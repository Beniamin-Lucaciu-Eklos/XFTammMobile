namespace SACObjects.Communications.Protocols
{
    interface IInitialMessage
    {
        byte[] Datagram { get; }
        void SetTestDatagram(string datagram);
    }
}
