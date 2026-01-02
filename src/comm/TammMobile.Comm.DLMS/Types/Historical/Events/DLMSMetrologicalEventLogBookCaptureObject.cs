using System.Linq;
using TammMobile.Comm.Shared.Events;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.Events
{
    public class DLMSMetrologicalEventLogbookCaptureObject : EventCaptureObject
    {
        protected override bool OnAcquireRawValues()
        {
            UnixSeconds = ((DlmsSimple<uint>)RawValues.ElementAt(0)).Value;
            LocalDateTime = UnixSeconds.UnixSecondsToLocalTime();

            EventCode = ((DlmsSimple<byte>)RawValues.ElementAt(1)).Value;
            EventCounter = ((DlmsSimple<ushort>)RawValues.ElementAt(2)).Value;

            return true;
        }
    }
}