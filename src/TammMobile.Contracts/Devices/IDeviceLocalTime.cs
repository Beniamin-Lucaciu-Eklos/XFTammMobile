using System;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public interface IDeviceLocalTime : IDeviceValue<DateTime>
    {
        DateTime ActualValue { get; }
    }
}