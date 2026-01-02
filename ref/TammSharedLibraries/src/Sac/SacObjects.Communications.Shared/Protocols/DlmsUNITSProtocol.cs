using SACObjects.Communications.Protocols;
using SACObjects.Communications.Devices;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class DlmsUNITSProtocol : DlmsExtendedProtocol
    {
        public DlmsUNITSProtocol(IBaseDevice device) : base(device) { }
		
		public override MacAddress GetIdentification()
        {
            return PacketIdentifier.BuildPacketIdentifierFor("DLMS").GetIdentificationPacket(Datagram);
        }
    }
}
