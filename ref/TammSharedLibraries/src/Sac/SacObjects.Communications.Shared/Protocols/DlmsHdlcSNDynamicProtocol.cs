using PersistentStore;
using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SACObjects.Communications.Protocols
{
    public class DlmsHdlcSNDynamicProtocol : DlmsProtocol
    {
        public DlmsHdlcSNDynamicProtocol(IBaseDevice device, byte ClientProfile, UInt16 usLogicalDeviceServer, UInt16 usPhysicalDeviceServer, HDLC_Connector.AddressSize serverAddrSize)
            : base(device, new HDLC_Connector(serverAddrSize), new DlmsShortNameReference())
        {
            //SERVER_SAP_PHYSICALDEVICE = Convert.ToByte(usPhysicalDeviceServer);
            //SERVER_SAP_LOGICALDEVICE = Convert.ToByte(usLogicalDeviceServer);
            SERVER_SAP_PHYSICALDEVICE = usPhysicalDeviceServer;
            SERVER_SAP_LOGICALDEVICE = usLogicalDeviceServer;
            CLIENT_SAP_PUBLIC_PROFILE = ClientProfile;
        }
    }
}