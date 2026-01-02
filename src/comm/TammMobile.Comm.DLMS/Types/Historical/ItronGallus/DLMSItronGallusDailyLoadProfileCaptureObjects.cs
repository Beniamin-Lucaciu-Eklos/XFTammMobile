using System.Linq;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core;

namespace TammMobile.Comm.Dlms.Types.Historical.ItronGallus
{
    public class DLMSItronGallusDailyLoadProfileCaptureObjects : DailyLoadProfileCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            LocalDateTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues.ElementAt(0)).Value.ToDateTime();

            RawVB = (uint)RawValues.ElementAt(2);
            VB = RawVB * Scaler;

            RawVE = (uint)RawValues.ElementAt(3);
            VE = RawVE * Scaler;

            return true;
        }
    }
}