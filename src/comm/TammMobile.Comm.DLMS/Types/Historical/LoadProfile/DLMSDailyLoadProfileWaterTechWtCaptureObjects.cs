using System.Linq;
using TammMobile.Comm.Shared.Historical;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.LoadProfile
{
    public class DLMSDailyLoadProfileWaterTechWtCaptureObjects : DailyLoadProfileCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            UnixSeconds = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(0)).Value + 86400;
            LocalDateTime = UnixSeconds.UnixSecondsToLocalTime();

            RawVB = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(2)).Value;
            VB = RawVB * Scaler;

            RawVE = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(3)).Value;
            VE = RawVE * Scaler;

            return true;
        }
    }
}
