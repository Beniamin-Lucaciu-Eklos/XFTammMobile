using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketERegisterAndElectosonicDataManager : MeasureStorageDataManager
    {
        private readonly Costruttore CostName;

        public PacketERegisterAndElectosonicDataManager(string Idtlt, Costruttore Cost, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(OFG, Zona, DSTenabled)
        {
            // 2 days of incomplete traces could be removed (if most recents only have 1 value)
            //TTL increment to 3 days
            DataStore = new DataRetention(Idtlt, 3, BaseTime, BuildDataTraces, 2, SacApplication.Current.GetDataStore(), OutType.Tot_Vm_h);  // Clyde
            ExtendOutTypes = true;
            CostName = Cost;
        }

        /// <summary>
        /// Extract V1 and V2 data of Conthidra meters
        /// </summary>
        /// <param name="dataPack"></param>
        /// <param name="sr"></param>
        /// <returns> True if everything goes well and false if there are errors </returns>

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            PushMessage pushMessage = (PushMessage)dataPack;
            DateTime dtPush = pushMessage.UtcTimestamp;
            PacketStream myStream = new PacketStream(pushMessage.Payload);

            try
            {
                TraceType tType = CheckType(pushMessage.Info169.ConfWord);
                if (tType == TraceType.Mixed)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - Mixed Frame extraction not implemented yet.");
                    return true;
                }
                if (tType == TraceType.Info)
                {
                    return ExtractMeterInfo(myStream, dtPush, sr);
                }

                var (Timestamp, Totalizer, kFactor) = ExtractCommonData(myStream, dtPush, tType, sr);

                bool extract = tType switch
                {
                    TraceType.Morning or TraceType.Afternoon =>
                        ExtractReadings(myStream, Timestamp, tType, kFactor, sr),
                    TraceType.Weekly =>
                        ExtractWeeklyReadings(myStream, Timestamp, Totalizer, kFactor, sr),
                    TraceType.Event =>
                        true,
                    _ => LogUnknownPayload(sr.IDTLT)
                };

                //AdjustOutTypes1();
                //ReadingsAggregation(sr);
                //ReadingsCleanUp(sr.IDTLT);
                DstShift();
                return extract;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception: {ex.Message}", ex);
                return false;
            }
        }

        private bool LogUnknownPayload(string idtlt)
        {
            LoggerManager.Error($"ID {idtlt} - Unknown Payload type");
            return false;
        }

        private (DateTime Timestamp, double Totalizer, double kFactor) ExtractCommonData(PacketStream myStream, DateTime dtPush, TraceType tType, IStrategyResult sr)
        {
            (DateTime Timestamp, double Totalizer, double kFactor) Result;
            Result.Timestamp = EpochLibrary.ZigBee.ToDateTime(myStream.ReadUInt32());
            sr.MeterInfo.ClockDisplacement = (Result.Timestamp - dtPush).TotalSeconds;

            // Diagnostica
            sr.DiagnosticInformation.AddRange(GetDiagnostics(myStream.ReadUInt16(), sr.IDTLT));

            // Kfactor
            Result.kFactor = MeterKFactor[myStream.ReadByte()];

            // Totalizzatore alle 00:00 del misuratore (che ricordo non segue il DST) espresso in ora remota, l'eventuae correzione verrà fatta a fine raccolta
            DateTime RemoteMidnight = Result.Timestamp.Date;
            Result.Totalizer = myStream.ReadUInt32() * Result.kFactor / 1000.0;
            //sr.Readings.Add(CreateMeterReading(Result.Timestamp.Date, Result.Totalizer, OutType.Tot_Vm));
            StoreMeasure(RemoteMidnight, OutType.Tot_Vm, Result.Totalizer, ValidityCheck.Ok, sr.CommunicationStartTime);

            return Result;
        }

        private bool ExtractReadings(PacketStream myStream, DateTime Timestamp, TraceType tType, double kFactor, IStrategyResult sr)
        {
            try
            {
                //Il meter usa un time: 'secs from 1/1/2000, device time'
                //È senza DST, mi preoccuperò in seguito di eventualmente Shiftare gli orari

                DateTime baseDateTime = Timestamp.Date.AddDays(-1).AddHours(tType == TraceType.Morning ? 11 : 23);

                double volBaseDT = myStream.ReadUInt32() * kFactor;
                //sr.Readings.Add(CreateMeterReading(baseDateTime, volBaseDT, OutType.Tot_Vm_h));
                //DataStore.Insert(DataHelper.CreateMeasureDescriptor(BaseTime.ConvertUTCToRemoteTime(baseDateTime), OutType.Tot_Vm_h, volBaseDT / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime));
                StoreMeasure(baseDateTime, OutType.Tot_Vm_h, volBaseDT / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);

                // Estrazione Consumi e trasformazione in Totalizzatori
                for (int i = 1; i < 12; i++)
                {
                    baseDateTime -= TimeSpan.FromHours(1);
                    volBaseDT -= myStream.ReadUInt16() * kFactor;
                    //DataStore.Insert(DataHelper.CreateMeasureDescriptor(BaseTime.ConvertUTCToRemoteTime(baseDateTime.AddHours(-i)), OutType.Tot_Vm_h, volBaseDT / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime));
                    StoreMeasure(baseDateTime, OutType.Tot_Vm_h, volBaseDT / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                }
                //DataManagerTracesBuilder.BuildDataTraces(DataStore, BaseTime.OFG, sr, IsTotalizerTraceModuleActive, true);
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Extract Daily Readings error: {ex.Message}");
                return false;
            }
            return true;
        }

        private bool ExtractWeeklyReadings(PacketStream myStream, DateTime Timestamp, double Totalizer, double kFactor, IStrategyResult sr)
        {
            try
            {
                DateTime GiornalieriPrecedenti = Timestamp.Date - TimeSpan.FromDays(1);
                List<byte[]> DeltaG = ListHelper.SplitArray(myStream.ReadAllRemainingBytes(), 3).ToList();
                double TotM = Totalizer * 1000; //Con questo artificio mantengo maggiore precisione nel double finale
                for (int i = 0; i < 6; i++)
                {
                    TotM -= (DeltaG[i][2] << 16 | DeltaG[i][1] << 8 | DeltaG[i][0]) * kFactor;
                    //sr.Readings.Add(CreateMeterReading(baseDateTime.AddDays(-i), Totalizer, OutType.Tot_Vm_h));
                    StoreMeasure(GiornalieriPrecedenti.AddDays(-i), OutType.Tot_Vm_g, TotM / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                }
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Extract Weekly readings error: {ex.Message}");
                return false;
            }
        }

        //Mixed: contains last six hourly readings, last 5 weekly readings, alarms and battery voltage
        //private bool ExtractMixedData(PacketStream myStream, DateTime UtcTimestamp, StrategyResult sr)
        //{
        //    try
        //    {
        //        DateTime Ora = DateTime.Now;
        //        // Diagnostica
        //        sr.DiagnosticInformation.AddRange(GetDiagnostics(myStream.ReadUInt16(), sr.IDTLT));

        //        // Battery Charge  In attesa da istruzione per la conversione in giorni in mvolt
        //        double bat = myStream.ReadUInt16();
        //        //sr.MeterInfo.BatteryDataLogger = bat;
        //        LoggerManager.Debug($"ID {sr.IDTLT} - Meter Battery Charge: {bat} mV");

        //        // RSSI
        //        sr.MeterInfo.RadioSignal1 = (sbyte)myStream.ReadByte();

        //        DateTime dtTimestamp = EpochLibrary.Unix.ToDateTime(myStream.ReadUInt32());
        //        sr.MeterInfo.ClockDisplacement = (dtTimestamp - UtcTimestamp).TotalSeconds;

        //        (double CurrentVol, double reverseFlow) result = ExtractVolume(myStream);

        //        // Kfactor
        //        double kFactor = MeterKFactor[myStream.ReadByte()];

        //        // Tot Istantaneo
        //        sr.Readings.Add(CreateMeterReading(dtTimestamp, result.CurrentVol * kFactor, OutType.Tot_Vm));

        //        // Tot di backflow
        //        sr.Readings.Add(CreateMeterReading(dtTimestamp, result.reverseFlow * kFactor, OutType.Tot_Vmr));

        //        // Estrazione Consumi e trasformazione in Totalizzatori
        //        double baseVolume = result.CurrentVol;
        //        DateTime BaseDateTime = new DateTime(dtTimestamp.Year, dtTimestamp.Month, dtTimestamp.Day, dtTimestamp.Hour, 0, 0, 0);

        //        for (int i = 0; i < 6; i++)
        //        {
        //            result.CurrentVol -= myStream.ReadInt16() * kFactor;
        //            DataStore.Insert(DataHelper.CreateMeasureDescriptor(BaseTime.ConvertUTCToRemoteTime(BaseDateTime.AddHours(-i)), OutType.Tot_Vm_h, result.CurrentVol / 1000.0, ValidityCheck.Ok, Ora, 0));
        //        }

        //        for (int i = 0; i < 5; i++)
        //        {
        //            baseVolume -= myStream.ReadUInt32() * kFactor;
        //            sr.Readings.Add(CreateMeterReading(BaseDateTime.AddDays(-i * 7), baseVolume, OutType.Tot_Vm_h));
        //        }

        //        List<MeterTrace> Completed = DataStore.BuildTrace(OutType.Tot_Vm_h, false);

        //        //Cerco se esiste un totalizzatore che posso considerare giornaliero
        //        FindDaylyTotalizer(sr, Completed);

        //        sr.Trace.AddRange(Completed);

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Warn($"Id {sr.IDTLT} - Extract Weekly readings error: {ex.Message}");
        //        return false;
        //    }
        //}

        //private (double currentVol, double reverseFlow) ExtractVolume(PacketStream myStream)
        //{
        //    return (myStream.ReadUInt32(), myStream.ReadUInt32());
        //}

        private static bool ExtractMeterInfo(PacketStream myStream, DateTime dtPush, IStrategyResult sr)
        {
            try
            {
                DateTime UtcTimestamp = EpochLibrary.ZigBee.ToDateTime(myStream.ReadUInt32());
                sr.MeterInfo.ClockDisplacement = (UtcTimestamp - dtPush).TotalSeconds;

                // Serial Numebr
                LoggerManager.Debug($"ID {sr.IDTLT} - Meter Serial Number: {myStream.ReadBytes(20)}");

                // FW Version
                string VF = GetVF(myStream.ReadBytes(2), myStream.ReadBytes(2));
                sr.MeterInfo.VF = VF;
                LoggerManager.Debug($"ID {sr.IDTLT} - Meter Firmware Version: {VF}");

                // Battery Charge  In attesa da istruzione per la conversione in giorni
                double bat = myStream.ReadByte(); //sr MeterInfo BatteryDataLogger

                LoggerManager.Debug($"ID {sr.IDTLT} - Meter Battery Charge: {bat}");

                // Pod 
                LoggerManager.Debug($"ID {sr.IDTLT} - Meter POD: {myStream.ReadBytes(20)}");
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Extract Meter info error: {ex.Message}");
                return false;
            }
            return true;
        }

        private static string GetVF(byte[] FV, byte[] HV)
        {
            // HV=0000 FV=02010304  -> 0.0/2.1.3.4        
            string Hardware = string.Join(".", HV.Select(b => b.ToString()));
            string Firmware = string.Join(".", FV.Select(b => b.ToString()));
            return $"{Hardware}/{Firmware}";
        }

        private List<MeterDiag> GetDiagnostics(UInt16 diag, String srIDTLT)
        {
            List<MeterDiag> mInsDiag = new List<MeterDiag>();
            try
            {
                UInt16 sWord = Convert.ToUInt16(diag);
                if (MeterDiagMapping.TryGetValue(CostName, out MeterDiag?[] meterDiags))
                {
                    mInsDiag = StringBitHelper.BitmappedFlagsToList(sWord, meterDiags);
                }
                else
                {
                    LoggerManager.Error($"ID {srIDTLT} - Unknow Manufacturer Name.");
                }

                LoggerManager.Debug($"ID {srIDTLT} - Add Meter Diagnostic Data of storage: {diag} : {Convert.ToString(sWord, 2).PadLeft(16, '0')}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {srIDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return mInsDiag;
        }

        // Dictionary che mappa i Costruttori alle rispettive diagnostiche
        private static readonly Dictionary<Costruttore, MeterDiag?[]> MeterDiagMapping = new Dictionary<Costruttore, MeterDiag?[]>
        {
            [Costruttore.CONTHIDRA_EREGISTER_OTAA_LORA] = new MeterDiag?[]
            {
                MeterDiag.Frode_Meccanica,
                MeterDiag.Frode_Magnetica,
                MeterDiag.Perdita_rilevata,
                MeterDiag.Portata_contatore_fuori_limite,
                MeterDiag.Flusso_inverso,
                MeterDiag.No_Consumption,
                MeterDiag.Reverse_Installation,
                MeterDiag.Temperatura_fuori_range,
                null,
                null,
                MeterDiag.Low_battery,
                MeterDiag.Livello_batteria_Critico,
                MeterDiag.Periodo_Di_Sigillatura_Scaduta,
                MeterDiag.Reset,
                MeterDiag.Errore_Memoria,
                null
            },
            [Costruttore.MADDALENA_ELECTOSONIC_OTAA_LORA] = new MeterDiag?[]
            {
                MeterDiag.Frode_Meccanica,
                MeterDiag.Frode_Magnetica,
                MeterDiag.Perdita_rilevata,
                MeterDiag.Portata_contatore_fuori_limite,
                MeterDiag.Flusso_inverso,
                MeterDiag.No_Consumption,
                MeterDiag.Reverse_Installation,
                MeterDiag.Temperatura_fuori_range,
                MeterDiag.Temperatua_Acqua_Bassa,
                MeterDiag.EmptyPipeAlarm,
                MeterDiag.Low_battery,
                MeterDiag.Livello_batteria_Critico,
                MeterDiag.Periodo_Di_Sigillatura_Scaduta,
                MeterDiag.Reset,
                MeterDiag.Errore_Memoria,
                null
            }
        };

        private TraceType CheckType(int port)
        {
            switch (port)
            {
                case 1:
                    return TraceType.Morning;
                case 2:
                    return TraceType.Afternoon;
                case 5:
                    return TraceType.Weekly;
                case 6:
                    return TraceType.Mixed;
                case 8:
                    return TraceType.Info;
                case 9:
                    return TraceType.Event;
                default:
                    throw new ArgumentException("Port number outside allowed values", "port");
            }
        }

        enum TraceType
        {
            Morning,
            Afternoon,
            Weekly,
            Info,
            Event,
            Mixed
        }

        static readonly Dictionary<int, double> MeterKFactor = new Dictionary<int, double>()
        {
            #region VIF: Energy Wh
            [0x01] = 0.01,  // w/h
            [0x02] = 0.1,
            [0x03] = 1.0,
            [0x04] = 10.0,
            [0x05] = 100.0,
            [0x06] = 1000.0,
            [0x07] = 10000.0,
            #endregion
            #region VIF: Energy KJ
            [0x08] = 0.001,  // KJ
            [0x09] = 0.01,
            [0x0A] = 0.1,
            [0x0B] = 1.0,
            [0x0C] = 10.0,
            [0x0D] = 100.0,
            [0x0E] = 1000.0,
            [0x0F] = 10000.0,
            #endregion
            #region Volume
            [0x10] = 0.001,
            [0x11] = 0.01,
            [0x12] = 0.1,
            [0x13] = 1.0,
            [0x14] = 10.0,
            [0x15] = 100.0,
            [0x16] = 1000.0,
            [0x17] = 10000.0,
            #endregion

            #region VIF/h: Energy Wh
            [0x29] = 0.01,  // w/h
            [0x2A] = 0.1,
            [0x2B] = 1.0,
            [0x2C] = 10.0,
            [0x2D] = 100.0,
            [0x2E] = 1000.0,
            [0x2F] = 10000.0,
            #endregion
            #region Flow VIF/h: Energy KJ
            [0x30] = 0.001,  // KJ/h
            [0x31] = 0.01,
            [0x32] = 0.1,
            [0x33] = 1.0,
            [0x34] = 10.0,
            [0x35] = 100.0,
            [0x36] = 1000.0,
            [0x37] = 10000.0,
            #endregion
            #region Flow VIF/h: Volume
            [0x38] = 0.001,  // l/h
            [0x39] = 0.01,
            [0x3A] = 0.1,
            [0x3B] = 1.0,
            [0x3C] = 10.0,
            [0x3D] = 100.0,
            [0x3E] = 1000.0,
            [0x3F] = 10000.0,
            #endregion
        };

        public override void ProcessDati(IStrategyResult sr, DeviceParameters dp)
        {
            //Nothing to do
        }
    }

}
