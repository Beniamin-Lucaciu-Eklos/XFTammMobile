namespace SACObjects.Communications.Devices
{
    public interface IByteArrayDevice : IBaseDevice
    {
        byte[] bytesToSend { get; }
        
        byte[] receivedBytes { get; }
        
        byte[] receivedTcpHeader { get; }

        void setReceivedBytes(byte[] received);
    }
}