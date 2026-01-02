namespace SACObjects.Communications.Devices
{
    public interface IFileDevice : IBaseDevice
    {
        bool Receive(out byte[] data, byte[] PossibleSeparators, int unused);
    }
}