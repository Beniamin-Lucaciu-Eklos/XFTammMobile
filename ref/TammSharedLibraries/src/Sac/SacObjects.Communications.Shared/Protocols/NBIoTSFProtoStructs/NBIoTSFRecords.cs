using SharedDataStore;
using System;
using System.Linq;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFRecords
    {
        private byte numbOfRecords;
        private NBIoTSFRecord[] records;
        //private delegate bool extractDelegate(StrategyResult sr);

        public NBIoTSFRecords(byte[] completePacket, uint startIndex)
        {
            uint index = startIndex;
            numbOfRecords = completePacket[index++];
            if (numbOfRecords > 0)
            {
                records = new NBIoTSFRecord[numbOfRecords];

                //byte[] tmpRecord;
                for (int i = 0; i < numbOfRecords; i++)
                {
                    //tmpRecord = new byte[NBIoTSFRecord.RecordLen];
                    //Array.Copy(completePacket, index, tmpRecord, 0, tmpRecord.Length);
                    records[i] = new NBIoTSFRecord(completePacket, index);
                    index += NBIoTSFRecord.RecordLen;
                }
            }
        }

        public NBIoTSFRecord[] getRecordsArray()
        {
            return records; //Forse dovrei farne una copia?
        }

        public bool ExtractAsMeterReading(IStrategyResult sr, OutType oType)
        {
            if ((records == null) || (records.Count() == 0))
                return true;

            try
            {
                foreach (NBIoTSFRecord record in records)
                {
                    DataManagers.NBIoTSFDataManager.extractRecordToMeterReading(sr, record, oType);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        int ofg = 6;
        public bool ExtractAsMeterTrace(IStrategyResult sr/*, OutType oType*/)
        {
            if ((records == null) || (records.Count() == 0))
                return true;

            NBIoTSFRecord[] orderedRecords = records.OrderBy(r => r.recordTimeStamp).ToArray();
            MeterTrace[] currTraceCouple = null;
            DateTime ofgTime;
            TimeSpan recordDiffToOFG;
            ValidityCheck check;
            DateTime dataRif;
            int index;

            foreach (NBIoTSFRecord record in orderedRecords)
            {
                ofgTime = record.recordTimeStamp.Date.AddHours(ofg);
                recordDiffToOFG = record.recordTimeStamp >= ofgTime ? record.recordTimeStamp - ofgTime : record.recordTimeStamp - ofgTime.AddDays(-1);

                if ((currTraceCouple == null) ||
                    ((record.recordTimeStamp.Date > currTraceCouple[0].ReferenceDate) && (record.recordTimeStamp > ofgTime)) &&
                    ((int)Math.Floor(recordDiffToOFG.TotalHours) == recordDiffToOFG.TotalHours))
                {
                    //Ho cambiato giorno. Se è la prima trace creo l'array, altrimenti salvo le vecchie traces.
                    if (currTraceCouple == null)
                        currTraceCouple = new MeterTrace[2];
                    else
                        sr.Trace.AddRange(currTraceCouple);

                    //Creo delle nuove meterTraces
                    //dataRif = record.recordTimeStamp.Hour > ofg ? record.recordTimeStamp.Date : record.recordTimeStamp.Date.AddDays(-1);
                    dataRif = record.recordTimeStamp.Date; //Qui ci arrivo solo se il campione ha un timestamp superiore a OFG
                    currTraceCouple[0] = new MeterTrace();
                    currTraceCouple[0].ReferenceDate = dataRif;
                    currTraceCouple[0].TraceReadingTime = DateTime.Now;
                    currTraceCouple[0].SummerTime = currTraceCouple[0].ReferenceDate.IsDaylightSavingTime();// In Cina!!!
                    currTraceCouple[0].Diag = 0; 
                    currTraceCouple[0].Period = 1;
                    currTraceCouple[0].PhysicalQuantity = OutType.Qb_h;
                    currTraceCouple[0].Values = new double[25];
                    currTraceCouple[0].Check = new ValidityCheck[25];


                    currTraceCouple[1] = new MeterTrace();
                    currTraceCouple[1].ReferenceDate = dataRif;
                    currTraceCouple[1].TraceReadingTime = currTraceCouple[0].TraceReadingTime;
                    currTraceCouple[1].SummerTime = currTraceCouple[0].SummerTime;
                    currTraceCouple[1].Diag = 0; 
                    currTraceCouple[1].Period = 1;
                    currTraceCouple[1].PhysicalQuantity = OutType.T_h;
                    currTraceCouple[1].Values = new double[25];
                    currTraceCouple[1].Check = new ValidityCheck[25];
                }

                recordDiffToOFG = record.recordTimeStamp >= ofgTime ? record.recordTimeStamp - ofgTime : record.recordTimeStamp - ofgTime.AddDays(-1);

                if ((int)Math.Floor(recordDiffToOFG.TotalHours) == recordDiffToOFG.TotalHours)
                {
                    index = (int)recordDiffToOFG.TotalHours;
                    check = record.recordValidity;
                    currTraceCouple[0].Values[index] = record.recordValue;
                    currTraceCouple[0].Check[index] = record.recordValidity;

                    currTraceCouple[1].Values[index] = record.celsiusTemp / 10 + 273;
                    currTraceCouple[1].Check[index] = currTraceCouple[0].Check[index];
                }
                else
                {
                    DataManagers.NBIoTSFDataManager.extractRecordToMeterReading(sr, record, OutType.Qb);
                }
            }

            return true;
        }
    }
}