using TammMobile.Contracts.Comm.Layers;
using TammMobile.Contracts.Services;
using System;
namespace TammMobile.Contracts.Devices
{
    public interface IDeviceAdapter : IDisposable
    {
        PROTValues Protocol { get; }
        IDevice Device { get; set; }

        IAMMServiceProxy AMMService { get; }
    }
}
