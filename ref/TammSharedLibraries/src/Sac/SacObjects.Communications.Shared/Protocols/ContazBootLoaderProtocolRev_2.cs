using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Protocols
{
    public class ContazBootLoaderProtocolRev_2 : ContazBootLoaderProtocolRev_0_1
    {
        public override byte[] buildFirmwareUpgradeEndPacketPayload(byte[] checkSum)
        {
            ushort len = 0;
            if (checkSum != null)
                len = (ushort)checkSum.Length;

            byte[] retVal = BitConverter.GetBytes(len);

            if (checkSum != null)
                retVal = retVal.Concat(checkSum).ToArray();            
            
            return retVal;
        }
    }
}
