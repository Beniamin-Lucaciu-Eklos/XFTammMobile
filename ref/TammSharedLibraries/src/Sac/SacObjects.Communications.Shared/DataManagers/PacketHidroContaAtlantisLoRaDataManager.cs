using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketHidroContaAtlantisLoRaDataManager : MeasureStorageDataManager
    {
        public PacketHidroContaAtlantisLoRaDataManager(string Idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(OFG, Zona, DSTenabled)
        {
            SetStandardDataRetention(Idtlt, OutType.Tot_Vm_h);
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            PacketStream myStream = new PacketStream(((PushMessage)dataPack).Payload);
            ConfigurationHelper MyHidro = new ConfigurationHelper(myStream);
            if (MyHidro.IsValid)
                return DataManagment(MyHidro, sr, ((PushMessage)dataPack).UtcTimestamp);
            else
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Data is not an Intelis valid Object ");
                return false;
            }
        }

        protected bool DataManagment(ConfigurationHelper DataRecord, IStrategyResult sr, DateTime dataRead)
        {
            try
            {
                //sincronia orologio (?) Il device non contiene la data ma solo l'orologio
                TimeSpan DeviceClock = DataRecord.CommunicationDeviceStartTime;
                if (!DataRecord.Utc)
                    dataRead = BaseTime.ConvertUTCToRemoteTime(dataRead);
                sr.MeterInfo.ClockDisplacement = (DeviceClock - dataRead.TimeOfDay).TotalSeconds;

                //Non avendo data posso distinguere un grande ritardo da un piccolo anticipo (e viceversa), opto per il male minore
                if (Math.Abs(sr.MeterInfo.ClockDisplacement.Value) > 43200)
                    sr.MeterInfo.ClockDisplacement = sr.MeterInfo.ClockDisplacement.Value - (86400 * Math.Sign(sr.MeterInfo.ClockDisplacement.Value));

                // Alarm
                if (DataRecord.Diagnostic?.Count > 0)
                    sr.DiagnosticInformation.AddRange(DataRecord.Diagnostic);

                // Ora dell'ultimo Totalizzatore Globale
                DateTime GlobalDate = (BaseTime.ConvertLocalToRemoteTime(dataRead) - DataRecord.GlobalCounterTimestamp).Date;
                if (DataRecord.Utc)
                    GlobalDate = BaseTime.ConvertUTCToRemoteTime(GlobalDate);

                double Totalizzatore = Math.Round(DataRecord.GlobalCounter * DataRecord.ConversionFactor, 6);

                StoreMeasure(GlobalDate, OutType.Tot_Vm, Totalizzatore, ValidityCheck.Ok, sr.CommunicationStartTime);

                LoggerManager.Debug($"Id {sr.IDTLT} - Global Volume: {Totalizzatore} m3");

                // Curva
                if (DataRecord.DeltaCounter.Length > 0)
                    FillDataStore(DataRecord, GlobalDate, sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Bad Intelis Data Record: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Inserisce i valori dentro il data store per la costruzione delle curve
        /// </summary>
        /// <param name="DataRecord"></param>
        /// <param name="remoteDateTime"></param>
        /// <param name="sr"></param>
        private void FillDataStore(ConfigurationHelper DataRecord, DateTime remoteDateTime, IStrategyResult sr)
        {
            try
            {
                double[] DeltaTotalizer = FromDeltaToVolume(DataRecord);
                for (int i = 1; i <= DeltaTotalizer.Length; i++)
                {
                    double Value = Math.Round(DataRecord.ConversionFactor * DeltaTotalizer[i - 1], 6);
                    DateTime Timestamp = remoteDateTime - TimeSpan.FromMinutes(i * DataRecord.Step);
                    StoreMeasure(Timestamp, OutType.Tot_Vm, Value, ValidityCheck.Ok, sr.CommunicationStartTime);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Unable to build trace: {ex.Message}");
            }
        }

        /// <summary>
        /// Ricostruisce i totalizzatori a partire dal totalizzatore di riferimento e i delta
        /// </summary>
        /// <param name="DataRecord"></param>
        /// <returns>Il tipo associato a queste misure, se Tot_Vm_h verrà creata una curva</returns>
        /// 
        private double[] FromDeltaToVolume(ConfigurationHelper DataRecord)
        {
            double TotalCounter = DataRecord.GlobalCounter; // * DataRecord.ConversionFactor;
            double[] Result = new double[DataRecord.DeltaCounter.Length];
            for (int i = 0; i < DataRecord.DeltaCounter.Length; i++)
            {
                double Delta = DataRecord.DeltaCounter[i]; // * DataRecord.ConversionFactor;
                TotalCounter -= Delta;
                Result[i] = TotalCounter;
            }
            return Result;
        }

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            throw new NotImplementedException();
        }


        public class ConfigurationHelper
        {
            public ConfigurationHelper(PacketStream myStream)
            {
                try
                {
                    TypeFlagBitmap Tf = TypeFlagBitmap.Parse(myStream.ReadUByte());
                    if (Tf != null)
                    {
                        byte A = myStream.ReadUByte();
                        UInt16 Rh = myStream.ReadUInt16(); // Number of minutes elapsed since the first sending
                        ConfigurationBitmap Cfg = ConfigurationBitmap.Parse(myStream.ReadUInt16());
                        UInt32 C32 = myStream.ReadUInt32();
                        byte[] History = myStream.ReadAllRemainingBytes();

                        //elaborazione
                        Step = GetStep(Cfg.DeviceCommProfile);
                        ConversionFactor = Math.Pow(10, Cfg.UnitPerPulse + Cfg.Prescaling) * MeterUnitDict[Tf.Unit];
                        CommunicationDeviceStartTime = TimeSpan.FromHours(Cfg.HI);
                        GlobalCounter = C32;
                        if (Cfg.MostSignicantBitsValue > 0)
                            GlobalCounter += (Int64)Cfg.MostSignicantBitsValue << 32;
                        if (Cfg.GlobalCounterSign > 0)
                            GlobalCounter = -GlobalCounter;
                        DeltaCounter = ExtractHistoryTrace(History);
                        GlobalCounterTimestamp = TimeSpan.FromMinutes(Rh); //Potrebbe essere LocalTime o UTC
                        Diagnostic = StringBitHelper.BitmappedFlagsToList(A, IrisLoraStatusAlarms);
                        Utc = Tf.MessageType != Messagetype.StatusReportInLocalTime;
                        IsValid = true;
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Debug("Error reading Data Record: " + ex.Message);
                    IsValid = false;
                }
            }

            public readonly int Step;
            public readonly double ConversionFactor;
            public readonly TimeSpan CommunicationDeviceStartTime;
            public readonly Int64 GlobalCounter;
            public readonly Int16[] DeltaCounter;
            public readonly TimeSpan GlobalCounterTimestamp;
            public readonly List<MeterDiag> Diagnostic;
            public readonly bool Utc;
            public readonly bool IsValid;
            //public double[] DeltaTotalizer { get; set; }

            private static int GetStep(Profile profile)
            {
                switch (profile)
                {
                    case Profile.Hours24:
                    case Profile.Hours8:
                        return 60;
                    case Profile.Hours12:
                        return 30;
                    case Profile.Hours6:
                        return 15;
                    case Profile.Hours1:
                        return 10;
                    default:
                        return 0;
                }
            }

            private static Int16[] ExtractHistoryTrace(byte[] buffer)
            {
                string stringBinary = string.Concat(buffer.Select(x => Convert.ToString(x, 2).PadLeft(8, '0')));
                IEnumerable<string> values = StringBitHelper.Split(stringBinary, 14);
                return values.TakeWhile(t => t.Length == 14).Select(t => Convert.ToInt16(t, 2)).Select(v => v >= 0 ? v : (Int16)(-32768 - v)).ToArray();
            }

            /// <summary>
            /// fattore di conversione dall'unità di volume del isuratore a metri cubi
            /// </summary>
            private static readonly Dictionary<int, double> MeterUnitDict = new Dictionary<int, double>()
            {
                [0] = 0.001,            // litri (0.001 m³)
                [1] = 0.00454609,       // US Gallon (0,003785411784 m³) or Imp Gallon (0,00454609 m³)
                [2] = 1.23348183754752, // Millesimi di Acre foot (1233.48183754752 m³)
                [3] = 0.0               // Unused
            };

            private static readonly MeterDiag?[] IrisLoraStatusAlarms = new MeterDiag?[]
{
                // TO MAP
                MeterDiag.Tampering,                           //b0 Tampering
                MeterDiag.Flusso_inverso,                      //b1 Reverse Flow 
                MeterDiag.Perdita_rilevata,                    //b2 Leakage 
                MeterDiag.No_Consumption,                      //b3 Stpped Water Meter Activated = 1 / Deactivated = 0
                MeterDiag.Sotto_Flusso,                        //b4 Undersired water meter
                MeterDiag.Low_battery,                         //b5 Battery Satus 
                MeterDiag.Livello_batteria_Critico,            //b6 Battery Satus 
                null,                                          //b7 Unused
};

        }

        private class TypeFlagBitmap
        {
            public static TypeFlagBitmap Parse(byte b)
            {
                Messagetype x = (Messagetype)(b >> 4);
                switch (x)
                {
                    case Messagetype.StatusReportInLocalTime:
                    case Messagetype.StatusReportInUtcTime:
                        return new TypeFlagBitmap()
                        {
                            MessageType = x,
                            Unit = (b >> 2) & 3,
                            FirstSync = ((b >> 1) & 1) != 0,
                            ConfigurationEstablished = (b & 1) != 0
                        };
                    case Messagetype.StatusAlarm:
                        LoggerManager.Info($"Id {1} - Received unhandled 'Status ACK and configuratin' message type");
                        return null;
                    default:
                        LoggerManager.Warn($"Id {1} - Received unknown message type {x}");
                        return null;
                }
            }
            public Messagetype MessageType { get; set; }
            public int Unit { get; set; }
            public bool FirstSync { get; set; }
            public bool ConfigurationEstablished { get; set; }

            public override string ToString()
            {
                return $"Status Report: {MessageType}. Volume Units: {Unit}. First Synch: {FirstSync}. Configuration established: {ConfigurationEstablished}";
            }
        }

        private class ConfigurationBitmap
        {
            public static ConfigurationBitmap Parse(UInt16 w)
            {
                ConfigurationBitmap result = new ConfigurationBitmap
                {
                    DeviceCommProfile = (Profile)((w >> 5) & 7),
                    HI = w & 31,
                    UnitPerPulse = (w >> 13) & 7,
                    Prescaling = (w >> 11) & 3,
                    GlobalCounterSign = (w >> 10) & 1,
                    MostSignicantBitsValue = (w >> 8) & 3,
                };
                return result;
            }
            public Profile DeviceCommProfile { get; set; } // 3bits , Device Com Profile
            public int HI { get; set; } // 5bits  HI Com Start Time
            public int UnitPerPulse { get; set; }  // Esponente di potenza 10
            public int Prescaling { get; set; } // Esponente di potenza 10
            public int GlobalCounterSign { get; set; }      // 1bit. Global counter sign bit 
            public int MostSignicantBitsValue { get; set; }    // 2bit.
        }

        private enum Messagetype
        {
            Unknow,
            StatusReportInLocalTime = 9, // Local Time
            StatusAlarm = 11,            // Alarm message in UTC Time
            StatusReportInUtcTime = 13   // UTC Time
        }

        private enum Profile
        {
            Hours24 = 0,    // Normal-24  Campionamento 60'
            Hours8 = 1,     // Normal-8  Campionamento 60'
            Hours12 = 2,    // Medio-12  Campionamento 30'
            Hours6 = 3,     // Extremo-6  Campionamento 15'
            Minutes15 = 4,  // Demo-15min  Disabilitato
            Hours1 = 5,     // CHD-1h Campionamento 10'
        }
    }
}
