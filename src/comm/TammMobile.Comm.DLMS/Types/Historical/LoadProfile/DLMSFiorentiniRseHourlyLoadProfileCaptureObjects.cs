using System.Linq;
using TammMobile.Comm.Shared.Historical.Traces;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.LoadProfile
{
    public class DLMSFiorentiniRseHourlyLoadProfileCaptureObjects : HourlyTraceCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            UnixSeconds = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(0)).Value;
            LocalDateTime = UnixSeconds.UnixSecondsToLocalTime();

            Qbc = ((DlmsLongUnsigned)RawValues.ElementAt(2)).Value;
            Qac = ((DlmsLongUnsigned)RawValues.ElementAt(3)).Value;

            return true;
        }
    }
}