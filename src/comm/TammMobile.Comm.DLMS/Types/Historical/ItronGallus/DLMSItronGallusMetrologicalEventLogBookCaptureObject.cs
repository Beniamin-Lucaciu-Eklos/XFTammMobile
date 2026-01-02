using System;
using System.Globalization;
using System.Linq;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Shared.Events;
using TammMobile.Core;

namespace TammMobile.Comm.Dlms.Types.Historical.Events.ItronGallus
{
    public class DLMSItronGallusMetrologicalEventLogbookCaptureObject : EventCaptureObject
    {
        protected override bool OnAcquireRawValues()
        {
            LocalDateTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues.ElementAt(0)).Value.ToDateTime();

            EventCode = Convert.ToInt32(RawValues.ElementAt(1), CultureInfo.InvariantCulture);
            EventCounter = (ushort)RawValues.ElementAt(2);

            return true;
        }
    }
}