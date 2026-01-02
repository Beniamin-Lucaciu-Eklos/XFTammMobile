using System.Linq;
using TammMobile.Comm.Shared.Events;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.Events
{
    public class DLMSMetrologicalEventLogbookFiorentiniSSMCaptureObject : EventCaptureObject
    {
        protected override bool OnAcquireRawValues()
        {
            UnixSeconds = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(0)).Value;
            LocalDateTime = UnixSeconds.UnixSecondsToLocalTime();

            EventCode = ((DlmsUnsigned)RawValues.ElementAt(1)).Value;
            EventCounter = ((DlmsLongUnsigned)RawValues.ElementAt(2)).Value;

            return true;
        }
    }
}
