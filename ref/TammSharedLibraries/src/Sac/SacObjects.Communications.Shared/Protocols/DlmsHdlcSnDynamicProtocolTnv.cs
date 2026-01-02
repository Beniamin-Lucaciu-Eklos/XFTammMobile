using SACObjects.Communications.Devices;

namespace SACObjects.Communications.Protocols
{
    public class DlmsHdlcSnDynamicProtocolTnv : DlmsProtocolTnv
    {
        public DlmsHdlcSnDynamicProtocolTnv(IBaseDevice device, byte ClientProfile, ushort usLogicalDeviceServer, ushort usPhysicalDeviceServer, HDLC_Connector.AddressSize serverAddrSize)
            : base(device, new HDLC_Connector(serverAddrSize), new DlmsShortNameReferenceTnv())
        {
            SERVER_SAP_PHYSICALDEVICE = usPhysicalDeviceServer;
            SERVER_SAP_LOGICALDEVICE = usLogicalDeviceServer;
            CLIENT_SAP_PUBLIC_PROFILE = ClientProfile;
        }
    }
}