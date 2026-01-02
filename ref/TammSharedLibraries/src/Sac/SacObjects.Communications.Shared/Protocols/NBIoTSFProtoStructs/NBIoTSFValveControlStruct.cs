using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFValveControlStruct : NBIoTSFSingleByteStruct
    {
        #region per l'invio
        public NBIoTSFValveControlStruct(NBIoTSFObjId dataID) : base(dataID)
        {
        }

        #endregion

        #region per la ricezione
        public NBIoTSFValveControlStruct(byte[] completePacket) : base(completePacket)
        {
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            if (sr.CurrentDeviceConfiguration.ValveStatus == null)
                sr.CurrentDeviceConfiguration.ValveStatus = new ValveStatusGroup();

            //00 valve open; 01 valve closed; 11 abnormal
            if (byteValue == 0)
                sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.CONNECTED;
            else if (byteValue == 1)
                sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.DISCONNECTED;
            else
                throw new Exception("Invalid value for valve status");
            return true;
        }
        #endregion

    }
}
