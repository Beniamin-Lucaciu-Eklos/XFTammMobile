using SACObjects.Communications.Devices;
using System;

namespace SACObjects.Communications.Protocols
{
    public class DlmsHdlcLNDynamicProtocol : DlmsProtocol
    {
        public DlmsHdlcLNDynamicProtocol(IBaseDevice device, byte ClientProfile, UInt16 usLogicalDeviceServer, UInt16 usPhysicalDeviceServer, HDLC_Connector.AddressSize serverAddrSize)
            : base(device, new HDLC_Connector(serverAddrSize), new DlmsLogicalNameReference()) 
        {
            //SERVER_SAP_PHYSICALDEVICE = Convert.ToByte(usPhysicalDeviceServer);
            //SERVER_SAP_LOGICALDEVICE = Convert.ToByte(usLogicalDeviceServer);
            SERVER_SAP_PHYSICALDEVICE = usPhysicalDeviceServer;
            SERVER_SAP_LOGICALDEVICE = usLogicalDeviceServer;
            CLIENT_SAP_PUBLIC_PROFILE = ClientProfile;
        }
    }
}
