using System;
using System.Globalization;
using System.Linq;
using TammMobile.Comm.Shared.Historical;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.Events.ItronCorus
{
    public class DLMSItronCorusDailyLoadProfileCaptureObjects : DailyLoadProfileCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            RawVB = Convert.ToDouble(((DlmsDoubleLongUnsigned)RawValues.ElementAt(4)).Value, CultureInfo.InvariantCulture);
            VB = RawVB;

            RawVE = Convert.ToDouble(((DlmsDoubleLongUnsigned)RawValues.ElementAt(5)).Value, CultureInfo.InvariantCulture);
            VE = RawVE;

            return true;
        }
    }
}
