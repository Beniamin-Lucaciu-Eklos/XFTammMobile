using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tsm;

namespace TammMobile.Contracts.Comm.Layers
{
    public interface IConnectableLowerLayer<T> : IConnectableLayer<T>, ILowerLayer, IDisposable where T : ILayerSettings
    {
        event EventHandler<ErrorReceivedEventArgs> ErrorReceived;
        bool CtsHolding { get; }
    }

    public interface IConnectableLowerLayer : IConnectableLowerLayer<ILayerSettings>
    {
    }

    public class ErrorReceivedEventArgs : EventArgs
    {
        public Exception Exception { get; protected set; }

        public ErrorReceivedEventArgs(Exception ex)
        {
            Exception = ex;
        }
    }
}
