using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class WitReadyDataManager : MeasureStorageDataManager  // Clyde CS
    {
        public enum ReadObject  //  Per ora mi serve solo per il log. vale la pena ???
        {
            Tot_Parziale_GG_A,  // Totalizzatore Parziale gg attuale
            Tot_Parziale_GG_P,  // Totalizzatore Parziale gg precedente
            Tot_Cum,            // double
            Tot_Mese_P,         // Totalizzatore Mese Precedente
            Tot_GG_P,           // Totalizzatore Giorno Precedente
            Vol_GG_P,           // Volume Giorno Precedente
            PORTATA,            // Portata istantanea
            ALTRE_MISURE,       // Altre misure 
            DIAGNOSTICA,        // Diagnostica
        }

        public class WitRedyData
        {
            public byte[] DATA { get; set; }
            public ReadObject ReadObject { get; set; }
        }

        private TimeSpan _ofgc;
        public WitReadyDataManager(TimeSpan OFG)
        {
            BaseTime = new TimeZoneHelper();
            _ofgc = OFG;
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr) => true;

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
        }

        public void ExtractAndProcessData(List<WitRedyData> listWrd, IStrategyResult sr)
        {
            bool isLong;
            foreach (WitRedyData wrd in listWrd)
            {
                switch (wrd.ReadObject)
                {
                    case ReadObject.Tot_Parziale_GG_P:
                        CreateTrace(wrd.DATA, sr);
                        break;
                    case ReadObject.Tot_Cum:
                    case ReadObject.Tot_Mese_P:
                    case ReadObject.Tot_GG_P:
                        isLong = true;
                        ExtractMeasures(wrd.DATA, wrd.ReadObject, isLong, sr);
                        break;
                    case ReadObject.PORTATA:
                    case ReadObject.Vol_GG_P:
                        isLong = false;
                        ExtractMeasures(wrd.DATA, wrd.ReadObject, isLong, sr);
                        break;
                    case ReadObject.DIAGNOSTICA:
                        CheckDiagnosticValue(wrd.DATA, sr);
                        break;
                }
            }
        }

        private void ExtractMeasures(byte[] data, ReadObject readObject, bool isLong, IStrategyResult sr)
        {
            Array.Reverse(data);
            double rd;
            if (isLong)
                rd = BitConverter.ToInt32(data, 0);
            else 
            {
                rd = (readObject == ReadObject.PORTATA) ? ((double)BitConverter.ToInt16(data, 0) / 10)
                    : (int)BitConverter.ToInt16(data, 0);
            }
            MeterReading mr = new MeterReading
            {
                Value = rd,
                Check = ValidityCheck.Ok,
                PhysicalQuantity = GetOutType(readObject, out DateTime mtDate),
                Timestamp = mtDate
            };
            sr.Readings.Add(mr);
            StoreMeasure(mtDate, mr.PhysicalQuantity, mr.Value.Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);
        }

        private void CreateTrace(byte[] buffer, IStrategyResult sr)
        {
            try
            {
                double[] traceValues = GetListValues(buffer);
                if (traceValues.Length == 24)
                {
                    // Il contenuto della trama é relativo al giorno precedente a quando acquisito (dalle 00 alle 23)
                    DateTime UTCofRX = DateTime.Now;
                    DateTime DateOfYesterday = BaseTime.ConvertUTCToRemoteTime(UTCofRX).Date.AddDays(-1);

                    MeterTrace MT = new MeterTrace
                    {
                        ReferenceDate = DateOfYesterday,
                        TraceReadingTime = DateTime.Now,
                        SummerTime = false,
                        Period = (byte)DataHelper.Period.Hour,
                        PhysicalQuantity = OutType.Qm_1h,
                        Check = new ValidityCheck[24],
                        Values = new double[24]
                    };
                    for (int i = 0; i < 24; i++)
                    {
                        MT.Values[i] = traceValues[i];
                        MT.Check[i] = ValidityCheck.Ok;
                        StoreMeasure(DateOfYesterday.AddHours(i), OutType.Qm_1h, traceValues[i], ValidityCheck.Ok, 0, sr.CommunicationStartTime);
                    }
                    sr.Trace.Add(MT);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception parsing push: {ex.Message}", ex);
            }
        }

        private OutType GetOutType(ReadObject readObject, out DateTime dt)
        {
            if (readObject == ReadObject.Tot_Mese_P)
            {
                dt = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1, 0, 0, 0);
                return OutType.Tot_Vm_pf;
            }
            else if (readObject == ReadObject.Tot_Cum)
            {
                dt = DateTime.Now;
                return OutType.Tot_Vm;
            }
            else if (readObject == ReadObject.Tot_GG_P) 
            {
                dt = DateTime.Now.Date.Add(_ofgc);
                return OutType.Tot_Vm_g;
            }
            else
            {
                dt = DateTime.Now;
                return OutType.Qm;
            }
        }

        private double[] GetListValues(byte[] buffer)
        {
            int size = 2;
            List<double> result = new List<double>(size);
            int i = 0;
            var query = from s in buffer
                        let num = i++
                        group s by num / size into g
                        select g.ToArray();
            foreach (byte[] item in query)
            {
                Array.Reverse(item);
                object tmp = (int)BitConverter.ToInt16(item, 0);
                result.Add(Convert.ToDouble(tmp));
            }
            return result.ToArray();

            ////Probabilmente è più performante ma non sono sicuro sull'endianess, andrebbe provato
            //double[] result2 = new double[buffer.Length / 2];
            //for (int n = 0; n < result2.Length; n++)
            //{
            //    result2[n] = buffer[n << 1] + buffer[(n << 1) + 1] * 256;
            //}
            //return result2.ToArray();
        }

        private bool CheckDiagnosticValue(byte[] diag, IStrategyResult sr)
        {
            try
            {
                Array.Reverse(diag);
                UInt16 sWord = BitConverter.ToUInt16(diag, 0);
                List<MeterDiag> mInsDiag = StringBitHelper.BitmappedFlagsToList(sWord, WitRedyMeterDiag);
                sr.DiagnosticInformation.AddRange(mInsDiag);
                LoggerManager.Debug($"ID {sr.IDTLT} - Add Meter Diagnostic Data : {Convert.ToString(sWord, 2).PadLeft(16, '0')}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return true;
        }

        private static readonly MeterDiag?[] WitRedyMeterDiag = new MeterDiag?[]
        {
            MeterDiag.Guasto_alimentazione,                 //0
            MeterDiag.Low_battery,                          //1
            MeterDiag.Tampering,                            //2
            MeterDiag.Perdita_rilevata,                     //3
            MeterDiag.Allarme_generico,                     //4
            MeterDiag.Allarme_Diagnostics,                  //5
            MeterDiag.Disallineamento_clock,                //6
            //null,                                         //7
        };
    }
}