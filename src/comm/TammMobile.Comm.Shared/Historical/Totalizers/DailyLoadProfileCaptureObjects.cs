using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Shared.Historical
{
    public abstract class DailyLoadProfileCaptureObjects : CaptureObject
    {
        protected DailyLoadProfileCaptureObjects()
        {
            Diagnostics = new CurrentDiagnosticsFlags();
            Statistics = new LoadProfileStatistics();
        }

        public double RawVB { get; protected set; }

        public double VB { get; protected set; }

        public double RawVE { get; protected set; }

        public double VE { get; protected set; }

        public double RawVM { get; protected set; }

        public double VM { get; protected set; }

        public double RawVME { get; protected set; }

        public double VME { get; protected set; }

        public CurrentDiagnosticsFlags Diagnostics { get; protected set; }

        public LoadProfileStatistics Statistics { get; set; }

        public bool IsDaily { get; set; }
    }
}