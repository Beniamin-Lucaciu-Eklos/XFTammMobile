using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFHistoryDayStruct : NBIoTSFHistoryStruct
    {
        #region per l'invio
        public NBIoTSFHistoryDayStruct(NBIoTSFObjId dataID) : base(dataID)
        {
        }

        #endregion

        #region per la ricezione 

        public NBIoTSFHistoryDayStruct(byte[] completePacket) : base(completePacket)
        {
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return records.ExtractAsMeterReading(sr, OutType.Tot_Vb_g);
        }
        
        #endregion

    }
}
