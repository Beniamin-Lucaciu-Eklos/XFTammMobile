using System.Linq;
using TammMobile.Comm.Shared.Historical;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.Historical.LoadProfile
{
    public class DLMSUniTSVbVeAsVmVmeDailyLoadProfileCaptureObjects : DailyLoadProfileCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            UnixSeconds = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(0)).Value;
            LocalDateTime = UnixSeconds.UnixSecondsToLocalTime();

            RawVM = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(2)).Value;
            VM = RawVM * Scaler;

            RawVME = ((DlmsDoubleLongUnsigned)RawValues.ElementAt(3)).Value;
            VME = RawVME * Scaler;

            return true;
        }
    }
}