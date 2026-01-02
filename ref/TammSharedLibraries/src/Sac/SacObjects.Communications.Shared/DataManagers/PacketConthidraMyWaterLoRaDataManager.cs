using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketConthidraMyWaterLoRaDataManager : MeasureStorageDataManager
    {
        public PacketConthidraMyWaterLoRaDataManager(string Idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(OFG, Zona, DSTenabled)
        {
            SetStandardDataRetention(Idtlt, OutType.Qm_1h);
        }

        /// <summary>
        /// Extract V1 and V2 data of Conthidra meters
        /// </summary>
        /// <param name="dataPack"></param>
        /// <param name="sr"></param>
        /// <returns> True if everything goes well and false if there are errors </returns>
        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            DateTime dtPush = ((PushMessage)dataPack).UtcTimestamp;
            PacketStream myStream = new PacketStream(((PushMessage)dataPack).Payload);
            ConthindraV2DataRecord conthindraInfo = ConthindraV2DataRecord.ExtractRecord(myStream);
            return DataManagment(conthindraInfo, dtPush, sr);
        }

        private bool DataManagment(ConthindraV2DataRecord conthindraInfo, DateTime dtPush, IStrategyResult sr)
        {
            try
            {
                if (conthindraInfo.DateTime.HasValue)
                    sr.MeterInfo.ClockDisplacement = (conthindraInfo.DateTime.Value - dtPush).TotalSeconds;

                if (!string.IsNullOrEmpty(conthindraInfo.FirmwareVersion))
                {
                    sr.MeterInfo.VF = conthindraInfo.FirmwareVersion;
                    LoggerManager.Debug($"Id {sr.IDTLT} - Firmware Version {conthindraInfo.FirmwareVersion} ");
                }
                if (conthindraInfo.ListMeterDiag.Count > 0)
                    sr.DiagnosticInformation.AddRange(conthindraInfo.ListMeterDiag);

                if (conthindraInfo.BatteryLevel.HasValue)
                    LoggerManager.Debug($"ID {sr.IDTLT} - Meter Battery Charge: {conthindraInfo.BatteryLevel.Value}%");
                // sr.MeterInfo.BatteryDataLogger = conthindraInfo.BatteryLevel.Value; // In attesa di informazioni da Conthindra

                // Profilo di Communicazione Standard / Extreme
                LoggerManager.Debug($"Id {sr.IDTLT} - Communication Profile = {(conthindraInfo.CommunicationProfile == 0 ? "Standard" : "Extreme")}");

                LoggerManager.Debug($"Id {sr.IDTLT} - Readings from: {(conthindraInfo.FrameIndex == 0 ? "12h00 to 00h00 (UTC)" : "00h00 to 12h00 (UTC)")}");

                // Frame index: se è un giornaliero verrà promosso
                StoreMeasure(BaseTime.ConvertUTCToRemoteTime(conthindraInfo.BaseTotalizerDateTime.Value), OutType.Tot_Vm, conthindraInfo.PulseCounter * conthindraInfo.CounterCoef / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);

                // Current Volume
                double ActualVolume = conthindraInfo.ActualIndex * conthindraInfo.CounterCoef;
                StoreMeasure(BaseTime.ConvertUTCToRemoteTime(conthindraInfo.DateTime.Value), OutType.Tot_Vm, ActualVolume / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                LoggerManager.Debug($"Id {sr.IDTLT} - Actual reading: {ActualVolume}");

                DateTime dateOffset = GetDateOffset(conthindraInfo.FrameIndex, conthindraInfo.DateTime.Value);

                //Lettura dei 12 consumi orari
                for (int i = 0; i < conthindraInfo.ListArrayTrace.Count; i++)
                {
                    double delta = BitConverter.ToInt16(conthindraInfo.ListArrayTrace[i], 0);
                    StoreMeasure(BaseTime.ConvertUTCToRemoteTime(dateOffset.AddHours(i - (conthindraInfo.ListArrayTrace.Count - 1))), OutType.Qm_1h, ((delta == -32768) ? 0 : delta) * conthindraInfo.CounterCoef / 1000.0,
                        ValidityCheck.Ok, sr.CommunicationStartTime);
                }
                /*
                //Simone§ Si può spostare questa insert nella fase finale? La strategia, normalmente popola solo il Measure Container
                double tot = conthindraInfo.ActualIndex * conthindraInfo.CounterCoef;
                StoreMeasure(BaseTime.ConvertUTCToRemoteTime(conthindraInfo.DateTime.Value), OutType.Tot_Vm, tot / 1000.0, ValidityCheck.Ok, sr.CommunicationStartTime);
                //sr.Readings.Add(CreateMeterReading(conthindraInfo.DateTime.Value, tot / 1000.0, OutType.Tot_Vm));
                LoggerManager.Debug($"Id {sr.IDTLT} - Actual reading: {tot}");


                DateTime dateOffset = (conthindraInfo.FrameIndex == 0) ? conthindraInfo.DateTime.Value.Date.AddDays(-1).AddHours(12) : conthindraInfo.DateTime.Value.Date;
                dateOffset = BaseTime.ConvertUTCToRemoteTime(dateOffset);
                //Lettura dei 12 consumi e trasformazione in totalizzatori orari
                for (int i = 1; i <= conthindraInfo.ListArrayTrace.Count; i++)
                {
                    double delta = BitConverter.ToInt16(conthindraInfo.ListArrayTrace[i - 1], 0);
                    double volume = (conthindraInfo.Latched_Index + ((delta == -32768) ? 0 : delta)) * conthindraInfo.CounterCoef / 1000.0;
                    //Simone§ inserire in MeasureStorage ed indicare nel costruttore la DataRetention richiesta
                    StoreMeasure(dateOffset.AddHours(i), OutType.Tot_Vm_h, volume, ValidityCheck.Ok, sr.CommunicationStartTime);
                    //DataStore.Insert(DataHelper.CreateMeasureDescriptor(BaseTime.ConvertUTCToRemoteTime(dateOffset.AddHours(i)), OutType.Tot_Vm_h, volume, ValidityCheck.Ok, Ora));
                }
                */
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Extract MyWater2 error {ex.Message} ");
                return false;
            }
            return true;
        }

        /// Calcola l'offset della data in base all'indice del frame e alla data di comunicazione.Se frameIndex è 0, restituisce la data base, Se frameIndex è 1, aggiunge 12 ore alla data base e sottrae un giorno se l'ora è minore di 12
        /// <param name="frameIndex">Indice del frame (0 o 1).</param>
        /// <param name="communicationDate">Data di comunicazione.</param>
        /// <returns>La data di offset calcolata.</returns>
        public static DateTime GetDateOffset(int frameIndex, DateTime communicationDate)
        {
            DateTime baseDate = communicationDate.Date;
            int hour = communicationDate.Hour;
            return frameIndex switch
            {
                0 => baseDate,
                1 => baseDate.AddHours(12).AddDays(hour < 12 ? -1 : 0),
                _ => throw new ArgumentException("frameIndex non valido")
            };
        }

        public override void ProcessDati(IStrategyResult sr, DeviceParameters dp)
        {
            //Nothing to do
        }

        /// <summary>
        /// Conthidra V2 data record class
        /// </summary>
        public class ConthindraV2DataRecord
        {
            public int FrameVersion { get; set; }
            public string FirmwareVersion { get; set; }
            public string DeviceSN { get; set; }
            public string MeterSN { get; set; }
            public DateTime? DateTime { get; set; }
            public DateTime? BaseTotalizerDateTime { get; set; }
            public double? BatteryLevel { get; set; }
            public int CommunicationProfile { get; set; }
            public int FrameIndex { get; set; }
            public int Latch_Pulse_Offset { get; set; }
            public double CounterCoef { get; set; }
            public double ActualIndex { get; set; }
            public double PulseCounter { get; set; }
            public List<byte[]> ListArrayTrace { get; set; }
            public List<MeterDiag> ListMeterDiag { get; set; }

            public static ConthindraV2DataRecord ExtractRecord(PacketStream myStream)
            {
                ConthindraV2DataRecord result = new();
                if (myStream.Position >= myStream.Length)
                    result = null;
                else
                    result.ReadRecord(myStream);
                return result;
            }

            private void ReadRecord(PacketStream myStream)
            {
                try
                {
                    while (myStream.Position < myStream.Length)
                    {
                        (FrameVersion, FirmwareVersion) = ReadFrameVersionAndFirmwareVersion(myStream.ReadBytes(2));
                        DeviceSN = myStream.ReadUInt32().ToString();
                        MeterSN = StringByteHelper.ByteArrayToString(myStream.ReadBytes(5));
                        DateTime = EpochLibrary.Unix.ToDateTime(myStream.ReadUInt32());
                        BaseTotalizerDateTime = GetDatetimeBaseTotalizer(DateTime.Value);
                        (ListMeterDiag, BatteryLevel) = ReadMeterDiagAndBatteryLevel(myStream.ReadBytes(2));
                        // period volume Usage 12 diff
                        ListArrayTrace = ListHelper.SplitArray(myStream.ReadBytes(24), 2).Reverse().ToList();
                        (CommunicationProfile, FrameIndex) = ReadComProfileAndFrameIndex(myStream.ReadByte());
                        // Add pulse offset, counter coef, pulse counter
                        (Latch_Pulse_Offset, CounterCoef) = GetLatchPulseOffetAndCounter(myStream.ReadBytes(3));
                        PulseCounter = myStream.ReadUInt32();  // Totalizzatore attuale = Latch_Pulse_Offset + PulseCounter
                        ActualIndex = Latch_Pulse_Offset + PulseCounter;
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Debug("Error reading Data Record: " + ex.Message);
                }
            }

            private (int LatchPulse, double CounterCoef) GetLatchPulseOffetAndCounter(byte[] lpc)
            {
                // 2,5byte + 4 bit per il counter coef
                (int LatchPulse, double CounterCoef) Result;
                Result.LatchPulse = (lpc[0] << 12) | (lpc[1] << 4) | (lpc[2] >> 4);
                if ((Result.LatchPulse & 0x80000) != 0)  // if it is a negative value fill the rest of the INT32
                    Result.LatchPulse = (Int32)(Result.LatchPulse | 0xFFF00000);
                Result.CounterCoef = V2MeterKFactor[lpc[2] & 15];
                return Result;
            }

            private (int FrameVersion, string FirmwareVersion) ReadFrameVersionAndFirmwareVersion(byte[] ffw)
            {
                (int FrameVersion, string FirmwareVersion) Result;
                Result.FrameVersion = ffw[0] >> 4;
                Result.FirmwareVersion = $"{ffw[0] & 15:X2}.{ffw[1]:X2}";
                return Result;
            }

            private (List<MeterDiag> ListMeterDiag, double BatteryLevel) ReadMeterDiagAndBatteryLevel(byte[] mdbl)
            {
                (List<MeterDiag> MetDiag, double BattLevel) Result;
                Result.BattLevel = BatteryPercentageLevel[mdbl[1] & 15];
                Result.MetDiag = new List<MeterDiag>();
                Result.MetDiag.AddRange(StringBitHelper.BitmappedFlagsToList(mdbl[0], ConthidraV2Diag));
                Result.MetDiag.AddRange(StringBitHelper.BitmappedFlagsToList((byte)(mdbl[1] >> 4), ConthidraV2DiagExt));
                return Result;
            }

            private (int ComProfile, int FrameIndex) ReadComProfileAndFrameIndex(int x)
            {
                (int ComProfile, int FrameIndex) Result;
                Result.ComProfile = x >> 4;  // 0 Standard, Extreme
                Result.FrameIndex = x & 15;  // 0: 12-00, 1: 00-12  
                return Result;
            }

            /// <summary>
            /// Divisione dell'ora del giorno in segmenti da 6 ore e calcolando direttamente l'ora più vicina del segmento.
            /// </summary>
            /// <param name="dtime"></param>
            /// <returns></returns>
            private DateTime GetDatetimeBaseTotalizer(DateTime dtime)
            {
                int hourSegment = (dtime.Hour / 6) * 6;
                return dtime.Date.AddHours(hourSegment);
            }

            private static readonly MeterDiag?[] ConthidraV2Diag = new MeterDiag?[]
            {
                MeterDiag.Portata_contatore_fuori_limite,      //b0 Errore Max Flow
                MeterDiag.Frode_Magnetica,                     //b1 ERROR_SABOTAGE
                MeterDiag.Perdita_rilevata,                    //b2 ERROR_LEAKAGE 
                MeterDiag.Flusso_inverso,                      //b3 ERROR_REVERSE_FLOW 
                MeterDiag.Temperatura_fuori_range,             //b4 ERROR_EXTREME_CONDITIONS
                MeterDiag.Misuratore_Bloccato,                 //b5 BLOCKED_WATERMETER 
                MeterDiag.Temporary_Error,                     //b6 ERROR_HARDWARE_TEMPORAL
                MeterDiag.Permanent_Error,                     //b7 ERROR_HARDWARE_PERMANENT
            };

            private static readonly MeterDiag?[] ConthidraV2DiagExt = new MeterDiag?[]
            {
                MeterDiag.Sensore_Rimosso,                     //b0 ERROR_REMOVE 
                MeterDiag.Local_Communication_Success,         //b1 FLAG_LOCAL_COMM 
                MeterDiag.Sotto_Flusso,                        //b2 ERROR_MIN_FLOW
                MeterDiag.Low_battery,                         //b3 ERROR_LOW_BATTERY 
            };

            static readonly double[] BatteryPercentageLevel = new double[]
            {
                3,    //0
                5,
                10,
                15,
                20,   //4
                25,
                30,
                40,
                50,   //8
                60,
                70,
                80,
                85,  //12
                90,
                95,
                100,
            };

            static readonly Dictionary<int, double> V2MeterKFactor = new Dictionary<int, double>()
            {
                [0] = 1000.0,
                [1] = 10000.0,
                [2] = 100000.0,
                [12] = 0.1,
                [13] = 1.0,
                [14] = 10.0,
                [15] = 100.0,
            };
        }
    }
}
