using System;
using System.IO.Ports;

namespace TammMobile.Contracts.Comm.Layers
{
    public interface ILayerSettings
    {
        int ConnectionRetries { get; }
        T ShallowCopy<T>() where T : ILayerSettings;
        int Timeout { get; }
        int? OverallTimeout { get; }
        IPhysicalConnectionSettings PhysicalSettings { get; }
        bool KeepConnectionOpened { get; }
        bool KeepPhysicalLayerOpened { get; }
    }
}
