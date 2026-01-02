using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class E5565_DataManager : MeasureStorageDataManager
    {
        public E5565_DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode)
        {
            //Questa parte di creazione del Basetime si potrebbe spostare nel Dlms_DataManager o addirittura nel BaseDataManager
            if ((ofgc < 0) || (ofgc > 23))
            {
                LoggerManager.Error("OFG {0} is out of range", ofgc);
                throw new ArgumentOutOfRangeException(string.Format("OFG {0} is out of range", ofgc));
            }
            TimeSpan ofgSpan = TimeSpan.FromHours(ofgc);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, TimeZoneHelper.Zone.UTC);
        }

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            LoggerManager.Info("ID {0} - No post process operation to perform", sr.IDTLT);
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            return (dataPack as Protocol_Object).EstraiDati(sr, BaseTime);
        }

        //---------------------------------------------------------------------------------------

        public static byte[] BuildProfile(IEnumerable<string> ParProgDetails)
        {
            //In base ai "Parametri Profili Giornalieri Dettagli" ricostruisco un buffer
            //di 288 elementi per regolare il SetPoint di pressione ogni 5'
            //Per definizione deve cominciare con I00:00.....
            if (!ParProgDetails.First().StartsWith("I00:00"))
                throw new FormatException("Profile definition doesn't begin with I00:00");

            List<byte> result = new List<byte>(288 * 3);
            //Profilo I: calcolato in base alle prove fatte
            ParProgDetail prev = null;
            foreach (string item in ParProgDetails)
            {
                //Fondo Scala 100 mbar
                // 1 unità 1 / 255 * 100 =  0.392 mbar circa
                // 5 mbar => 5 / 100 * 255 = 12.75 unità => 13 unità
                ParProgDetail curr = new ParProgDetail(item, prev);
                for (int i = 0; i < curr.Slots; i++)
                    result.Add((byte)Math.Round(curr.Value * 2550));  //misure in bar
                prev = curr;
            }
            if (result.Count != 288)
                throw new FormatException("Profile definition doesn't cover 24h");
            //Profilo II: di sicurezza che per ora considero pari a MAX + 5*1.07 (in base agli esempi letti)
            byte max = (byte)(result.Max() + 13); // aggiungo circa 5 mbar al massimo del profilo (13/2550 bar)
            for (int i = 0; i < 288; i++)
                result.Add(max);
            //Profilo III: di manutenzione: che per ora considero uguale a quello di sicurezza
            for (int i = 0; i < 288; i++)
                result.Add(max);
            byte[] final_result = result.ToArray();
            LoggerManager.Debug("Profilo 1: {0}", LogHelper.HexFormat(result.Take(288).ToArray()));
            LoggerManager.Debug("Profilo 2: {0}", LogHelper.HexFormat(result.Skip(288).Take(288).ToArray()));
            LoggerManager.Debug("Profilo 3: come precedente");
            return final_result;
        }

        class ParProgDetail
        {
            public TimeSpan Begin;
            public double Value;
            public int Slots;
            public TimeSpan End { get { return Begin + TimeSpan.FromMinutes(5 * Slots); } }

            public ParProgDetail(string tripla, ParProgDetail prev)
            {
                string[] x = tripla.Split('_');
                Value = double.Parse(x[2], System.Globalization.CultureInfo.InvariantCulture);
                Slots = int.Parse(x[1]) / 5;
                if (string.IsNullOrEmpty(x[0]))
                    Begin = prev.End;
                else
                {
                    if (x[0].First() == 'I')
                        Begin = TimeSpan.ParseExact(x[0], "\\Ihh\\:mm", null);
                    if (x[0].First() == 'F')
                        throw new FormatException("Invalid format string");
                }
            }
        }

        //---------------------------------------------------------------------------------------

        public abstract class Protocol_Object
        {
            public byte odt;
            public UInt16 address;
            public byte len;
            protected Protocol_Object(byte odt, UInt16 address, byte len)
            {
                this.odt = odt;
                this.address = address;
                this.len = len;
            }
            public abstract bool Read(byte[] buffer);
            public virtual byte[] Write()
            {
                throw new AccessViolationException("Write attempt on Read Only object");
            }

            public abstract bool EstraiDati(IStrategyResult sr, TimeZoneHelper tzh);
        }
        public class RawObject : Protocol_Object
        {
            byte[] buffer;
            public RawObject(byte odt, UInt16 address, byte len) : base(odt, address, len) { }
            public RawObject(byte odt, UInt16 address, byte[] buffer) : base(odt, address, (byte)buffer.Length)
            {
                this.buffer = buffer;
            }
            public override bool Read(byte[] buffer)
            {
                this.buffer = buffer;
                return true;
            }
            public override byte[] Write()
            {
                return this.buffer;
            }
            public override bool EstraiDati(IStrategyResult sr, TimeZoneHelper tzh) { return true; }
        }
        public class ClockObject : Protocol_Object
        {
            public DateTime timestamp;
            public ClockObject() : base(0, 59, 6) { }
            public ClockObject(DateTime timestamp) : this()
            {
                this.timestamp = timestamp;
            }
            public override bool Read(byte[] buffer)
            {
                try
                {
                    LoggerManager.Debug("Received clock: {0:00}/{1:00}/{2:00} {3:00}:{4:00}:{5:00}", buffer[3], buffer[4], buffer[5], buffer[2], buffer[1], buffer[0]);
                    timestamp = new DateTime(buffer[5] + 2000, buffer[4], buffer[3], buffer[2], buffer[1], buffer[0], DateTimeKind.Utc);
                    return true;
                }
                catch (Exception)
                {
                    LoggerManager.Warn("Invalid values for clock");
                    return false;
                }
            }
            public override byte[] Write()
            {
                byte[] result = new byte[6];
                result[0] = (byte)timestamp.Second;
                result[1] = (byte)timestamp.Minute;
                result[2] = (byte)timestamp.Hour;
                result[3] = (byte)timestamp.Day;
                result[4] = (byte)timestamp.Month;
                result[5] = (byte)(timestamp.Year - 2000);
                return result;
            }
            public override bool EstraiDati(IStrategyResult sr, TimeZoneHelper tzh)
            {
                sr.MeterInfo.ClockDisplacement = (tzh.ConvertDeviceToUTC(timestamp) - DateTime.UtcNow).TotalSeconds;
                LoggerManager.Debug("ID {0} - Clock was {1}, offset is {2}", sr.IDTLT, timestamp, sr.MeterInfo.ClockDisplacement);
                return true;
            }
        }

        public class ManufacturerId : Protocol_Object
        {
            public string Code;
            public ManufacturerId() : base(0, 6, 5) { }
            public override bool Read(byte[] buffer)
            {
                Code = Encoding.ASCII.GetString(buffer).TrimEnd('\0');
                return true;
            }
            public override bool EstraiDati(IStrategyResult sr, TimeZoneHelper tzh)
            {
                return true;
            }
        }

        public class StrategyId : Protocol_Object
        {
            public byte Code { get; protected set; }
            public UInt16 TableLength { get; protected set; }
            public StrategyId(byte odt) : base(odt, 1, 3) { }
            public override bool Read(byte[] buffer)
            {
                TableLength = (UInt16)((buffer[0] << 8) + buffer[1]);
                Code = buffer[2];
                return true;
            }
            public override bool EstraiDati(IStrategyResult sr, TimeZoneHelper tzh)
            {
                LoggerManager.Debug("ID {0} - Table type: {1} of {2} byte", sr.IDTLT, Code, TableLength);
                return true;
            }
        }

        public class InstantValue : Protocol_Object
        {
            public MeterReading mr;
            public InstantValue(byte odt) : base(odt, 3, 13) { }
            public override bool Read(byte[] buffer)
            {
                if (buffer[0] > 4)
                    return false;
                float fondo_scala = MinifloatHelper.Float3.FromByteArray(buffer, 3);
                int value = (buffer[0] == 4) ? (buffer[11] << 8) + buffer[12] : buffer[11];
                mr = new MeterReading();
                mr.Check = ValidityCheck.Ok;
                mr.Timestamp = DateTime.UtcNow;
                mr.Value = fondo_scala * value / 254.0;
                switch (buffer[6])
                {
                    case 0:     //Gauge Pressure in bars
                    case 1:     //Absolute Pressure in bars
                        mr.PhysicalQuantity = OutType.P;
                        break;
                    case 2:     //Volume Gas Flow in standard cubic feet per hour
                        mr.PhysicalQuantity = OutType.Qb;
                        mr.Value *= 0.0283168; //-->m3
                        break;
                    case 3:     //Volume Gas Flow in actual cubic feet per hour
                        mr.PhysicalQuantity = OutType.Qm;
                        mr.Value *= 0.0283168; //-->m3
                        break;
                    case 4:     //Volume Gas Flow in standard cubic metres per hour
                        mr.PhysicalQuantity = OutType.Qb;
                        break;
                    case 5:     //Volume Gas Flow in actual cubic metres per hour
                        mr.PhysicalQuantity = OutType.Qm;
                        break;
                    case 6:     //Velocity Gas Flow in feet per second
                        mr.PhysicalQuantity = OutType.Qm;  //TODO da creare il nuovo OutType ---------------------------
                        mr.Value *= 0.3048;    //-->m/s
                        break;
                    case 7:     //Velocity Gas Flow in metres per second
                        mr.PhysicalQuantity = OutType.Qm;  //TODO da creare il nuovo OutType ---------------------------
                        break;
                    case 8:     //Temperature in degrees Centigrade
                        mr.PhysicalQuantity = OutType.T;
                        mr.Value += 273.15;    //-->°K
                        break;
                    case 9:     //Temperature in degrees Kelvin
                        mr.PhysicalQuantity = OutType.T;
                        break;
                    case 10:    //Temperature in degrees Fahrenheit
                        mr.PhysicalQuantity = OutType.T;
                        mr.Value = (mr.Value - 32) * 5 / 9 + 273.15;    //-->°K
                        break;
                    case 11:    //Temperature in degrees Rankine
                        mr.PhysicalQuantity = OutType.T;
                        mr.Value = (mr.Value - 459.67 - 32) * 5 / 9 + 273.15;    //-->°K
                        break;
                    case 12:    //Electrical Voltage in Volts
                        mr.PhysicalQuantity = OutType.T;  //TODO da creare il nuovo OutType ---------------------------
                        break;
                    case 13:    //Electrical Current in Amps
                        mr.PhysicalQuantity = OutType.Current;
                        break;
                    default:
                        throw new FormatException("Unknown unit for measure");
                }
                return true;
            }
            public override bool EstraiDati(IStrategyResult sr, TimeZoneHelper tzh)
            {
                mr.Timestamp = tzh.ConvertDeviceToRemoteTime(mr.Timestamp);
                sr.Readings.Add(mr);
                LoggerManager.Debug("ID {0} - Instant value on ODT#{1}: {2}", sr.IDTLT, odt, mr);
                return true;
            }
        }

        public class SinglePrecisionLog : Protocol_Object
        {
            public List<MeasureDescriptor> Logs;
            DateTime last_known;
            public DateTime LastKnown
            {
                get
                {
                    return last_known;
                }
                set
                {
                    last_known = oldest_sample + TimeSpan.FromSeconds((int)((value - oldest_sample).TotalSeconds / period.TotalSeconds) * (int)period.TotalSeconds);
                    int i = indexAt(value);
                    if (i >= available_records)
                    {
                        i = available_records;
                        last_known = oldest_sample;
                    }
                    //i--; //Dopo il decremento è l'indice del campione mancante più vecchio
                    LoggerManager.Debug("Oldest known value Index {0}", i);
                    if (i >= 192)
                    {
                        base.address = addressAt(i - 192);
                        base.len = 192;
                        LoggerManager.Debug("Set to read from address {0} (since {1} to {2}) for {3} byte", base.address, timestampAt(i - 1), timestampAt(i - 192), base.len);
                    }
                    else if (i > 0)
                    {
                        base.address = addressAt(0);
                        base.len = (byte)(i);
                        LoggerManager.Debug("Set to read from address {0} (since {1} to {2}) for {3} byte", base.address, timestampAt(i - 1), timestampAt(0), base.len);
                    }
                    else
                        LoggerManager.Debug("Don't read any more!");
                }
            }

            public double full_scale;
            public TimeSpan period;
            public OutType entity;
            public int log_size;
            public DateTime oldest_sample;
            public Func<double, double> converter;
            int available_records { get { return log_size - 32 - 6; } }
            ushort addressAt(int index) { return (ushort)(index + 32); }
            DateTime timestampAt(int index) { return oldest_sample + new TimeSpan((available_records - index - 1) * period.Ticks); }
            int indexAt(DateTime timestamp)
            {
                return available_records - (int)((timestamp - oldest_sample).Ticks / period.Ticks) - 1;
            }

            public SinglePrecisionLog(byte odt) : base(odt, 4, 28)
            {
                Logs = new List<MeasureDescriptor>();
                last_known = DateTime.MinValue;
            }

            public override bool Read(byte[] buffer)
            {
                if (buffer.Length != base.len)
                    return false;
                if (address == 4)
                {
                    period = TimeSpan.FromMilliseconds((buffer[0] * 256 + buffer[1]) * 100);
                    full_scale = MinifloatHelper.Float3.FromByteArray(buffer, 2);
                    entity = MapEntityForLog(buffer[5]);
                    converter = MapConverterForLog(buffer[5]);
                    log_size = (buffer[6] * 256 + buffer[7]);
                }
                else
                {
                    LoggerManager.Debug("Read from address {0} (since {1} to {2}) for {3} byte", base.address, timestampAt(base.address - 32 + base.len - 1), timestampAt(base.address - 32), base.len);
                    for (int i = base.len - 1; i >= 0; i--)
                    {
                        last_known += period;
                        MeasureDescriptor x = new MeasureDescriptor();
                        x.Grandezza = this.entity;
                        x.Fascia = 0;
                        x.Timestamp_R = last_known;
                        if (buffer[i] == 255)
                        {
                            x.Check = ValidityCheck.Null;
                            x.Valore = 0;
                        }
                        else
                        {
                            x.Check = ValidityCheck.Ok;
                            x.Valore = converter(buffer[i] * full_scale / 254);
                        }
                        Logs.Add(x);
                    }
                    if (base.address >= 192 + 32)
                    {
                        base.address -= 192;
                        base.len = 192;
                    }
                    else if (base.address > 32)
                    {
                        base.len = (byte)(base.address - 32);
                        base.address = 32;
                    }
                    //LoggerManager.Debug("Ready for new read from address {0} (since {1} to {2}) for {3} byte", base.address, timestampAt(base.address - 32 + base.len - 1),  timestampAt(base.address - 32), base.len);
                }
                return true;
            }

            public override bool EstraiDati(IStrategyResult sr, TimeZoneHelper tzh)
            {
                if (Logs.Count <= 0)
                    return false;

                //Nuova Gestione SingleSample

                //Con la rimozione della CTV non devo mandare ad MDM i campioni con OutType non gestiti
                //Dunque prima li filtro, poi li aggiungo. Filtrandoli li elimino anche dalla lista, in quanto non utili.
                List<MeasureDescriptor> InvalidForSS = Logs.Where(md => !DataHelper.IsAValidSingleSampleOutType(md.Grandezza)).ToList();

                //Rimuovo i campioni letti che non verrebbero mandati ad MDM perchè non interessanti (Valori minimi e massimi)
                if (InvalidForSS.Any())
                {
                    string otString = string.Join(";", InvalidForSS.Select(md => md.Grandezza).Distinct());
                    LoggerManager.Info($"ID {sr.IDTLT} - {InvalidForSS.Count} Samples will not be sent to MDM because of an invalid OutType {otString}");
                    Logs = Logs.Except(InvalidForSS).ToList();
                }

                //Aggiungo i SingleSample da inviare a MDM alla IStrategyResult
                LoggerManager.Debug($"ID {sr.IDTLT} - Adding {Logs.Count} SingleSample");
                sr.SamplesList.AddRange(Logs.Select(t => new SingleSample
                {
                    TimeStamp = t.Timestamp_R,
                    Value = t.Valore,
                    PhysicalQuantity = DataHelper.GetOutTypeForSingleSample(t.Grandezza)
                }));

                return true;
            }

            private OutType MapEntityForLog(byte b)
            {
                switch (b)
                {
                    case 0:
                    case 1:
                        return OutType.P;
                    case 2:
                    case 4:
                        return OutType.Qb;
                    case 3:
                    case 5:
                        return OutType.Qm;
                    case 6:
                    case 7:
                        return OutType.None;    //Velocità del gas
                    case 8:
                    case 9:
                    case 10:
                    case 11:
                        return OutType.T;
                    case 12:
                        return OutType.Voltage;
                    case 13:
                        return OutType.Current;
                    default:
                        throw new FormatException("Unknow logged entity");
                }
            }
            private Func<double, double> MapConverterForLog(byte b)
            {
                switch (b)
                {
                    case 0:
                    case 1:
                    case 3:
                    case 5:
                    case 7:
                    case 9:
                    case 12:
                    case 13:
                        return (t => t);
                    case 2: //cubic feet per hour
                    case 4:
                        return (t => t * 0.02815711671124876812614388286639);
                    case 6:
                        return (t => t * 0.30478512648582749161840902163974);
                    case 8:
                        return (t => t - 273);
                    case 10:
                        return (t => (t + 459.67) * 5 / 9);
                    case 11:
                        return (t => t * 5 / 9);
                    default:
                        throw new FormatException("Unknow logged entity");
                }
            }
        }

        public class WordField : Protocol_Object
        {
            public UInt16 Value;
            public WordField(byte odt, ushort address) : base(odt, address, 2) { }
            public override bool Read(byte[] buffer)
            {
                Value = (UInt16)(buffer[0] + (buffer[1] << 8));
                return true;
            }
            public override byte[] Write()
            {
                byte[] buffer = new byte[2];
                buffer[0] = (byte)(Value >> 8);
                buffer[1] = (byte)Value;
                return buffer;
            }
            public override bool EstraiDati(IStrategyResult sr, TimeZoneHelper tzh)
            {
                return true;
            }
        }

        public class SinglePrecisionLogSize : WordField
        {
            public SinglePrecisionLogSize(byte odt) : base(odt, 10) { }
        }

        public class CompleteTimestamp : Protocol_Object
        {
            public DateTime Value;
            public CompleteTimestamp(byte odt, ushort address) : base(odt, address, 6) { }
            public override bool Read(byte[] buffer)
            {
                Value = new DateTime(buffer[0] + 2000, buffer[1], buffer[2], buffer[3], buffer[4], buffer[5]);
                return true;
            }
            public override bool EstraiDati(IStrategyResult sr, TimeZoneHelper tzh)
            {
                return true;
            }
        }
    }
}