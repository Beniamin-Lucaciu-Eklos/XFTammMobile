using System;

namespace TammMobile.Contracts.Devices
{
    public interface IDeviceLocalTime: IDeviceValue<DateTime>
    {
        DateTime ActualValue { get; }
    }
}