using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsm;

namespace TammMobile.Contracts.Comm.Layers
{
    public interface IConnectableLayer<T> : IDisposable where T : ILayerSettings
    {
        void Connect(T settings, ILowerLayer lowerLayer);
        void Disconnect(T settings);
        bool IsConnected { get; }
    }
}
