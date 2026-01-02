using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class CHINTDataManager : MeasureStorageDataManager
    {
        public const double invalidTot = -123456789.0; // Magic bad value

        public TimeSpan mOFG;

        public CHINTDataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
        {
            mOFG = OFG;
            BaseTime = new TimeZoneHelper(OFG, RemoteZone, true);
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            return false;
        }

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            ReadingsAggregation(sr);
        }

        public bool UnpackMeteringEntries(IStrategyResult sr, byte[] ObjectVal, OutType type)
        {
            DateTime dt = DateTimeUnpack(ObjectVal.Take(5).ToArray(), false);
            int rates = ObjectVal[5];
            if (rates >= 0xEE)
                return true;

            // Davide: al momento non supportiamo le fasce. Leggi solo il totale
            rates = 0;

            ObjectVal = ObjectVal.Skip(6).ToArray();

            byte[] invalidData = new byte[] { 0xEE, 0xEE, 0XEE, 0XEE, 0xEE };
            for (int i = 0; i <= rates; i++)
            {
                MeterReading mr = new MeterReading
                {
                    PhysicalQuantity = type,
                    Check = ValidityCheck.Ok,
                    Value = 0.0,
                    TariffId = (byte)i,
                    Timestamp = dt.AddMinutes(1)
                };

                byte[] packed = ObjectVal.Take(5).ToArray();
                ObjectVal = ObjectVal.Skip(5).ToArray();
                if (!packed.SequenceEqual(invalidData))
                {
                    // Il primo valore rappresenta il totale. Il resto le fasce.
                    mr.Value = DoubleUnpack(packed, 1);
                    mr.Value *= 1000;    // kWh to Wh
                }
                else
                {
                    mr.Check = ValidityCheck.Null;
                }
                sr.Readings.Add(mr);
            }
            return true;
        }

        public void ExtractDaily15(DateTime dt, ref double prevTot, bool saveValue, ref byte[] ObjectVal)
        {
            byte[] invalidData = new byte[] { 0xEE, 0xEE, 0XEE, 0XEE };
            while (ObjectVal.Length != 0)
            {
                MeasureDescriptor md = new MeasureDescriptor();
                md.Valore = 0.0;
                md.Grandezza = OutType.EP_15;
                md.Timestamp_R = dt;
                dt = dt.AddMinutes(15);

                byte[] packed = ObjectVal.Take(4).ToArray();
                ObjectVal = ObjectVal.Skip(4).ToArray();
                if (!packed.SequenceEqual(invalidData))
                {
                    double currTot = DoubleUnpack(packed, -1);
                    if (prevTot != invalidTot)
                    {
                        md.Valore = (currTot - prevTot) * 1000; // kWh to Wh
                        md.Check = (md.Valore >= 0.0) ? ValidityCheck.Ok : ValidityCheck.Invalid;
                    }
                    else
                    {
                        md.Check = ValidityCheck.Invalid;
                    }
                    prevTot = currTot;
                }
                else
                {
                    md.Check = ValidityCheck.Null;   // Valore non registrato. E.g. se il meter era spento
                }
                if (saveValue)
                    MeasuresContainer.Add(md);
            }
        }

        public bool EventsUnpack(IStrategyResult sr, ref uint lastEvent, ref byte[] ObjectVal)
        {
            Dictionary<uint, MeterEvent> eDict = new Dictionary<uint, MeterEvent>();
            while (ObjectVal.Length != 0)
            {
                int n = ObjectVal[3] - ObjectVal[2];
                ObjectVal = ObjectVal.Skip(4).ToArray();
                while (n-- > 0 && ObjectVal.Length != 0)    // potrebbe dichiararne di piu' di quanti in realta' ci sono
                {
                    int id = ObjectVal[0];
                    int size = ObjectVal[1];
                    ObjectVal = ObjectVal.Skip(2).ToArray();
                    try
                    {
                        List<MeterEvent> events = new List<MeterEvent>();
                        switch (id)
                        {
                            case 3:     // Parameter Change Records
                                ParamChangeRecord(ObjectVal.Take(size).ToArray(), events);
                                break;
                            case 14:    // Power Fail
                                PowerFailUnpack(ObjectVal.Take(size).ToArray(), events);
                                break;
                            case 13:    // Fault info
                                FaultInfoUnpack(ObjectVal.Take(size).ToArray(), events);
                                break;
                            default:
                                UnmappedEvent(ObjectVal.Take(size).ToArray(), events);
                                break;
                        }
                        foreach (MeterEvent e in events)
                        {
                            if (lastEvent == 0 || e.ProgressivoEvento > lastEvent)
                            {
                                while (eDict.ContainsKey(e.ProgressivoEvento))
                                    e.ProgressivoEvento++;
                                eDict.Add(e.ProgressivoEvento, e);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.GetInstance().Write("ControlService: LogSizeControl -> " + ex.Message + Environment.NewLine + ex.StackTrace, LoggerLevel.Error, LoggerType.TextFile);
                    }

                    ObjectVal = ObjectVal.Skip(size).ToArray();
                }
            }

            if (eDict.Count() > 0)
            {
                lastEvent = eDict.Keys.Max();
                sr.Events.AddRange(eDict.Values);
            }
            return true;
        }

        public double DoubleUnpack(byte[] ar, int startExp)
        {
            double value = 0.0;
            int j = startExp;
            foreach (byte c in ar)
            {
                value += BcdHelper.BCDtoINT((byte)((c >> 4) & 0x0F)) * Math.Pow(10, j--);
                value += BcdHelper.BCDtoINT((byte)(c & 0x0F)) * Math.Pow(10, j--);
            }
            return value;
        }

        public DateTime DateTimeUnpack(byte[] ar, bool hasSeconds)
        {
            int i = 0;
            int sec = (hasSeconds) ? BcdHelper.BCDtoINT(ar[i++]) : 0;
            int min = BcdHelper.BCDtoINT(ar[i++]);
            int hour = BcdHelper.BCDtoINT(ar[i++]);
            int day = BcdHelper.BCDtoINT(ar[i++]);
            int mon = BcdHelper.BCDtoINT((byte)(ar[i++] & 0x0F));
            int year = 2000 + BcdHelper.BCDtoINT(ar[i]);
            return new DateTime(year, mon, day, hour, min, sec);
        }

        // Unmapped event
        private void UnmappedEvent(byte[] ar, List<MeterEvent> events)
        {
            MeterEvent e = new MeterEvent();
            e.DataEvento = DateTimeUnpack(ar, false);
            e.GlobalID = EgId.Unknown;
            e.HexEvento = "0xEE";
            e.InfoAggiuntive1 = StringByteHelper.ByteArrayToString(ar);
            e.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(e.DataEvento);
            e.SourceQueue = (int)LogSource.standard;
            events.Add(e);
        }

        // ERC3
        private void ParamChangeRecord(byte[] ar, List<MeterEvent> events)
        {
            MeterEvent e = new MeterEvent();
            e.DataEvento = DateTimeUnpack(ar, false);
            e.GlobalID = EgId.ModificaParametro;
            e.HexEvento = "0x03";
            e.InfoAggiuntive1 = StringByteHelper.ByteArrayToString(ar);
            e.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(e.DataEvento);
            e.SourceQueue = (int)LogSource.standard;
            events.Add(e);
        }

        // ERC13
        private void FaultInfoUnpack(byte[] ar, List<MeterEvent> events)
        {
            MeterEvent e = new MeterEvent();
            e.DataEvento = DateTimeUnpack(ar, false);
            e.GlobalID = EgId.ErroreGenerico;
            e.HexEvento = "0x0D";
            e.InfoAggiuntive1 = StringByteHelper.ByteArrayToString(ar);
            e.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(e.DataEvento);
            e.SourceQueue = (int)LogSource.standard;
            events.Add(e);
        }

        // ERC14
        private void PowerFailUnpack(byte[] ar, List<MeterEvent> events)
        {
            MeterEvent start = new MeterEvent();
            start.DataEvento = DateTimeUnpack(ar.Take(5).ToArray(), false);
            start.GlobalID = EgId.MancanzaAlimentazioneEsterna;
            start.InizioFine = EventStartEnd.Inizio;
            start.HexEvento = "0x0E";
            start.InfoAggiuntive1 = StringByteHelper.ByteArrayToString(ar);
            start.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(start.DataEvento);

            MeterEvent stop = new MeterEvent();
            stop.DataEvento = DateTimeUnpack(ar.Skip(5).Take(5).ToArray(), false);
            stop.GlobalID = EgId.MancanzaAlimentazioneEsterna;
            stop.InizioFine = EventStartEnd.Fine;
            stop.HexEvento = "0x0E";
            stop.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(start.DataEvento);
            stop.InfoAggiuntive1 = StringByteHelper.ByteArrayToString(ar);

            events.Add(start);
            events.Add(stop);
        }
    }
}
