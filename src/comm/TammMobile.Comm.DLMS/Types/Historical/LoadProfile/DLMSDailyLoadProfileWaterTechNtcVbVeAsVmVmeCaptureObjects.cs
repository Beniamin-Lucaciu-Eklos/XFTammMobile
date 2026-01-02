using System.Linq;
using TammMobile.Comm.Shared.Historical;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.DLMS.Types.Historical.LoadProfile
{
    public class DLMSDailyLoadProfileWaterTechNtcVbVeAsVmVmeCaptureObjects : DailyLoadProfileCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            UnixSeconds = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(0)).Value + 86400;
            LocalDateTime = UnixSeconds.UnixSecondsToLocalTime();

            RawVM = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(2)).Value;
            VM = RawVM * Scaler;

            RawVME = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(3)).Value;
            VME = RawVME * Scaler;

            return true;
        }
    }
}
