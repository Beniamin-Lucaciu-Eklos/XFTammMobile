using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFHistoryHourStruct : NBIoTSFHistoryStruct
    {
        #region per l'invio
        public NBIoTSFHistoryHourStruct(NBIoTSFObjId dataID) : base(dataID)
        {
        }

        #endregion

        #region per la ricezione 

        public NBIoTSFHistoryHourStruct(byte[] completePacket) : base(completePacket)
        {
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return records.ExtractAsMeterTrace(sr/*, OutType.Qm_1h*/);
        }
        
        #endregion

    }
}
