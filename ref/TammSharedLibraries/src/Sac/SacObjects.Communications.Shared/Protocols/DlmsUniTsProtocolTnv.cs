using SACObjects.Communications.Devices;

namespace SACObjects.Communications.Protocols
{
    public class DlmsUniTsProtocolTnv : DlmsExtendedProtocolTnv
    {
        //private readonly PacketIdentifier Identifier;
        public DlmsUniTsProtocolTnv(IBaseDevice device) : base(device) { }
		
		public override SharedDataStore.MacAddress GetIdentification()
        {
            return PacketIdentifier.BuildPacketIdentifierFor("DLMS_TNV").GetIdentificationPacket(Datagram);
        }
    }
}
