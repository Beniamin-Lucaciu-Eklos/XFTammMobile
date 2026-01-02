namespace TammMobile.Core.Devices.Comm;

public interface IDeviceAdapterFactory
{
    IDeviceAdapter Create(ITMDevice device);
}