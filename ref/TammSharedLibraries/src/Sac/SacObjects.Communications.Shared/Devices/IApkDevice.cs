namespace SACObjects.Communications.Devices
{
    public interface IApkDevice : IBaseDevice
    {
        byte[] ReceivedPacket { get; set; }

        byte[] GetPacketToSend();
    }
}