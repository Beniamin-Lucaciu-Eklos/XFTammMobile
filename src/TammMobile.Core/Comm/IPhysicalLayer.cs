using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm;
using Tsm.Comm;

namespace TammMobile.Core.Comm
{
    public interface IPhysicalLayer : IAsyncDisposable
    {
        Task ConnectAsync(CancellationToken cancellationToken);

        Task ChangeUARTModeAsync(uint baudRate, byte dataBits, Parity parity, StopBits stopBits, bool isHardFlowControlMode, CancellationToken cancellationToken);

        Task<Result> SendAsync(Tsm.Buffer buf, CancellationToken cancellationToken);

        Task DisconnectAsync(bool forced, CancellationToken cancellationToken);

        ICommDevice CommDevice { get; }

        ILowerLayer LowerLayer { get; }

        PhysicalConnectionSettings Settings { get; }

        bool IsConnected { get; }

        ITrnLogger Logger { get; }

        event EventHandler<DataEventArgs> DataReceived;
    }
}