using System.Linq;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Shared.Historical.Enrolling;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.DLMS.Types.Historical.Enrolling
{
    public class DLMSWhiteListDevicesCaptureObjec : EnrollingCaptureObject
    {
        protected override bool OnAcquireRawValues()
        {
            var sysTitle = ((DlmsSimple<byte[]>)RawValues.ElementAt(0)).Value;
            PeerLdn = sysTitle.GatewayPeerMacAddressToLdn();

            uint seconds = ((DlmsSimple<uint>)RawValues.ElementAt(4)).Value;
            LastDetectedUnixTime = seconds.UnixSecondsToUtcTime();

            LocalDateTime = LastDetectedUnixTime;

            return true;
        }
    }
}
