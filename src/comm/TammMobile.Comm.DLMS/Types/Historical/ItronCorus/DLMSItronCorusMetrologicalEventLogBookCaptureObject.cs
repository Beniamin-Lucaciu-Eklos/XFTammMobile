using System;
using System.Linq;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Comm.Shared.Events;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.Events.ItronCorus
{
    public class DLMSItronCorusMetrologicalEventLogBookCaptureObject : EventCaptureObject
    {
        protected override bool OnAcquireRawValues()
        {
            DLMSDateTime dtStart = new DLMSDateTime(((DlmsOctetString)RawValues.ElementAt(0)).Value);
            DateTime dateTime = dtStart.Value.ToLocalTime();

            LocalDateTime = dateTime;

            EventCode = ((DlmsUnsigned)RawValues.ElementAt(2)).Value;
            EventCounter = ((DlmsLongUnsigned)RawValues.ElementAt(3)).Value;

            return true;
        }
    }
}