using Tsm;

namespace SACObjects.Communications.Devices
{
    public interface ISocketDeviceWrapper : IBaseDevice, ILowerLayer
    {
        int Send(Tsm.Buffer buf);
    }
}