using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
//using static SACObjects.Communications.DataManagers.ItronLoraObjectData;

namespace SACObjects.Communications.DataManagers
{
    public class ItronLoraObjectData
    {
        #region Enums

        public enum FramePeriodType
        {
            H3,  // 3 Ore 
            H6,  // 6 Ore 
            H12, // 12 Ore
            D,   // Giornaliera
            W,   // Settimanale
            M,   // Mensile
            Sp,  // Spontanea
        }

        public enum SecurityLevel
        {
            SecurityHight = 0,
            SecurityMedium = 1,
            SecurityLow = 2,
            Rfu = 3,
        }

        public enum ItronPeriod
        {
            Daily = 2,
            Hourly = 3,
            Qminutes = 4,
        }

        #endregion

        #region Utility Classes
        public class Preamble
        {
            public SecurityLevel FrameFormatSecurity { get; set; }
            public FramePeriodType FramePeriodType { get; set; }
            public int FrameGenerationTimeNumber { get; set; }
            public int MsgCounter { get; set; }
        }

        public class PeriodicityInfo
        {
            public readonly FramePeriodType PeriodFrame;
            private int SampleInterval { get; set; }
            public int FrameNumber(int x)
            {
                return x * SampleInterval;
            }
            public PeriodicityInfo(FramePeriodType periodFrame, int fNumberDict)
            {
                //this.DictFrameNumber = fNumberDict;
                this.SampleInterval = fNumberDict;
                this.PeriodFrame = periodFrame;
            }
        }

        public class MeterRegisterConfig
        {
            public double PulseOrUnitValue { get; set; } = 1;
            public double? TempUnit { get; set; } // Only for Intelis
            public int? Digit { get; set; } // Only for Cyble5
        }

        public class MeterInfo
        {
            public int MeterDigit { get; set; }
            public double? BatteryLifeTime { get; set; }
            public string MeterId { get; set; }
            public string ProductVersion { get; set; }
        }

        public class MeterReadingCollection
        {
            public double? VolumeIndex { get; set; }
            public double? BackflowIndex { get; set; }
            public double? VolumeGlobalLast { get; set; }
            public Trace Trace { get; set; }
        }

        public class Trace
        {
            public int ObjectIdTrace { get; set; }
            public int StepTrace { get; set; } = 1;
            public double[] Values { get; set; }
        }

        public class ObjectInfo
        {
            public string ObjectName { get; set; }
            public bool HasTrace { get; set; }
            public delegate void NotifyCallDelegate(ItronDataRecord result, PacketStream myStream);
            public NotifyCallDelegate NotifyCallHandler { get; set; }


            public ObjectInfo(string objName, bool hasTrace, NotifyCallDelegate notyfyDelegate)
            {
                this.ObjectName = objName;
                this.HasTrace = hasTrace;
                this.NotifyCallHandler = notyfyDelegate;
            }
        }

        public class FdrConfig
        {
            public int FrameHour { get; set; }
            public double Interval { get; set; }    //Ore (o frazione d'ora) di campionamento
        }

        public class ObjectReserved
        {
            public int ObjectId { get; set; }
            public byte[] ObjectData { get; set; }
        }

        #endregion

        public class ItronDataRecord //: ITronBase
        {
            public DateTime? DateTime { get; set; }

            public Preamble ObjectPreamble { get; set; }

            #region Meter Config

            public string ConfigValue { get; set; }
            public MeterRegisterConfig MetRegConfig { get; set; }
            public FdrConfig FdrConfig { get; set; }

            #endregion

            #region Meter Info

            public MeterInfo MetInfo { get; set; }

            #endregion

            #region Readings

            public MeterReadingCollection MeterReadingCol { get; set; }

            #endregion

            #region Diag & Reserved

            public List<MeterDiag> ListMeterDiag { get; set; }
            public List<ObjectReserved> ListReservedObject { get; set; }

            #endregion

            public bool ObjectValid { get; set; }

            public ItronDataRecord(string confValue)
            {
                ObjectValid = false;
                ConfigValue = confValue;
            }

            public static ItronDataRecord ExtractRecord(ReadOnlyDictionary<int, ItronLoraObjectData.ObjectInfo> PrivateDict, PacketStream myStream, string mConfig)
            {
                if (myStream.Position >= myStream.Length)
                    return null;

                try
                {
                    ItronDataRecord result = new ItronDataRecord(mConfig)
                    {
                        ObjectPreamble = new Preamble(),
                        FdrConfig = new FdrConfig(),
                        MetRegConfig = new MeterRegisterConfig(),
                        MetInfo = new MeterInfo(),
                        MeterReadingCol = new MeterReadingCollection() { Trace = new Trace() },
                        ListMeterDiag = new List<MeterDiag>(),
                        ListReservedObject = new List<ObjectReserved>()
                    };

                    result.ObjectPreamble = ReadPrambleFromStream(myStream);
                    result.ReadRecord(PrivateDict, myStream);
                    return result;
                }
                catch (Exception ex)
                {
                    LoggerManager.Warn($"Error occur when extracting Periodicity information: {ex.Message}");
                }
                return null;
            }

            private static Preamble ReadPrambleFromStream(PacketStream myStream)
            {
                int id = myStream.ReadByte();
                PeriodicityInfo PeriodInfo = ItronFrameType[(id >> 3) & 7];
                return new Preamble()
                {
                    FrameFormatSecurity = (SecurityLevel)((id >> 6) & 3),
                    FramePeriodType = PeriodInfo.PeriodFrame,
                    FrameGenerationTimeNumber = (PeriodInfo.PeriodFrame == FramePeriodType.H3 || PeriodInfo.PeriodFrame != FramePeriodType.H6 || PeriodInfo.PeriodFrame != FramePeriodType.H12) ? PeriodInfo.FrameNumber(id & 7) : 0,
                    MsgCounter = myStream.ReadUInt16()
                };
            }

            private void ReadRecord(ReadOnlyDictionary<int, ItronLoraObjectData.ObjectInfo> PrivateDict, PacketStream myStream)
            {
                try
                {
                    while (myStream.Position < myStream.Length)
                    {
                        int ObjectId = myStream.ReadByte();
                        ObjectInfo Info = PrivateDict[ObjectId];
                        if (Info.HasTrace)
                            MeterReadingCol.Trace.ObjectIdTrace = ObjectId;
                        Info.NotifyCallHandler(this, myStream);
                    }
                    ObjectValid = true;
                }
                catch (Exception ex)
                {
                    LoggerManager.Debug("Error reading Data Record: " + ex.Message);
                }
            }

            static readonly ReadOnlyDictionary<int, PeriodicityInfo> ItronFrameType = new ReadOnlyDictionary<int, PeriodicityInfo>(
                new Dictionary<int, PeriodicityInfo>()
                {
                    [0] = new PeriodicityInfo(FramePeriodType.H3, 3),
                    [1] = new PeriodicityInfo(FramePeriodType.H6, 6),
                    [2] = new PeriodicityInfo(FramePeriodType.H12, 12),
                    [3] = new PeriodicityInfo(FramePeriodType.D, 0),
                    [4] = new PeriodicityInfo(FramePeriodType.W, 0),
                    [5] = new PeriodicityInfo(FramePeriodType.M, 0),
                    [6] = new PeriodicityInfo(FramePeriodType.Sp, 0)
                });

        }


        public static class ExtractionLibrary
        {
            public static DateTime ExtractDateTime(uint value)
            {
                //Date Time  Numero di secondi dall'1-1-2013)
                return new DateTime(2013, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(value);
            }

            public static MeterRegisterConfig ExtractMeterAndRegisterConfig(ItronDataRecord result, PacketStream myStream, ItronLoraModel myModel)  // Check Clyde
            {
                /* Meter Config
                Unitary Value = 0000100(2) = 4(10) => Unitary Value = 4 = 1L
                Water Temperature Unit = 0(2) = 0(10) => Water Temperature Unit = 0 = Celcius */
                int tmp = myStream.ReadByte();
                int confValue = (tmp == 0xFF) ? Int32.Parse(result.ConfigValue) : tmp;

                MeterRegisterConfig mrc = new MeterRegisterConfig
                {
                    PulseOrUnitValue = ExtractPulse(confValue)
                };
                switch (myModel)
                {
                    case ItronLoraModel.Intelis:
                        mrc.TempUnit = ExtractWaterTemp(confValue);
                        mrc.Digit = null;
                        break;
                    case ItronLoraModel.Cyble5:
                        mrc.Digit = myStream.ReadByte();
                        mrc.TempUnit = null;
                        break;
                    default:
                        throw new InvalidOperationException($"Unsupported model: {myModel}");
                }

                return mrc;
            }

            public static double ExtractPulse(int confValue) // comune a Intelis e Cyble
            {
                MeterConfigKFactor.TryGetValue(confValue & 127, out double result);
                return result;
            }

            private static double ExtractWaterTemp(int confValue) // Solo per Intelis
            {
                return MBusHelper.IsBitSet((byte)confValue, 7) ? 0 : 273.15;
            }

            public static string ExtractMeterId(PacketStream myStream)
            {
                // Meter Id
                return StringByteHelper.ByteArrayToString(myStream.ReadBytes(17));
            }

            public static ObjectReserved AddReservedObject(int objId, int lenght, PacketStream myStream)
            {
                return new ObjectReserved() { ObjectId = objId, ObjectData = myStream.ReadBytes(lenght) };
            }

            public static void ExtractFdrConfig(ItronDataRecord result, PacketStream myStream)
            {
                //FDR Config
                int value = myStream.ReadByte();
                // Primi 3bit --> periodicita, ultimi 5 -> l'orario
                ItronPeriod period = (ItronPeriod)(value & 7);
                switch (period)
                {
                    case ItronPeriod.Daily:
                        result.FdrConfig = new FdrConfig() { Interval = 24, FrameHour = (value >> 3) & 31 };
                        break;
                    case ItronPeriod.Hourly:
                        result.FdrConfig = new FdrConfig() { Interval = 1, FrameHour = 0 };
                        break;
                    case ItronPeriod.Qminutes:
                        result.FdrConfig = new FdrConfig() { Interval = 0.25, FrameHour = 0 };
                        break;
                    default:
                        result.FdrConfig = new FdrConfig() { Interval = 0, FrameHour = 0 };
                        break;
                }
            }

            public static double ExtractVolumeOrBackflowIndex(PacketStream myStream)
            {
                // Volume Index, Backflow Index
                return myStream.ReadUInt32();
            }

            public static void ExtractVolumeGlobal(ItronDataRecord result, PacketStream myStream)
            {
                // Volume Global Index
                result.MeterReadingCol.VolumeGlobalLast = myStream.ReadUInt32();
            }

            public static string ProductVersion(byte[] buffer)
            {
                // Firmware Version
                return GetVF(buffer.Take(4).ToArray(), buffer.Skip(4).Take(buffer.Length - 4).ToArray());
            }

            public static int ExtractBatteryLifeTime(PacketStream myStream)
            {
                // Battery Life
                return myStream.ReadByte() * 720;
            }

            private static string GetVF(byte[] FV, byte[] HV)
            {
                // HV=0000 FV=02010304  -> 0.0/2.1.3.4        
                string Hardware = string.Join(".", HV.Select(b => b.ToString()));
                string Firmware = string.Join(".", FV.Select(b => b.ToString()));
                return $"{Hardware}/{Firmware}";
            }

            private static List<byte[]> GetListBySampleAndSigned(int last, int size, PacketStream myStream)
            {
                return ListHelper.SplitArray(myStream.ReadBytes(last), size).ToList();
            }

            public static List<MeterDiag> ExtractPermanentAlarms(PacketStream myStream)
            {
                // Permanent Alarms
                return MeterDiad(myStream, Itron_Lora_Permanent_MeterDiag);
            }

            public static List<MeterDiag> ExtractDailyAlarms(PacketStream myStream)
            {
                // Daily Alarms
                return MeterDiad(myStream, Itron_Lora_Daily_MeterDiag);
            }

            public static List<MeterDiag> ExtractMonthlyAlarms(PacketStream myStream)
            {
                // Montly Alarms
                return MeterDiad(myStream, Itron_Lora_Monthly_MeterDiag);
            }

            public static List<MeterDiag> ExtractExtendedAlarms(PacketStream myStream)
            {
                // Extended Alarms
                return MeterDiad(myStream, Itron_Lora_Extended_MeterDiag);
            }

            private static List<MeterDiag> MeterDiad(PacketStream myStream, MeterDiag?[] MeterDiagTable)
            {
                return MeterDiagnostics(myStream.ReadUByte(), MeterDiagTable);
            }

            private static List<MeterDiag> MeterDiagnostics(byte diag, MeterDiag?[] meterDiag)
            {
                try
                {
                    return StringBitHelper.BitmappedFlagsToList(diag, meterDiag);
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($" Error on extract Meter Diagnostic: {ex.Message}");
                }
                return new List<MeterDiag>();
            }

            public enum ByteSize
            {
                Signed8 = 1,
                Signed16 = 2,
                Signed24 = 3,
                Signed32 = 4
            }

            public static double[] ExtractLastTraceValues(PacketStream myStream, int qty, ByteSize byteSize)
            {
                double[] result = new double[qty];
                for (int i = 0; i < qty; i++)
                {
                    result[i] = ReadSigned(myStream, byteSize);
                }
                return result;
            }

            private static double ReadSigned(PacketStream myStream, ByteSize byteSize)
            {
                switch (byteSize)
                {
                    case ByteSize.Signed8:
                        return myStream.ReadSByte();
                    case ByteSize.Signed16:
                        return myStream.ReadInt16();
                    case ByteSize.Signed24:
                        return myStream.ReadInt24();
                    case ByteSize.Signed32:
                        return myStream.ReadInt32();
                    default:
                        throw new ArgumentException("Parametro inaccettabile", "byteSize");
                }
            }

            #region Dictionaries

            static readonly Dictionary<int, double> MeterConfigKFactor = new Dictionary<int, double>()
            {
                [3] = 0.1,          //100ml 
                [4] = 1.0,          //1l 
                [5] = 10.0,         //10l
                [6] = 100.0,        //100l 
                [7] = 1000.0,       //1m3 
                                    //
                                    //
                [50] = 0.0378,      // Galoni 
                [51] = 0.00378,     // Galoni 
                                    //
                                    //
                [101] = 0.0283168,  // Piede cubo --> 1m3
                [102] = 0.283168,   // Piede cubo --> 1m3
            };

            private static readonly MeterDiag?[] Itron_Lora_Permanent_MeterDiag = new MeterDiag?[]
            {
                        MeterDiag.Reverse_Installation,             //0: Reserved meter alarm
                        MeterDiag.Misuratore_Bloccato,              //1: Meter Blocked
                        MeterDiag.Low_battery,                      //2: Low Battery
                        MeterDiag.Burst,                            //3: Broken Pipe Alamr
                        MeterDiag.Frode_Magnetica,                  //4: Tamper error, 
                        null,                                       //5: memorized removal Alarm 
                        null,                                       //6: MBus Credit Alarm, 
                        MeterDiag.NFC_Corrotta,                     //7: NFC Credit Alarms
            };

            private static readonly MeterDiag?[] Itron_Lora_Daily_MeterDiag = new MeterDiag?[]
            {
                        MeterDiag.Flusso_inverso,                   //0: Previous Day Backflow
                        MeterDiag.Perdita_rilevata,                 //1: Previous Day Leakage
                        MeterDiag.Portata_Max_Min_Non_Valide,       //2: Previous Day Peakflow
                        MeterDiag.Temperatua_Acqua_Alta,            //3: Previous Day Temp above
                        MeterDiag.Temperatua_Acqua_Bassa,           //4: Previous Day Temp below, 
                        MeterDiag.Aria_Rilevata,                    //5: Previous Day Air pipe 
                        null,                                       //6: null, 
                        null,                                       //7: null
                        null,                                       //8: null
                        null,                                       //9: null
            };

            private static readonly MeterDiag?[] Itron_Lora_Extended_MeterDiag = new MeterDiag?[]
            {
                        null,                                       //0: null
                        null,                                       //1: null
                        null,                                       //2: null
                        null,                                       //3: Scalling Alarm
                        null,                                       //4: Computer Battery Alarm, 
                        null,                                       //5: null
                        null,                                       //6: null
                        null,                                       //7: null
            };

            private static readonly MeterDiag?[] Itron_Lora_Monthly_MeterDiag = new MeterDiag?[]
            {
                        null,                                       //0: null
                        null,                                       //1: null
                        null,                                       //2: null
                        null,                                       //3: null 
                        null,                                       //4: null  
                        null,                                       //5: Previous month volume above threshold
                        null,                                       //6: Previous month volume below threshold
                        null,                                       //7: null
            };

            #endregion
        }
    }
}