using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool
{
    public struct PerformOptions
    {
        public HttpClientOptions HttpOptions { get; set; }

        public OnLogMessage LogMessage { get; set; }

        public CancellationToken CancellationToken { get; set; }
    }
}
