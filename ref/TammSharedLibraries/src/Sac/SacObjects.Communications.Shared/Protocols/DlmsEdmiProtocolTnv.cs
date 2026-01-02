using SACObjects.Communications.Protocols;
using SACObjects.Communications.Devices;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class DlmsEdmiProtocolTnv : DlmsExtendedProtocolTnv
    {
        public DlmsEdmiProtocolTnv(IBaseDevice device) : base(device) { }

        public override MacAddress GetIdentification()
        {
            return PacketIdentifier.BuildPacketIdentifierFor("EDMIP").GetIdentificationPacket(Datagram);
        }
    }
}
