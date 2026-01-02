using System.Linq;
using TammMobile.Comm.Shared.Historical.Traces;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.LoadProfile
{
    public class DLMSMetersitCINBIoTHourlyLoadProfileCaptureObjects : HourlyTraceCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            UnixSeconds = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(0)).Value;
            Qbc = ((DlmsLongUnsigned)RawValues.ElementAt(1)).Value;
            LocalDateTime = UnixSeconds.UnixSecondsToLocalTime();

            return true;
        }
    }
}