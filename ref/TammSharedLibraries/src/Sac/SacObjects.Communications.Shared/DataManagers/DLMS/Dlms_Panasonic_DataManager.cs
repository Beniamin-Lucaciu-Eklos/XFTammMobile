using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_Panasonic_DataManager : Dlms_UNITSpm1_DataManager
    {
        #region Profili

        static DlmsProfileElement PanasonicDay_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,  DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter), //Tot_Vbe_g finchè non capiamo come si differenza da Tot_Vme_g, non si usa (al suo posto Tot_Vme_g)
                });

        #endregion

        private readonly object packetLock;

        public Dlms_Panasonic_DataManager(TimeSpan ofg, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofg, remoteZoneCode, deviceZoneCode)
        {
            packetLock = new object();

            MeterDiag?[] PanasonicDiagConverter = new MeterDiag?[] {
                null,
                null,
                null,
                null,
                null,
                MeterDiag.Portata_contatore_fuori_limite,   //Errore portata: rilevato overflow oppure flusso inverso
                null,
                null,
                null,
                MeterDiag.Low_battery,
                null,
                MeterDiag.Custom1, //DST attivo
                null,
                MeterDiag.Tampering,
                MeterDiag.Custom2,
                null,
            };

            ActualDBases = new DlmsDBasess();
            ActualDBases.Add(PanasonicDay_ProfileElement);

            //ActualLogSources.Insert(DlmsObjectId.EventLog2, LogSource.standard); //7.0.99.98.1.255
            //ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.metrological); //7.0.99.98.0.255
            //ActualLogSources.Insert(DlmsObjectId.EventLog4, LogSource.metrological_alarm); //7.0.99.98.3.255 

            ActualLogSources.Clear();
            //ActualLogSources.Insert(DlmsObjectId.EventLog2, DlmsObjectId.MetrologicalEventCounter, LogSource.metrological);
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, DlmsObjectId.EventCounter, LogSource.standard);

            SetDiagConverter(PanasonicDiagConverter);
        }

        //Quando si utilizzerà il Wrapper anche per altri apparati DLMS questo metodo potrebbe essere spostato nella 
        //classe Dlms_UNITSpm1_DataManager
        public bool ExtractDataNotification(DlmsReceivedData dlmsReceivedData, PushMessage pushMessage, IStrategyResult sr)
        {
            if (dlmsReceivedData == null)
            {
                //sr.CommunicationResult = MeterCommunicationResult.KO_SecurityError;
                return false;
            }

            object oPush = ExtractObjectValueFromReceivedData(dlmsReceivedData.dlmsValueAndType);
            if (oPush == null)
                return false;

            return ExtractPushedData(sr, pushMessage.UtcTimestamp.ToLocalTime(), oPush);
        }

        public bool ExtractEventNotification(DlmsReceivedData dlmsReceivedData, IStrategyResult sr)
        {
            UInt32 onlineCounter, offlineCounter;
            GetCounterFromNAKByteArray((byte[])dlmsReceivedData.dlmsValueAndType.value, out onlineCounter, out offlineCounter);
            sr.InternalInfo.localFrameCounter = onlineCounter;
            sr.InternalInfo.offlineFrameCounter = offlineCounter;
            return true;
        }

        //Quando si utilizzerà il Wrapper anche per altri apparati DLMS questo metodo potrebbe essere spostato nella 
        //classe Dlms_DataManager
        private object ExtractObjectValueFromReceivedData(DlmsValueAndType dlmsValueAndType)
        {
            switch (dlmsValueAndType.dlmsDataType)
            {
                case DlmsDataType.Bool:                //bool    
                    return (bool)dlmsValueAndType.value;
                case DlmsDataType.BitString:           //byte[]
                    return (byte[])dlmsValueAndType.value;
                case DlmsDataType.DoubleLong:          //Int32
                    return (int)dlmsValueAndType.value;
                case DlmsDataType.DoubleLongUnsigned:  //UInt32
                    return (uint)dlmsValueAndType.value;
                case DlmsDataType.OctetString:         //byte[]
                    return (byte[])dlmsValueAndType.value;
                case DlmsDataType.VisibleString:       //string
                    return (string)dlmsValueAndType.value;
                case DlmsDataType.Bcd:
                    throw new Exception("DLMS data type not implemented yet: BCD");
                case DlmsDataType.Integer:             //sbyte
                    return (sbyte)dlmsValueAndType.value;
                case DlmsDataType.Long:                //Int16
                    return (short)dlmsValueAndType.value;
                case DlmsDataType.Unsigned:            //byte
                    return (byte)dlmsValueAndType.value;
                case DlmsDataType.LongUnsigned:        //UInt16
                    return (ushort)dlmsValueAndType.value;
                case DlmsDataType.Long64:              //Int64
                    return (long)dlmsValueAndType.value;
                case DlmsDataType.Long64Unsigned:      //UInt64
                    return (ulong)dlmsValueAndType.value;
                case DlmsDataType.Enum:                //byte
                    return (byte)dlmsValueAndType.value;
                case DlmsDataType.Float32:             //Single
                    return (float)dlmsValueAndType.value;
                case DlmsDataType.Float64:             //Double
                    return (double)dlmsValueAndType.value;
                case DlmsDataType.DateTime:            //byte[12] meglio ritornare il vettore di byte anzichè un DateTime per dar modo di leggere i valori indefiniti (campi FF)
                    return (byte[])dlmsValueAndType.value;
                case DlmsDataType.Date:                //byte[8] meglio ritornare il vettore di byte anzichè un DateTime per dar modo di leggere i valori indefiniti (campi FF)
                    return (byte[])dlmsValueAndType.value;
                case DlmsDataType.Time:                //byte[4] meglio ritornare il vettore di byte anzichè un TimeSpan per dar modo di leggere i valori indefiniti (campi FF)
                    return (byte[])dlmsValueAndType.value;
                case DlmsDataType.Structure:
                case DlmsDataType.CompactArray:
                    //object[]
                    //int n = int.Parse(resultNode.Attributes["Qty"].Value, NumberStyles.HexNumber);
                    //object[] oResults = new object[n];
                    //int x = 0;
                    //foreach (XmlNode item in resultNode.ChildNodes)
                    //{
                    //    oResults[x++] = ObjectResultNode(item);
                    //}
                    //return oResults;
                    LoggerManager.Debug($"Extraction for data type {dlmsValueAndType.dlmsDataType} not implemeted yet");
                    throw new Exception($"DLMS data type not implemented yet: {dlmsValueAndType.dlmsDataType}");
                //break;
                case DlmsDataType.Array:
                    return (DlmsValueAndType[])dlmsValueAndType.value;

                default:
                    throw new Exception($"DLMS data type not implemented yet: {dlmsValueAndType.dlmsDataType}");
            }
            //return null;
        }

        #region estrazione profilo 

        public bool ExtractProfile(DlmsReceivedData dlmsReceivedData, DlmsProfileElement requestedProfileElement, IStrategyResult sr)
        {
            object oResult = ExtractObjectValueFromReceivedData(dlmsReceivedData.dlmsValueAndType);

            if (oResult == null)
                return false;

            bool stored = true;
            if (dlmsReceivedData.dlmsValueAndType.dlmsDataType == DlmsDataType.Array)
            {
                foreach (DlmsValueAndType dlmsValueAndType in (DlmsValueAndType[])oResult)
                {
                    stored = stored && extractProfileEntry(sr.IDTLT, dlmsValueAndType, requestedProfileElement);
                }
            }
            return stored;
        }

        private bool extractProfileEntry(string idtlt, DlmsValueAndType dlmsValueAndType, DlmsProfileElement profileElement)
        {
            //Qui dovrei trovarci una struct
            if (dlmsValueAndType.dlmsDataType != DlmsDataType.Structure)
            {
                LoggerManager.Warn($"ID {idtlt} Received data type: {dlmsValueAndType.dlmsDataType} expected {DlmsDataType.Structure}");
                return false;
            }

            //RIVEDERE!!
            //Potrebbero essere disponibili meno valori di quelli attesi: in tal caso i mancanti assumono validità NULL
            DlmsValueAndType[] fields = dlmsValueAndType.value as DlmsValueAndType[];
            if (fields.Length != profileElement.CapturedEntity.Length)
            {
                LoggerManager.Warn($"ID {idtlt} Found a structure with: {fields.Length} fields. Expected {profileElement.CapturedEntity.Length}");
                return false;
            }

            for (int i = 0; i < fields.Length; i++)
            {
                if (fields[i].dlmsDataType != profileElement.CapturedEntity[i].DataType)
                {
                    LoggerManager.Warn($"ID {idtlt} Data type mismatch for field {i}. Found {fields[i].dlmsDataType} fields. Expected {profileElement.CapturedEntity[i].DataType}");
                    return false;
                }
            }


            DateTime dtTimeStamp_R = ExtractRecordTimestamp(profileElement.CapturedEntity, fields);
            dtTimeStamp_R = FixTimeStamp(profileElement, dtTimeStamp_R);
            ValidityCheck vStato = ExtractRecordStatus(profileElement, fields);

            List<MeasureDescriptor> lTmp = AutoEstrazioneValori(profileElement.CapturedEntity, fields, dtTimeStamp_R, vStato);
            if (lTmp != null)
            {
                LoggerManager.Info($"ID {idtlt} {lTmp.Count} measures retrieved");
                AcquireMeasures(lTmp);
            }
            else
            {
                LoggerManager.Warn($"ID {idtlt} Failed data extraction");
                return false;
            }
            return true;
        }

        #endregion estrazione profilo 

        #region estrazione eventi
        public bool ExtractEvents(DlmsReceivedData dlmsReceivedData, IStrategyResult sr)
        {
            if (dlmsReceivedData.dlmsValueAndType.dlmsDataType != DlmsDataType.Array)
                return false;

            foreach (DlmsValueAndType dlmsValueAndType in (DlmsValueAndType[])dlmsReceivedData.dlmsValueAndType.value)
            {
                if (dlmsValueAndType.dlmsDataType == DlmsDataType.Structure)
                {
                    extractEventFromStruct(dlmsValueAndType, sr);
                }
            }
            return true;
        }

        private void extractEventFromStruct(DlmsValueAndType dlmsValueAndType, IStrategyResult sr)
        {
            //UnixTime        DoubleLongUnsigned
            //EventCounter    LongUnsigned  55
            //IdEvent         Unsigned 20 Forse è l'eventID?
            //Diag            LongUnsigned 18432 
            //Totalizer       DoubleLongUnsigned 220
            //PanasonicEventLog currEventLog = new PanasonicEventLog();
            //currEventLog.DateTime = CalendarHelper.unixTimeToDateTime((uint)((DlmsValueAndType[])dlmsValueAndType.value)[0].value); //c'è bisogno di convertire in orario Remoto?
            //currEventLog.EventCounter = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[1].value); 
            //currEventLog.IdEvent = (byte)(((DlmsValueAndType[])dlmsValueAndType.value)[2].value);
            //currEventLog.Diag = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[3].value);
            //currEventLog.Totalizer = (uint)(((DlmsValueAndType[])dlmsValueAndType.value)[4].value);

            UNITS_GdMEventLog currEventLog = new UNITS_GdMEventLog();
            currEventLog.DateTime = EpochLibrary.Unix.ToDateTime((uint)((DlmsValueAndType[])dlmsValueAndType.value)[0].value); //c'è bisogno di convertire in orario Remoto?
            currEventLog.Counter = (ushort)((DlmsValueAndType[])dlmsValueAndType.value)[1].value;
            currEventLog.IdEvent = (byte)((DlmsValueAndType[])dlmsValueAndType.value)[2].value;
            currEventLog.Diagnostic = (ushort)((DlmsValueAndType[])dlmsValueAndType.value)[3].value;
            currEventLog.TotVb = (uint)((DlmsValueAndType[])dlmsValueAndType.value)[4].value;
            //currEventLog.User = "Pana";

            if (sr.Events == null)
                sr.Events = new List<MeterEvent>();

            FillStrategyResultWithEvent(currEventLog, sr.Events, LogSource.metrological);
        }


        //protected class PanasonicEventLog : EventLog
        //{
        //    //public DateTime DateTime { get; set; }    Definiti nel base
        //    //public ushort IdEvent { get; set; }
        //    public ushort EventCounter { get; set; }
        //    public ushort Diag { get; set; }
        //    public uint Totalizer { get; set; }
        //}

        #endregion estrazione eventi



        public string PanasonicDateTimeToCosemString(DateTime dateTime)
        {
            ClockValue cv = new ClockValue();
            cv.When = dateTime;
            cv.IsLegal = dateTime.IsDaylightSavingTime();
            //cv.Gmt = NOT_SPECIFIED_GMT_DEVIATION;
            cv.Gmt = BaseTime.RemoteTMZ;
            return DateTimeToCosemString(cv);
        }

        public static DateTime CosemOctetStringToDateTime(byte[] cosemOctectString)
        {
            try
            {
                if (cosemOctectString.Length != 6)
                    throw new Exception($"Invalid lengt for dateTime byte array: Received {cosemOctectString.Length} expected 6");

                if (CalendarHelper.IsAValidDate(cosemOctectString[0], cosemOctectString[1], cosemOctectString[2], cosemOctectString[3], cosemOctectString[4], cosemOctectString[5]))
                {
                    return new DateTime(cosemOctectString[0], cosemOctectString[1], cosemOctectString[2], cosemOctectString[3], cosemOctectString[4], cosemOctectString[5]);
                }
            }
            catch (Exception ex)
            {
                // Gabriele: device sends events with strange date values (e.g. year 2050 or 65535)
                // bugfix to avoid error while parsing                
                LoggerManager.Error("Exception {0}", ex, ex.Message);
            }
            //LoggerManager.Warn("Conversion error in COSEM string '{0}' (DataType: DateTime)", cosemString);
            return DateTime.MaxValue;
        }

        protected override bool Store_Date_Time(IStrategyResult sr, object oResult)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Got remote Clock: {StringByteHelper.ByteArrayToString((byte[])oResult)}");
            return true;
        }

        #region estrazione record dei profili
        protected DateTime ExtractRecordTimestamp(CapturedEntityDescriptor[] capturedEntity, DlmsValueAndType[] fields)
        {
            int x = Array.FindIndex(capturedEntity, e => e.Grandezza == OutType.Clock);
            if (x < 0)
            {
                throw new Exception("Dbase senza TimeStamp!!!");
            }
            DateTime dt_R, dt_D;
            object oResult = ExtractObjectValueFromReceivedData(fields[x]);

            switch (fields[x].dlmsDataType)
            {
                case DlmsDataType.DateTime:
                case DlmsDataType.OctetString:
                    dt_D = (DateTime)oResult;
                    //LoggerManager.Error("Pre: {0}", dt_R);                    
                    dt_R = BaseTime.ConvertDeviceToRemoteTime(dt_D);
                    //LoggerManager.Error("Pos: {0}", dt_R);
                    break;
                case DlmsDataType.DoubleLongUnsigned:
                    dt_D = EpochLibrary.Unix.ToDateTime((uint)oResult);
                    dt_R = BaseTime.ConvertUTCToRemoteTime(dt_D);
                    break;
                default:
                    throw new Exception("Unknown type for date time");
            }
            if (dt_R == DateTime.MinValue)
                dt_R = TimeConversionError(dt_D);
            if (capturedEntity[x].UnityConverter != null)
                dt_R = new DateTime((long)capturedEntity[x].UnityConverter(dt_R.Ticks));
            return dt_R;
        }

        protected ValidityCheck ExtractRecordStatus(DlmsProfileElement elemento, DlmsValueAndType[] fields)
        {
            int xx = Array.FindIndex(elemento.CapturedEntity, e => e.Grandezza == OutType.StatoDispositivo);
            if (xx >= 0)
            {
                byte[] byData;
                try
                {
                    object oResult = ExtractObjectValueFromReceivedData(fields[xx]);
                    //switch (elemento.CapturedEntity[xx].DataType)
                    switch (fields[xx].dlmsDataType)
                    {
                        case DlmsDataType.BitString:
                            byData = (byte[])oResult;                                           //In Itron ed Elster EK280 è BITSTRING
                            break;
                        case DlmsDataType.DoubleLongUnsigned:
                            UInt32 u32Tmp = (uint)oResult;
                            byData = BitConverter.GetBytes(u32Tmp);                             //In Landis è DBL-LNG-UNS
                            break;
                        case DlmsDataType.Long64Unsigned:
                            UInt64 u64Tmp = (ushort)oResult;
                            byData = BitConverter.GetBytes(u64Tmp);                             //In Elster ThemisPlus
                            break;
                        case DlmsDataType.Unsigned:
                            byte u8Tmp = (byte)oResult;
                            byData = new byte[] { u8Tmp }; // BitConverter.GetBytes(u8Tmp);    //In Elster ThemisPlus
                            break;
                        case DlmsDataType.LongUnsigned:
                            UInt16 u16Tmp = (ushort)oResult;
                            byData = BitConverter.GetBytes(u16Tmp);                             //In UNI/TS
                            break;
                        default:
                            return ValidityCheck.Ok;
                    }
                    return CheckRecordValidity(elemento.Obis, byData);
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("Exception checking validity: {0}", ex, ex.Message);
                }
            }
            return ValidityCheck.Ok;
        }

        protected virtual List<MeasureDescriptor> AutoEstrazioneValori(CapturedEntityDescriptor[] elemento, DlmsValueAndType[] fields, DateTime dtTimeStamp_R, ValidityCheck vStato)
        {
            List<MeasureDescriptor> lResult = new List<MeasureDescriptor>();
            for (int i = 0; i < elemento.Length; ++i)
            {
                if (elemento[i].Grandezza == OutType.None)
                    continue;

                MeasureDescriptor lrTemp;
                lrTemp = (i >= fields.Length)  //Potrebbero essere disponibili meno valori di quelli attesi: in tal caso i mancanti assumono validità NULL
                    ? new MeasureDescriptor() { Timestamp_R = dtTimeStamp_R, Grandezza = elemento[i].Grandezza, Valore = 0, Check = ValidityCheck.Null, Fascia = elemento[i].Fascia }
                    : BuildMeasureDescriptor(elemento[i].Grandezza, fields[i], /*elemento[i].DataType,*/ dtTimeStamp_R, vStato, elemento[i].UnityConverter, elemento[i].Fascia);

                if (lrTemp != null)
                    lResult.Add(lrTemp);
            }
            return lResult;
        }

        protected MeasureDescriptor BuildMeasureDescriptor(OutType outType, DlmsValueAndType valueAndType, DateTime timeStamp, ValidityCheck vStato, UnityConverterDelegate UnityConverter, int fascia)
        {
            try
            {
                //Grandezze che non riportano valori
                if (outType == OutType.Clock ||
                    outType == OutType.StatoDispositivo ||
                    outType == OutType.None)
                    return null;
                MeasureDescriptor md = new MeasureDescriptor() { Timestamp_R = timeStamp, Grandezza = outType, Valore = 0, Check = vStato, Fascia = fascia };
                //Grandezze che rappresentano un tempo --------------------------------------------------------------------
                if (outType == OutType.ETimeStampMaxP_m ||
                        outType == OutType.ETimeStampMaxP_F1_m ||
                        outType == OutType.ETimeStampMaxP_F2_m ||
                        outType == OutType.ETimeStampMaxP_F3_m ||
                        outType == OutType.ETimeStampMaxP_F4_m ||
                        outType == OutType.ETimeStampMaxPexp_F1_m ||
                        outType == OutType.ETimeStampMaxPexp_F2_m ||
                        outType == OutType.ETimeStampMaxPexp_F3_m ||
                        outType == OutType.ETimeStampMaxPexp_F4_m ||
                        outType == OutType.Qmax_time)
                {
                    //Estrazione data e memorizzazione in double: si perde un po' di precisione ma sono valori inferiori al secondo
                    DateTime dt = CosemOctetStringToDateTime((byte[])valueAndType.value);
                    if (dt != DateTime.MaxValue)
                    {
                        md.Valore = UnityConverter?.Invoke(dt.Ticks) ?? dt.Ticks;
                    }
                    else
                    {
                        md.Valore = 0;
                        md.Check = ValidityCheck.Invalid;
                    }
                }
                else
                //Grandezze con valore numerico ---------------------------------------------------------------------------
                {
                    //Estrazione valore numerico perdo di precisione per valori con più di 52bit significativi

                    if (CosemNumericValueToDouble(valueAndType, out double dTemp))
                    {
                        if (double.IsNaN(dTemp))        //Condizione inserita il 13/01/14 per intercettare i NaN (in precedenza erano presi in considerazione solo nelle readings)
                        {
                            md.Valore = 0;
                            md.Check = ValidityCheck.Invalid;
                        }
                        else
                        {
                            md.Valore = UnityConverter?.Invoke(dTemp) ?? dTemp;
                        }
                    }
                    else
                    {
                        md.Valore = 0;
                        md.Check = ValidityCheck.Invalid;
                    }
                }
                return md;
            }
            catch (Exception ex)
            {
                LoggerManager.Warn("Exception extracting {0}: {1}", outType, ex.Message);
                return new MeasureDescriptor() { Timestamp_R = timeStamp, Grandezza = outType, Valore = 0, Check = ValidityCheck.Null }; //TODO (Simone) Meglio invalido?
            }
        }

        protected bool CosemNumericValueToDouble(DlmsValueAndType valueAndType, out double dValue)
        {
            dValue = double.MinValue;
            switch (valueAndType.dlmsDataType)
            {
                case DlmsDataType.DoubleLong:          //Int32
                    int ii = (int)valueAndType.value;
                    dValue = (double)ii;
                    return true;

                case DlmsDataType.DoubleLongUnsigned:  //UInt32
                    uint ui = (uint)valueAndType.value;
                    dValue = (double)ui;
                    return true;

                case DlmsDataType.Integer:             //sbyte
                    sbyte sb = (sbyte)valueAndType.value;
                    dValue = (double)sb;
                    return true;

                case DlmsDataType.Long:                //Int16
                    short s = (short)valueAndType.value;
                    dValue = (double)s;
                    return true;

                case DlmsDataType.Unsigned:            //byte
                    byte b = (byte)valueAndType.value;
                    dValue = (double)b;
                    return true;

                case DlmsDataType.LongUnsigned:        //UInt16
                    ushort us = (ushort)valueAndType.value;
                    dValue = (double)us;
                    return true;

                case DlmsDataType.Long64:              //Int64
                    long l = (long)valueAndType.value;
                    dValue = (double)l;
                    return true;

                case DlmsDataType.Long64Unsigned:      //UInt64
                    ulong ul = (ulong)valueAndType.value;
                    dValue = (double)ul;
                    return true;

                case DlmsDataType.Float32:             //Single
                    float f = (float)valueAndType.value;
                    dValue = (double)f;
                    return true;

                case DlmsDataType.Float64:             //Double
                    dValue = (double)valueAndType.value;
                    return true;

                default:
                    return false;
            }
            //return false;
        }

        #endregion estrazione record dei profili

        #region Post Process
        public virtual void postProcess(IStrategyResult sr)
        {
            ReadingsCleanUp(sr.IDTLT);
            ReadingsAggregation(sr);
            sr.Trace = sr.Trace.Distinct(new MeterTraceComparer()).ToList();
            sr.Readings = sr.Readings.Distinct(new MeterReadingComparer()).ToList();
        }
        #endregion Post Process
    }
}
