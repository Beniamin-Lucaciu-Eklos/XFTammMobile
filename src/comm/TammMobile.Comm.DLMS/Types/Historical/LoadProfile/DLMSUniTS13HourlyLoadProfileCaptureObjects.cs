using System.Linq;
using TammMobile.Comm.Shared.Historical.Traces;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.LoadProfile
{
    public class DLMSUniTS13HourlyLoadProfileCaptureObjects : HourlyTraceCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            Qbc = ((DlmsLongUnsigned)RawValues.ElementAt(1)).Value;
            Qac = ((DlmsLongUnsigned)RawValues.ElementAt(2)).Value;
            UnixSeconds = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(3)).Value;
            LocalDateTime = UnixSeconds.UnixSecondsToLocalTime();

            return true;
        }
    }
}