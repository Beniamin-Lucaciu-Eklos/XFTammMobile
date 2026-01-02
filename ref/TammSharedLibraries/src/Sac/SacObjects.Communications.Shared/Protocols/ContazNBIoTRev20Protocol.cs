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
    public class ContazNBIoTRev20Protocol : ContazNBIoTRev10Protocol
    {
        public ContazNBIoTRev20Protocol(IBaseDevice device) 
            : base(device)
        {
            connectTypePosition = CTZ_P2_CON_TYPE_POSITION;
            firmwareVersionPosition = CTZ_P2_FW_VERS_POSITION;
            protoVersionPosition = CTZ_P2_PROTO_VERSION_POSITION;
            bootLoaderVersionPosition = CTZ_P2_BOOTLODER_VERSION_POSITION;
            idplrLen = CTZ_P2_IDPLR_LEN;
        }


        #region override dei metodi per costruzione pacchetti 
        public override byte[] buildConnectionParamsPacketPayload(CtzConnectionParameters connParameters)
        {
            byte[] baseBa = base.buildConnectionParamsPacketPayload(connParameters);

            MemoryStream ms = new MemoryStream();
            ms.WriteByte(connParameters.NetMode);
            ms.WriteByte(connParameters.TimeRetry1);
            ms.WriteByte(connParameters.TimeRetry2);
            ms.WriteByte(connParameters.Tries1);
            ms.WriteByte(connParameters.Tries2);

            byte[] tail2 = ms.ToArray();

            byte[] payload = baseBa.Concat(tail2).ToArray();
            return payload;
        }

        #endregion override dei metodi per costruzione pacchetti 
    }
}
