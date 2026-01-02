using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Shared.Historical.Traces
{
    public abstract class HourlyTraceCaptureObjects : CaptureObject
    {
        protected HourlyTraceCaptureObjects()
        {
            Diagnostics = new CurrentDiagnosticsFlags();
        }

        public CurrentDiagnosticsFlags Diagnostics { get; protected set; }

        public uint Qbc { get; protected set; }

        public uint Qac { get; protected set; }
    }
}