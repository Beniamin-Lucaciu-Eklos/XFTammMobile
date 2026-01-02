using System.Linq;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Shared.Historical;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.LoadProfile
{
    public class DLMSFiorentiniSsmIcon250LteDailyLoadProfileCaptureObjects : DailyLoadProfileCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            UnixSeconds = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(0)).Value;
            LocalDateTime = UnixSeconds.UnixSecondsToLocalTime();

            RawVB = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(1)).Value;
            VB = RawVB * Scaler;

            RawVE = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(2)).Value;
            VE = RawVE * Scaler;

            Diagnostics = FiorentiniSSMIcon250LteHelper.ConvertToCurrentDiagnosticsFlags(((DlmsLongUnsigned)RawValues.ElementAt(3)).Value);

            Statistics = FiorentiniSSMIcon250LteHelper.GetDailyStatisticsForSSMIcon250Lte((DlmsStruct)RawValues.ElementAt(4));

            return true;
        }
    }
}
