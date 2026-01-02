using System.Linq;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Shared.Historical.Enrolling;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.DLMS.Types.Historical.Enrolling
{
    public class DLMSBlackListDevicesCaptureObjec : EnrollingCaptureObject
    {
        protected override bool OnAcquireRawValues()
        {
            uint seconds = ((DlmsSimple<uint>)RawValues.ElementAt(0)).Value;
            FirstDetectedUnixTime = seconds.UnixSecondsToUtcTime();

            var sysTitle = ((DlmsSimple<byte[]>)RawValues.ElementAt(1)).Value;
            PeerLdn = sysTitle.GatewayPeerMacAddressToLdn();

            LocalDateTime = FirstDetectedUnixTime;

            return true;
        }
    }
}
