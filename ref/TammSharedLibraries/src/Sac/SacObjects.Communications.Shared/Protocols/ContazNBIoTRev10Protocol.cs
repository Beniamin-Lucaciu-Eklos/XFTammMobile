using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SACObjects.Communications.Devices;
using System.IO;
using PersistentStore;

namespace SACObjects.Communications.Protocols
{
    public class ContazNBIoTRev10Protocol : ContazNBIoTRev02Protocol
    {
        public ContazNBIoTRev10Protocol(IBaseDevice device) 
            : base(device)
        {
            connectTypePosition = CTZ_P1_CON_TYPE_POSITION;
            firmwareVersionPosition = CTZ_P1_FW_VERS_POSITION;
            protoVersionPosition = CTZ_P1_PROTO_VERSION_POSITION;
            bootLoaderVersionPosition = CTZ_P1_BOOTLODER_VERSION_POSITION;
            idplrLen = CTZ_P1_IDPLR_LEN;
        }
    }
}
