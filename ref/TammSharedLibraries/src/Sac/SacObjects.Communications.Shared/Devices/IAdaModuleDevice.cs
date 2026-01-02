namespace SACObjects.Communications.Devices
{
    public interface IAdaModuleDevice
    {
        byte[] createDialMessage(bool chiamataBytel = false);
        void InitializeModem();
        byte[] ReceiveRemotePacket(string remoteIdentifier, int maxNumbOfAttempts = 10, int pollTime = 5000);
        byte xorCalculate(byte[] byteArray);
    }
}