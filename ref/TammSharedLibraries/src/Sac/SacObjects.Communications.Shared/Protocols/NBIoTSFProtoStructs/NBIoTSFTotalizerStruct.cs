using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;
using SACObjects.Communications.DataManagers;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFTotalizerStruct : NBIoTSFStruct
    {
        private NBIoTSFRecord record;
        private DateTime dataTimeForDisplacement;

        #region per l'invio
        public NBIoTSFTotalizerStruct(NBIoTSFObjId dataID) : base(dataID)
        {
        }

        protected override void writeOnStream()
        {
            //structMs.WriteByte(byteValue);
        }

        #endregion

        #region per la ricezione

        public NBIoTSFTotalizerStruct(byte[] completePacket) : base(completePacket)
        {
            dataTimeForDisplacement = DateTime.Now;

            uint index = NBIoTSFGeneralPacket.dataStartIndex;

            record = new NBIoTSFRecord(completePacket, index);
            index += NBIoTSFRecord.RecordLen;
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            try
            {
                NBIoTSFDataManager.extractRecordToMeterReading(sr, record, OutType.Tot_Vb);
                //In realtà questo pacchetto non viene chiesto tanto per il totalizzatore quanto per l'orario.
                //Estraggo l'orario e mi calcolo il displacement.
                //Uso un metodo del datamanager perchè potrei doverlo usare anche altrove.
                //Non aggiorno il displacement. Non sono sicuro che il campione istantaneo sia stato preso poco prima dell'invio del pacchetto
                //NBIoTSFDataManager.updateClockDisplacement(sr, record, dataTimeForDisplacement);
            }
            catch
            {
                return false;
            }
            return true;
        }
        #endregion
    }
}
