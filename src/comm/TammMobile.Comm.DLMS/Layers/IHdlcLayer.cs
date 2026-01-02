using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Comm;
using Tsm;
using Tsm.Llc;

namespace TammMobile.Comm.Dlms.Layers
{
    public interface IHDLCLayer : IConnectableLayer<IDLMSIdentityData, HDLCSettings>
    {
        Task ConnectAsync(CancellationToken cancellationToken);

        LlcChannel GetLlcChannel();

        event EventHandler<DataEventArgs> DataReceived;
    }
}