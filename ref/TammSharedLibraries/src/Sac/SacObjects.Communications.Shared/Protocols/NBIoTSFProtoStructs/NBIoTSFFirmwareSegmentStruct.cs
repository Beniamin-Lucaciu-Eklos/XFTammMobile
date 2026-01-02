using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFFirmwareSegmentStruct : NBIoTSFStruct
    {
        //Il numero di segmento non serve per i pacchetti in uscita ma per i pacchetti in ingresso
        public ushort segmentNumber;
        public byte[] segment;

        #region per l'invio
        public NBIoTSFFirmwareSegmentStruct() : base(NBIoTSFObjId.FrmwSegmentDwld)
        {
        }

        //In realtà il file del firmware non contiene il vero e proprio firmware. Il file è formatoda una sequenza
        //di righe ed ogni riga contiene il payload del pacchetto da inviare al meter. All'inizio della riga c'è
        //il numero d'ordine del segmento e la lunghezza del segmento, pertanto, non è necessario inserirli nel 
        //pacchetto da inviare al meter.
        protected override void writeOnStream()
        {
            //byte[] tmpBytes = BitConverter.GetBytes(segmentNumber);
            //structMs.Write(tmpBytes, 0, tmpBytes.Length);

            //tmpBytes = BitConverter.GetBytes(segmentLengt);
            //structMs.Write(tmpBytes, 0, tmpBytes.Length);

            structMs.Write(segment, 0, segment.Length);
        }

        #endregion

        #region per la ricezione

        public NBIoTSFFirmwareSegmentStruct(byte[] completePacket) : base(completePacket)
        {
            segmentNumber = BitConverter.ToUInt16(completePacket, (int)NBIoTSFGeneralPacket.dataStartIndex);
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
        #endregion

    }
}
