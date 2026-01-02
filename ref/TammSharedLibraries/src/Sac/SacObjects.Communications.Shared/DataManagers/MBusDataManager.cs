using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class MBusDataManager : MeasureStorageDataManager
    {
        protected Dictionary<uint, Tuple<string, OutType>> ManufacturerSpecificTableDiz;
        protected Dictionary<string, MBusValueCode> ManufacturerSpecificAsciiTableDiz;
        protected Dictionary<int, MBusValueCode> ManufacturerCustomTableDiz;

        public MBusDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(OFG, Zona, null)
        {
            ManufacturerSpecificTableDiz = new Dictionary<uint, Tuple<string, OutType>>();
            ManufacturerSpecificAsciiTableDiz = new Dictionary<string, MBusValueCode>();
            ManufacturerCustomTableDiz = new Dictionary<int, MBusValueCode>();
        }

        #region Metodi richiesti dal BaseDataManager ma di cui, per ora, non c'è necessità

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            return;
        }

        #endregion

        public IEnumerable<MeterDiag> GetDiagnosticFromStatus(byte status)
        {
            return StringBitHelper.BitmappedFlagsToList(status, SpecificDiagnosticDescriptor);
        }

        protected virtual MeterDiag?[] SpecificDiagnosticDescriptor { get { return MBusStatusByte; } }

        private static readonly MeterDiag?[] MBusStatusByte = new MeterDiag?[]
        {
            null,
            null,
            MeterDiag.Low_battery,
            MeterDiag.Permanent_Error,
            MeterDiag.Temporary_Error,
            MeterDiag.Custom1,
            MeterDiag.Custom2,
            MeterDiag.Custom3
        };

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            if (dataPack is PushMessage pack)
            {
                List<MBusDataRecord> listMeterInfo = GetRecords(pack.Payload, sr.IDTLT);
                return (listMeterInfo.Count > 0) && ManageData(listMeterInfo, sr, pack.UtcTimestamp);
            }
            else
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Data is not a valid PushMessage");
                return false;
            }
        }

        List<MBusDataRecord> GetRecords(byte[] dataMessage, string idtlt)
        {
            List<MBusDataRecord> result = new List<MBusDataRecord>();
            int index = 0;
            while (index != -1 && index < dataMessage.Length)
            {
                MBusDataRecord mbMeterInfo = MBusDataRecord.ExtractRecord(dataMessage, ref index);
                if (mbMeterInfo.Valid)
                    result.Add(mbMeterInfo);
                else
                    LoggerManager.Warn($"Id {idtlt} - Error extracting info: {mbMeterInfo.InfoReport}");
            }
            return result;
        }

        public virtual bool EstraiCompactDati(object dataPack, IStrategyResult sr)
        {
            throw new Exception("Come mai passo di qui?");
        }

        //Data Record Header
        public class Drh
        {
            public MBusDataInformationBlock DIB { get; set; }
            public MBusValueInformationBlock VIB { get; set; }
            public bool IsMeasure { get { return VIB.Out_Type != OutType.None; } }
            public double NumericValue
            {
                get
                {
                    try
                    {
                        double result = GetDoubleValue(DIB.DATA_FIELD);
                        return result * VIB.Kfactor;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return 0;
                    }
                }
            }
            public static double GetDoubleValue(object x)
            {
                double result = 0;
                if (x is int int0)
                    result = int0;
                else if (x is long int1)
                    result = int1;
                else if (x is double double0)
                    result = double0;
                return result;
            }
        }

        /// <summary>
        /// Gestione dati estratti
        /// </summary>
        /// <param name="listMeterInfo"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        protected bool ManageData(List<MBusDataRecord> listMeterInfo, IStrategyResult sr, DateTime dataRead)
        {
            // usare un metodo virtuale per la gestione degli custum.
            MBusDataRecord[] listaCustom = listMeterInfo.Where(t => t.DataType == MBusDataCodingType.Custom).ToArray();
            foreach (MBusDataRecord item in listaCustom)
            {
                CustomDecode(item, sr);
                listMeterInfo.Remove(item);
            }

            List<Drh> lista = listMeterInfo.Select(t => new Drh()
            {
                DIB = new MBusDataInformationBlock(t),
                VIB = new MBusValueInformationBlock(t, ManufacturerSpecificAsciiTableDiz, ManufacturerCustomTableDiz)
            }).ToList();


            //Estrazione Custom: ipotizzo che i dati custom possano essere riportati a DRH
            //CustomDataDecode(lista); Da controllare meglio

            //Timestamps
            Dictionary<int, DateTime> StoragesTimeStamps = ExtractStorageTimestamps(sr, dataRead, lista);

            DateTime MessageTimeStamp;
            if (StoragesTimeStamps.TryGetValue(0, out MessageTimeStamp))
                SetClockDispByPushDateTime(MessageTimeStamp, sr);

            //Diagnostics
            Drh[] Diagnostics = lista.Where(t => t.VIB.Out_Type == OutType.Diagnostica).ToArray();
            CheckDiagnosticValue(Diagnostics, sr);
            foreach (Drh item in Diagnostics)
                lista.Remove(item);    //Per ora rimuoviamo la diagnostica, poi dall'MDM ci diranno come gestirla

            //Stato Valvola
            Drh[] StateValve = lista.Where(t => t.VIB.Out_Type == OutType.StatoDispositivo).ToArray();
            if (StateValve.Length > 0)
            {
                StoreValveState(StateValve, sr);
                foreach (Drh item in StateValve)
                    lista.Remove(item);
            }
            //Gestione delle misure
            MbusProfile profile = null;
            foreach (Drh item in lista)
            {
                try
                {
                    if (item.IsMeasure)
                    {
                        if (item.VIB.Id == MBusOutType.CompactProfile)
                            StoreCompactProfile(sr.IDTLT, item, StoragesTimeStamps, lista, sr.CommunicationStartTime, false);
                        if (item.VIB.Id == MBusOutType.CompactProfileInverse)
                            StoreCompactProfile(sr.IDTLT, item, StoragesTimeStamps, lista, sr.CommunicationStartTime, true);
                        if (item.VIB.Id == MBusOutType.OutType)
                            StoreOutType(sr.IDTLT, item, StoragesTimeStamps, profile, sr.CommunicationStartTime);
                    }
                    else if (item.DIB.DATA_FIELD is string)
                    {
                        //StoreCustomSManufactureString(item, StoragesTimeStamps, sr);
                        StoreCustomSManufactureString(item, sr);
                    }
                    else
                    {
                        switch (item.VIB.Id)
                        {
                            case MBusOutType.ProfileCounter:
                                profile = new MbusProfile((int)item.DIB.DATA_FIELD);
                                break;
                            case MBusOutType.ProfilePeriod:
                                if (profile == null)
                                    profile = new MbusProfile(-1);    //La dimensione del profilo è opzionale (Pag 53 - Table F2 - 13757-3) 
                                profile.period = (int)item.VIB.Kfactor;
                                break;
                            //Scrivere qui eventuali versioni FW etc etc,
                            case MBusOutType.BatteryRemain:
                                double? batteryResidual = (item.NumericValue * 24);
                                sr.MeterInfo.BatteryDataLogger = batteryResidual;
                                LoggerManager.Debug($"Id {sr.IDTLT} - Battery Charge Remain: {batteryResidual}");
                                break;
                            case MBusOutType.RSSISignal:
                                ExtractRSSISignal(sr, item);
                                break;
                            case MBusOutType.Customer:
                                LoggerManager.Debug($"Id {sr.IDTLT} - Customer: {(int)item.NumericValue:X}");
                                break;
                            case MBusOutType.ErrorFlags:    //TODO La diagnostica per ora è gestita autonomamente poche righe sopra, da ripensare
                                LoggerManager.Debug($"Id {sr.IDTLT} - Diagnostic: {(int)item.NumericValue:X}");
                                break;
                            case MBusOutType.MFW:
                                StoreMetrologicalFirmwareVersion(sr, item.DIB.DATA_FIELD);
                                break;
                            case MBusOutType.NFW:
                                StoreNonMetrologicalFirmwareVersion(sr, item.DIB.DATA_FIELD);
                                break;
                            case MBusOutType.CustomUnstructured:
                                StoreCustomUnstructured(item, sr);
                                break;
                            default:
                                LoggerManager.Debug($"Id {sr.IDTLT} - Unhandled VIB.Id {item.VIB.Id}: {item.VIB.Description} {item.NumericValue}");
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - Bad MBusMeterInfo: {ex.Message}");
                }
            }
            return true;
        }

        public virtual Dictionary<int, DateTime> ExtractStorageTimestamps(IStrategyResult sr, DateTime dataRead, List<Drh> lista)
        {
            Dictionary<int, DateTime> StoragesTimeStamps = new Dictionary<int, DateTime>();
            Drh[] StoragesTS = lista.Where(t => t.VIB.Out_Type == OutType.Clock).ToArray();
            if (StoragesTS.Any())
            {
                foreach (Drh item in StoragesTS)
                {
                    if (!ExtractStorageDate(lista, StoragesTimeStamps, item))
                        sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                }
            }
            else
                StoragesTimeStamps[0] = dataRead;
            return StoragesTimeStamps;
        }

        protected virtual void ExtractRSSISignal(IStrategyResult sr, Drh item)
        {
            sr.MeterInfo.RadioSignal1 = item.NumericValue;
            LoggerManager.Debug($"Id {sr.IDTLT} - Last RSSI Signal: {item.NumericValue}");
        }

        protected virtual bool ExtractStorageDate(List<Drh> lista, Dictionary<int, DateTime> StoragesTimeStamps, Drh item)
        {
            DateTime? timestamp = DateTimeTypeConverter(item.DIB.DATA_FIELD, item.DIB.DataLenght);
            if (timestamp.HasValue)
            {
                timestamp = SetDateTimeRemoteValue(timestamp.Value);
                StoragesTimeStamps[item.DIB.STORAGE_NUMBER] = timestamp.Value;
            }
            lista.Remove(item);
            return true;
        }

        protected override void ReadingsAggregation(IStrategyResult sr)
        {
            try
            {
                ////Se ci sono curve di totalizzatori misurati inserisco le curve di consumi. Ipotesi: sono tutti di fascia 0 e sono consecutivi di un ora
                //MeasureDescriptor[] mds = MeasuresContainer.Where(t => t.Grandezza == OutType.Tot_Vm_h || t.Grandezza == OutType.Tot_Vm_g).OrderBy(t => t.Timestamp_R).ToArray();

                //for (int i = 1; i < mds.Length; i++)
                //{
                //    if (mds[i].Timestamp_R - mds[i - 1].Timestamp_R == TimeSpan.FromHours(1))
                //        MeasuresContainer.Add(new MeasureDescriptor() { Check = ValidityCheck.Ok, Grandezza = OutType.Qm_1h, Timestamp_R = mds[i].Timestamp_R, Valore = mds[i].Valore - mds[i - 1].Valore });
                //    // Da aggiungere l'ultimo valore a mano che dovrebbe esere il valore base nella curva dei totalizzatori. Se ne parla con Simone.
                //}
                base.ReadingsAggregation(sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Error on Readings Aggregations: {ex.Message}");
            }
        }

        static void StoreValveState(Drh[] StateValve, IStrategyResult sr)
        {
            sr.CurrentDeviceConfiguration.ValveStatus = new ValveStatusGroup
            {
                controlState = (ControlState)((uint)StateValve.Where(t => t.VIB.Id == MBusOutType.ControlState).Select(s => s.NumericValue).FirstOrDefault()),
                valveStatus = (((uint)StateValve.Where(t => t.VIB.Id == MBusOutType.OutputState).Select(s => s.NumericValue).FirstOrDefault()) == 0) ? ValveStatus.DISCONNECTED : ValveStatus.CONNECTED
            };
        }

        static bool IsDtFullHour(DateTime dt)   //Tollero un secondo in più o in meno
        {
            double x = dt.TimeOfDay.TotalHours - Math.Truncate(dt.TimeOfDay.TotalHours);
            return x < 0.0003 || x > 0.9997;
        }
        static bool IsDtFullDay(DateTime dt)
        {
            return dt.TimeOfDay < TimeSpan.FromSeconds(1) || dt.TimeOfDay > TimeSpan.FromSeconds(86399);
        }

        #region Store Compact Profiles

        protected virtual void StoreCompactProfile(string idtlt, Drh drh, Dictionary<int, DateTime> StoragesTimeStamps, List<Drh> lista, DateTime communicationTimestamp, bool reverse = false)
        {
            byte[] buffer = StringByteHelper.StringToByteArray(drh.DIB.DATA_FIELD.ToString());
            byte SpacingControl = buffer[0];
            IncrementMode Mode = (IncrementMode)(SpacingControl >> 6);
            SpacingUnit Unit = GetSpacingUnit(SpacingControl);
            Tuple<string, MBusDataCodingType, int> difCode = MBusDataRecord.DIFCoding[SpacingControl & 0x0F];
            MBusDataRecord.MBusDataCode DataCode = new MBusDataRecord.MBusDataCode(difCode.Item2, difCode.Item3);

            byte SpacingValue = buffer[1];
            if (SpacingValue == 254)
            {
                switch (Unit)
                {
                    case SpacingUnit.minutes: SpacingValue = 6; break;
                    case SpacingUnit.hours: SpacingValue = 3; break;
                    case SpacingUnit.days: SpacingValue = 1; break;
                    default:
                        throw new Exception($"Invalid Spacing Unit {Unit}");
                }
                Unit = SpacingUnit.months;
            }
            else if (SpacingValue == 0)
            {
                throw new Exception("Array elements not handled yet");
            }

            //Determinare BaseTime (il timestamp con lo stesso Storage Number)
            DateTime base_time;
            if (!StoragesTimeStamps.TryGetValue(drh.DIB.STORAGE_NUMBER, out base_time))
                throw new Exception($"Id {idtlt} - No timestamp available for compact profile at Storage Number {drh.DIB.STORAGE_NUMBER}");

            //Determinare BaseValue
            Drh base_value = lista.FirstOrDefault(t => t.VIB.Out_Type == drh.VIB.Out_Type && t.DIB.STORAGE_NUMBER == drh.DIB.STORAGE_NUMBER);
            if (base_value is null)
                throw new Exception($"Id {idtlt} - No base_value available for compact profile of {drh.VIB.Out_Type} at {base_time}");

            //Estrazione array di valori (non ancora convertiti dal VIB.Kfactor per consentire l'eventuale successiva conversione di segno)
            List<double> steps = GetProfileValues(buffer.Skip(2).ToArray(), DataCode);

            //Costruzione array & store
            double last_value = base_value.NumericValue;
            DateTime timestamp = base_time;
            //DateTime Ora = DateTime.Now;
            foreach (double item in steps)
            {
                last_value = StepOn(last_value, item, Mode, DataCode, base_value.VIB.Kfactor, reverse);
                timestamp = StepOn(timestamp, Unit, SpacingValue, reverse);
                StoreMeasure(timestamp, drh.VIB.Out_Type, Math.Round(last_value, 3), ValidityCheck.Ok, drh.DIB.TARRIF, communicationTimestamp);
            }
        }

        protected virtual SpacingUnit GetSpacingUnit(byte SpacingControl)
        {
            return (SpacingUnit)(SpacingControl & 0x30 >> 4);
        }

        enum IncrementMode
        {
            Absolute,
            Increments,
            Decrements,
            Difference
        }
        protected enum SpacingUnit
        {
            seconds,
            minutes,
            hours,
            days,
            months
        }

        private static double StepOn(double x, double step, IncrementMode mode, MBusDataRecord.MBusDataCode code, double k, bool reverse)
        {
            switch (mode)
            {
                case IncrementMode.Absolute:
                    return step * k;
                case IncrementMode.Increments:
                    double tmpA = MakeUnsigned(step, code) * k;
                    return reverse ? x - tmpA : x + tmpA;
                case IncrementMode.Decrements:
                    double tmpB = MakeUnsigned(step, code) * k;
                    return (reverse) ? x + tmpB : x - tmpB;
                case IncrementMode.Difference:
                    double tmpC = step * k;
                    return (reverse) ? x - tmpC : x + tmpC;
            }
            throw new Exception("Bad Mode");
        }
        private static DateTime StepOn(DateTime x, SpacingUnit unit, int value, bool reverse)
        {
            if (reverse)
                value = -value;
            if (unit == SpacingUnit.months)
                return x.AddMonths(value);
            else if (unit == SpacingUnit.hours)
                return x.AddHours(value);
            else if (unit == SpacingUnit.days)
                return x.AddDays(value);
            else
                return x.AddSeconds(value);
        }
        //Se il numero in origin era negativo va preso il complemento a due realtivo al numero di byte su cui era espresso
        private static double MakeUnsigned(double x, MBusDataRecord.MBusDataCode DataCode)
        {
            if (DataCode.Type == MBusDataCodingType.Integer && x < 0)
            {
                return Math.Pow(2, DataCode.Lenght) - x;
            }
            return x;
        }

        private List<double> GetProfileValues(byte[] buffer, MBusDataRecord.MBusDataCode DataCode)
        {
            int size = DataCode.Lenght;
            List<double> result = new List<double>(size);
            int i = 0;
            var query = from s in buffer
                        let num = i++
                        group s by num / size into g
                        select g.ToArray();
            foreach (byte[] item in query)
            {
                object tmp = MBusDataInformationBlock.GetData(DataCode.Type, item);
                result.Add(Drh.GetDoubleValue(tmp));
            }
            return result;
        }

        #endregion

        #region Store misure

        private void StoreOutType(string idtlt, Drh drh, Dictionary<int, DateTime> StoragesTimeStamps, MbusProfile profile, DateTime communicationTimestamp)
        {
            OutType entity = CustomizeOutType(drh);
            if (entity != drh.VIB.Out_Type)
                LoggerManager.Debug($"Id {idtlt} - Phisical entity converted from {drh.VIB.Out_Type} to {entity}");

            if (!StoragesTimeStamps.TryGetValue(drh.DIB.STORAGE_NUMBER, out DateTime timestamp))
                timestamp = GetProfileTimeStamp(drh.DIB.STORAGE_NUMBER, StoragesTimeStamps, profile);
            if (timestamp > DateTime.MinValue)
            {
                MeasureToStore(idtlt, timestamp, entity, drh, ValidityCheck.Ok, communicationTimestamp);
            }
            else
                LoggerManager.Warn($"Id {idtlt} - No timestamp available for reading {entity} of value {drh.NumericValue}");
        }

        protected virtual void MeasureToStore(string idtlt, DateTime timestamp, OutType entity, Drh drh, ValidityCheck validity, DateTime communicationTimestamp)
        {
            StoreMeasure(timestamp, entity, Math.Round(drh.NumericValue, 4), validity, drh.DIB.TARRIF, communicationTimestamp);  //La fascia corrisponde alla tariff?
            LoggerManager.Debug($"Id {idtlt} - {timestamp} reading {entity} [{drh.VIB.Description}] of value: {drh.NumericValue}");
        }

        private static DateTime GetProfileTimeStamp(int StorageNumber, Dictionary<int, DateTime> StoragesTimeStamps, MbusProfile Profile)
        {
            try
            {
                int head = StoragesTimeStamps.Keys.Where(t => t > StorageNumber).Min(t => t);
                int delta = head - StorageNumber;
                if (Profile.period < 0)
                    return StoragesTimeStamps[head].AddMonths(-delta);
                else
                    return StoragesTimeStamps[head].AddSeconds(-delta * Profile.period);
            }
            catch (Exception ex)
            {
                LoggerManager.Warn("Exception reading profile timestamp: " + ex.Message);
                return DateTime.MinValue;
            }
        }

        #endregion

        #region Store Extra (virtuali)

        protected virtual void StoreMetrologicalFirmwareVersion(IStrategyResult sr, object DataField)
        {
            //Nel virtuale ipotizzo che sia una stringa ...
            sr.MeterInfo.VF = DataField.ToString();
            LoggerManager.Debug($"Id {sr.IDTLT} - Metrological firmware version: {sr.MeterInfo.VF}");
        }
        protected virtual void StoreNonMetrologicalFirmwareVersion(IStrategyResult sr, object DataField)
        {
            //Nel virtuale ipotizzo che sia una stringa ...
            sr.MeterInfo.VF = DataField.ToString();
            LoggerManager.Debug($"Id {sr.IDTLT} - Metrological firmware version: {sr.MeterInfo.VF}");
        }

        #endregion

        //Prestazioni migliorabili
        protected List<Drh> CustomDataDecode(List<Drh> elenco)
        {
            return elenco.SelectMany(t => CustomSpecificDataDecode(t)).ToList();
        }

        protected virtual void CustomDecode(MBusDataRecord datarecord, IStrategyResult sr)
        {
            LoggerManager.Warn("Unknown Manufactured Unstructured Data Record: " + LogHelper.HexFormat(datarecord.DataBlock));
        }

        protected virtual void StoreCustomSManufactureString(Drh DataRecordHeader, IStrategyResult sr)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - Unknown Custom Manufacturer Data Record: " + DataRecordHeader.DIB.DATA_FIELD);
        }

        protected List<Drh> CustomSpecificDataDecode(Drh datarecord)
        {
            if (datarecord.VIB.Description == "Custom")
                return ManufacturedSpecificDataDecode(datarecord);
            else
                return new List<Drh>() { datarecord };
        }

        protected virtual List<Drh> ManufacturedSpecificDataDecode(Drh datarecord)
        {
            LoggerManager.Warn("Unknown Manufactured Unstructured Data Record: " + LogHelper.HexFormat((byte[])datarecord.DIB.DATA_FIELD));
            return new List<Drh>();
        }

        protected virtual void StoreCustomUnstructured(Drh datarecord, IStrategyResult sr)
        {
            LoggerManager.Warn("Unknown Manufactured Unstructured Data Record: " + LogHelper.HexFormat((byte[])datarecord.DIB.DATA_FIELD));
        }

        /// <summary>
        /// Estrae un timestamp utilizzando la lunghezza dell'array di byte per stabilire il Tipo
        /// </summary>
        /// <param name="x"></param>
        /// <param name="DataLenght"></param>
        /// <returns></returns>
        protected DateTime? DateTimeTypeConverter(object x, int DataLenght)
        {
            byte[] buffer;
            switch (DataLenght)
            {
                case 2:         //Conversione di tipo G
                    buffer = BitConverter.GetBytes((int)x);
                    return MBusHelper.DecodeMBusDate(buffer[0], buffer[1]);
                case 3:         //Conversione di tipo J - BOZZA - (sarebbe più corretto un TimeSpan e non sono previsti i casi invalidi)
                    buffer = BitConverter.GetBytes((int)x);
                    return new DateTime(2001, 1, 1, buffer[2] & 31, buffer[1] & 63, buffer[0] & 63);
                case 4:         //Conversione di tipo F
                    buffer = BitConverter.GetBytes((int)x);
                    return MBusHelper.DecodeDateTimeTypeF(buffer, 0);
                case 6:         //Conversione di tipo I
                    buffer = BitConverter.GetBytes((long)x);
                    byte[] tmp = buffer.Take(6).ToArray();
                    Array.Reverse(tmp);
                    return MBusHelper.DecodeDateTimeTypeI(tmp, 0);
                default:        //Conversione di tipo M - DA FARE
                    throw new Exception("Not implemented yet");
            }
        }

        public virtual void SetClockDispByPushDateTime(DateTime message_time, IStrategyResult sr)
        {
            try
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Added Push Data Time: {message_time}UTC ");
                sr.MeterInfo.ClockDisplacement = (message_time - BaseTime.ConvertRemoteToUTC(sr.CommunicationStartTime)).TotalSeconds;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Push DataTime: {ex.Message} ");
            }
        }

        protected virtual OutType CustomizeOutType(Drh item)
        {
            return item.VIB.Out_Type;
        }

        protected virtual DateTime SetDateTimeRemoteValue(DateTime timestamp)
        {
            return timestamp;
        }


        //protected virtual void ExtractAndStoreLVarInfo(Drh drh, DateTime timestamp, string idtlt)
        //{
        //    LoggerManager.Debug("Not Implemented for this meter");
        //}

        //protected virtual void ExtractAndStoreSpecialInfo(byte[] dataBlock, IStrategyResult sr)
        //{
        //    LoggerManager.Info("Not Implemented for this meter");
        //}

        protected virtual bool CheckDiagnosticValue(Drh[] meterDiagDiagnostic, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Check Diagnostic Not Implemented Yet");
            return true;
        }

        public enum ApplicationErrors
        {
            NoError = 0,
            ApplicationBusy = 1,
            AnyApplicationError = 2,
            Alarm = 3,
        }

        class MbusProfile
        {
            public int period; //Numero di secondi in un intervallo (-1 indica un mese)
            public int counter;
            public int size;
            public double base_value;
            public DateTime base_time;

            public MbusProfile(int size)
            {
                this.size = size;
                base_value = 0;
                counter = 0;
                period = 0;
                base_time = DateTime.MinValue;
            }
        }
    }
}