using SACObjects.Communications.Protocols;
using SACObjects.Communications.Devices;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class DlmsEdmiProtocol : DlmsExtendedProtocol
    {
        public DlmsEdmiProtocol(IBaseDevice device) : base(device) { }

        public override MacAddress GetIdentification()
        {
            return PacketIdentifier.BuildPacketIdentifierFor("EDMIP").GetIdentificationPacket(Datagram);
        }
    }
}
