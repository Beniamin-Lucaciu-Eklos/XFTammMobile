using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFGeneralPacket
    {
        //Carino! I byte di apertura e chiusura sono simmetrici.
        public const byte StartMessage = 0x68;  //0110 1000
        public const byte NaturGasCode = 0x30;
        public const byte EndMessage = 0x16;    //0001 0110
        public const byte MinLen = 0x10;

        public const byte addressLength = 7;
        public const uint dataStartIndex = 14;

        private byte[] addressBa = new byte[addressLength];
        private NBIoTSFStruct dataStruct = null;
        private ushort usStructID = 0;

        public byte errCode = 255;

        public static bool isAnNBIoTSFMessage(byte[] bytes)
        {
            return (bytes != null) && (bytes.Length >= MinLen) && (bytes[0] == StartMessage) && (bytes[1] == NaturGasCode) && (bytes[bytes.Length - 1] == EndMessage);
        }

        private byte[] bytes;
        private NBIoTSFGeneralPacket(byte[] bytes, ushort usStructID, NBIoTSFStruct dataStruct)
        {
            this.bytes = bytes;

            //Copio l'indirizzo da un array di bytes all'altro. Ha senso?
            Array.Copy(bytes, 2, addressBa, 0, addressBa.Length);

            this.usStructID = usStructID;
            this.dataStruct = dataStruct;

            //Attenzione, qui popolo l'errorCode, ma ho visto che in seguito alle modifiche dovute
            //all'introduzione dei molti control codes, non lo uso più.
            if (isAResponseToWrite())
            {
                //Nelle risposte al pacchetto contenente un segmento di firmware non c'è un esito della operazione, 
                //ma solo l'id del pacchetto. Pertanto considero il pacchetto correttamente ricevuto.
                //Probabilmente questa parte dovrà essere rivista quando considererò i diversi controlcode includendo
                //quelli che contengono il tipo di pacchetto ed il risultato della operazione. 
                if (this.usStructID == (ushort)NBIoTSFObjId.FrmwSegmentDwld)
                {
                    errCode = 0;
                }
                else
                {
                    //Nel caso di risposta ad una write 
                    //Se ho un ACK l'error code dovrebbe essere 0
                    //Se ho un NACK l'error code mi dice la ragione del NACK
                    errCode = bytes[dataStartIndex];
                }
            }

            if (isAResponseToRead())
            {
                //Nel caso di risposta ad una read l'error code non è trasportato.
                //Faccio riferimento solo al control code per capire se è un ack o un nack.
                if (isAnAckMessage())
                {
                    errCode = 0;
                }
            }
        }


        public static NBIoTSFGeneralPacket getPacket(byte[] bytes, NBIoTSFStructCreator structCreator)
        {
            if (!isAnNBIoTSFMessage(bytes))
                return null;


            ushort usStructID = (ushort)Abstractions.SharedHelpers.UintHelper.ByteArrToUInt(bytes, 11, 2);
            NBIoTSFStruct dataStruct = structCreator.CreateStruct(bytes);
            if (dataStruct == null)
                return null;

            NBIoTSFGeneralPacket retVal = new NBIoTSFGeneralPacket(bytes, usStructID, dataStruct);
            return retVal;
        }

        public byte[] getBytes()
        {
            return bytes;
        }

        public NBIoTSFObjId structID
        {
            get
            {
                if (dataStruct == null)
                    return NBIoTSFObjId.NullStruct;
                return dataStruct.structID;
            }
        }

        public NBIoTSFControlCode controlCode
        {
            get
            {
                if (!((IEnumerable<byte>)Enum.GetValues(typeof(NBIoTSFControlCode))).Contains(bytes[9]))
                {
                    return NBIoTSFControlCode.Null;
                }
                return (NBIoTSFControlCode)bytes[9];
            }
        }

        public bool isAnAckMessage()
        {
            return NBIotSFObjectInfo.isAnAckMessage(bytes[9]);
        }

        public bool isANackMessage()
        {
            return NBIotSFObjectInfo.isANackMessage(bytes[9]);
        }

        public bool isAResponseToRead()
        {
            return NBIotSFObjectInfo.isAResponseToRead(bytes[9]);
        }

        public bool isAResponseToWrite()
        {
            return NBIotSFObjectInfo.isAResponseToWrite(bytes[9]);
        }

        //Visto che ho esposto il control code questo metodo potrebbe essere inutile.
        //Lo lascio per comodità. 
        public bool isAPush()
        {
            return (NBIoTSFControlCode)bytes[9] == NBIoTSFControlCode.Push;
        }

        public bool ExtractData(IStrategyResult sr)
        {
            return dataStruct.ExtractData(sr);
        }
    }
}
