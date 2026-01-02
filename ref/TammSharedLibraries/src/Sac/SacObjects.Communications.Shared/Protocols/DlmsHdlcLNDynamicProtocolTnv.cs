using SACObjects.Communications.Devices;

namespace SACObjects.Communications.Protocols
{
    public class DlmsHdlcLNDynamicProtocolTnv : DlmsProtocolTnv
    {
        public DlmsHdlcLNDynamicProtocolTnv(IBaseDevice device, byte ClientProfile, ushort usLogicalDeviceServer, ushort usPhysicalDeviceServer, HDLC_Connector.AddressSize serverAddrSize)
            : base(device, new HDLC_Connector(serverAddrSize), new DlmsLogicalNameReferenceTnv()) 
        {
            SERVER_SAP_PHYSICALDEVICE = usPhysicalDeviceServer;
            SERVER_SAP_LOGICALDEVICE = usLogicalDeviceServer;
            CLIENT_SAP_PUBLIC_PROFILE = ClientProfile;
        }
    }
}
