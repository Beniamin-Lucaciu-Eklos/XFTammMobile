using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFRecord
    {
        private uint dataTimeStampSeconds;
        private DateTime dataTimeStamp;
        private double gasConsumption;
        public double recordValue
        {
            get { return gasConsumption; }
        }

        private uint systemStatus;
        private double tempCelsius;
        public double celsiusTemp
        {
            get { return tempCelsius; }
        }

        public static uint RecordLen = 14;
        private byte[] recordBytes;

        public ValidityCheck recordValidity
        {
            get { return NBIoTSFDataManager.getSampleValidity(systemStatus); }
        }

        public DateTime recordTimeStamp
        {
            get { return dataTimeStamp; }
        }

        public NBIoTSFRecord(byte[] bytes)
        {
            //Attenzione!! qui potrei non fare la copia dei bytes che compongono il record.
            //Nelle classi di struttura non faccio la copia dei bytes ma ne uso i valori per popolare la variabili della struct.
            //Potrei fare la stessa cosa anche qui, ma, per adesso, almeno per debug e per poter stampare l'array di bytes mene faccio
            //Una copia. Vedi poi se è il caso di mantenerla o no. 
            recordBytes = new byte[bytes.Length];
            Array.Copy(bytes, recordBytes, bytes.Length);
        }

        public NBIoTSFRecord(byte[] packetBytes, uint offset)
        {
            //Attenzione!! qui potrei non fare la copia dei bytes che compongono il record.
            //Nelle classi di struttura non faccio la copia dei bytes ma ne uso i valori per popolare la variabili della struct.
            //Potrei fare la stessa cosa anche qui, ma, per adesso, almeno per debug e per poter stampare l'array di bytes ne faccio
            //una copia. Vedi poi se è il caso di mantenerla o no. 
            recordBytes = new byte[RecordLen];
            Array.Copy(packetBytes, offset, recordBytes, 0, RecordLen);

            int index = 0;
            dataTimeStampSeconds = BitConverter.ToUInt32(recordBytes, index);
            dataTimeStamp = EpochLibrary.Unix.ToDateTime(dataTimeStampSeconds);
            index += 4;

            gasConsumption = NBIoTSFDataManager.bcdArrayToUintAndSwap(recordBytes, (uint)index, 4) / 10.0;
            index += 4;

            systemStatus = BitConverter.ToUInt32(recordBytes, index);
            index += 4;

            tempCelsius = UintHelper.ByteArrToUInt(recordBytes, (uint)index, 2) / 100.0;
            index += 2;
         }

        //public bool ExtractData(StrategyResult sr)
        //{
        //    //Aggiungo la lettura per il totalizzatore
        //    MeterReading mr = new MeterReading();
        //    mr.PhysicalQuantity = OutType.Tot_Vb;
        //    mr.Value = gasConsumption;
        //    mr.Check = ValidityCheck.Ok;
        //    ValidityCheck check = NBIoTSFDataManager.getSampleValidity(systemStatus);
        //    mr.Check = check;
        //    mr.Timestamp = dataTimeStamp;
        //    sr.Readings.Add(mr);


        //    //Aggiungo la lettura per la temperatura
        //    mr = new MeterReading();
        //    mr.PhysicalQuantity = OutType.T;
        //    mr.Value = tempCelsius + 273;
        //    mr.Check = ValidityCheck.Ok;
        //    mr.Check = check;
        //    mr.Timestamp = dataTimeStamp;
        //    sr.Readings.Add(mr);
        //    return true;
        //}
    }
}
