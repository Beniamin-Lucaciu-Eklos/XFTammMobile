using System;
using System.Threading;
using System.Threading.Tasks;
using Tsm.Dlms;
using Tsm.Hdlc;
using Tsm.Llc;

namespace TammMobile.Tests.Core.Devices.Dlms
{
    public class DlmsLayerStack : IAsyncDisposable
    {
        public DlmsLayerStack(TimeSpan openTimeout,
                               TimeSpan responseTimeout,
                               TimeSpan closeTimeout,
                               CancellationToken cancellationToken)
        {
            OpenTimeout = openTimeout;
            ResponseTimeout = responseTimeout;
            CloseTimeout = closeTimeout;
            CancellationToken = cancellationToken;
        }

        public HdlcChannel Hdlc { get; set; }

        public LlcChannel Llc { get; set; }

        public DlmsChannel Dlms { get; set; }

        public TimeSpan OpenTimeout { get; }

        public TimeSpan ResponseTimeout { get; }

        public TimeSpan CloseTimeout { get; }

        public CancellationToken CancellationToken { get; }

        public async ValueTask DisposeAsync()
        {
            await Dlms.CloseAsync(CloseTimeout, CancellationToken);
            await Llc.DisposeAsync();
            await Hdlc.CloseAsync(CloseTimeout, CancellationToken);
        }
    }
}
