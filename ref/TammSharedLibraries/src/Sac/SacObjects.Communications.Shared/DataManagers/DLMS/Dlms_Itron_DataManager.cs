using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_Itron_DataManager : Dlms_DataManager
    {

        protected readonly static DlmsProfileElement ItronBilling_ProfileElement = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None, DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None, DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.Tot_Vm_pf,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f1,      OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f2,      OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f3,      OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vb_pf,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vme_pf,       OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Ve_f1,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Ve_f2,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Ve_f3,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned)
                });
        protected readonly static DlmsProfileElement ItronDay_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.Vm_g,             OutType.Vm_g,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vm,
                    new CapturedEntityDescriptor(OutType.Vb_g,             OutType.Vb_g,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vb,
                    new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,  DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tot_Vb,
                    new CapturedEntityDescriptor(OutType.Tot_Vm_g,         OutType.Tot_Vm_g,  DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tot_Vm (con italgas),
                    new CapturedEntityDescriptor(OutType.Tot_VmeF1_g,      OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tot_VmAl_F1,
                    new CapturedEntityDescriptor(OutType.Tot_VmeF2_g,      OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tot_VmAl_F2,
                    new CapturedEntityDescriptor(OutType.Tot_VmeF3_g,      OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tot_VmAl_F3,
                    new CapturedEntityDescriptor(OutType.Qbc_max_g,        OutType.Qbc_max_g, DlmsDataType.Float32),               // DlmsParameter.QbMax,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.QbMax_hour
                });
        static DlmsProfileElement ItronHour_ProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.Qb_h,             OutType.Qb_h,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vb,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tariff,
                    new CapturedEntityDescriptor(OutType.Qm_1h,            OutType.Qm_1h,     DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vm,
                    new CapturedEntityDescriptor(OutType.P_h,              OutType.P_h,       DlmsDataType.Float32),               // DlmsParameter.P,
                    new CapturedEntityDescriptor(OutType.T_h,              OutType.T_h,       DlmsDataType.Float32, KelvinUnitConverter),  // DlmsParameter.T
                });

        public Dlms_Itron_DataManager()
            : base()
        {
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.standard);
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Met, LogSource.metrological);

            //ActualDBases.Add(ItronBilling_ProfileElement);
            ActualDBases.Add(ItronDay_ProfileElement);
            ActualDBases.Add(ItronHour_ProfileElement);
        }

        ///// <summary>
        ///// Nel giorno della doppia ora occorre incrementare lo slot per gli orari dopo lo shift
        ///// Mentre il primo campione del regime DST deve essere arretrato di un periodo
        ///// </summary>
        ///// <param name="Timestamp">Istante della misura</param>
        ///// <param name="bDayWithDST">Indicazione se la curva (il giorno) è in regime DST</param>
        ///// <param name="periodo">Periodo di campionamento</param>
        ///// <returns>Indicazione del numero di slot di cui shiftare rispetto alla normalità</returns>
        ///// <remarks>
        ///// Itron CIG invia una registrazione con timestamp delle 2.00 ed i valori adeguati, manda quindi
        ///// una registrazione con timestamp delle 3.00 con i valori tutti a 0: questi campioni non devono essere inseriti nella trace
        ///// </remarks>
        //protected override int FixForDST(DateTime Timestamp, bool bDayWithDST, TimeSpan periodo)
        //{
        //    if (BaseTime.dtFirstDSTShift == Timestamp)
        //        return -9999;                       //Valore fuori range che fa fallire l'inserimento nella trace
        //    return base.FixForDST(Timestamp, bDayWithDST, periodo);
        //}

        protected override void ConvertMeasuresToReadings(string sHeaderLog, IEnumerable<MeasureDescriptor> readings, List<MeterReading> lmr)
        {
            IEnumerable<MeasureDescriptor> AggregatedList = AggregateTotalsByBand(readings);
            base.ConvertMeasuresToReadings(sHeaderLog, AggregatedList, lmr);
        }

        protected virtual IEnumerable<MeasureDescriptor> AggregateTotalsByBand(IEnumerable<MeasureDescriptor> readings)
        {
            List<MeasureDescriptor> VtotAl;
            List<MeasureDescriptor> VtotAlFas;
            //Somma dei Totalizzatori in errore per fascia per ricreare il Totalizzatore in errore
            VtotAl = new List<MeasureDescriptor>();
            VtotAlFas = readings.Where(t => t.Grandezza == OutType.Tot_VmeF1_g || t.Grandezza == OutType.Tot_VmeF2_g || t.Grandezza == OutType.Tot_VmeF3_g).ToList();
            foreach (var Totalizzatori in VtotAlFas.GroupBy(mr => mr.Timestamp_R))
            {
                MeasureDescriptor tot = new MeasureDescriptor() { Grandezza = OutType.Tot_Vme_g, Timestamp_R = Totalizzatori.Key, Check = ValidityCheck.Ok, Valore = 0 };
                foreach (MeasureDescriptor mr in Totalizzatori)
                {
                    tot.Valore += mr.Valore;
                    if (mr.Check != ValidityCheck.Ok)
                        tot.Check = mr.Check;
                }
                VtotAl.Add(tot);
            }
            return readings.Except(VtotAlFas).Concat(VtotAl);
        }

        /// <summary>
        /// Recupera i dati registrati al momento del diorno di inizio DST
        /// </summary>
        /// <param name="dt_D">Timestamp del Device</param>
        /// <returns>Timestamp Remoto</returns>
        protected override DateTime TimeConversionError(DateTime dt_D)
        {
            //Se la data è inesistente è il campione delle ore 2 con valori validi (informazione mal gestita de ITRON CIG)
            if (!BaseTime.Device.IsInvalidTime(dt_D))
                return DateTime.MinValue;
            dt_D += TimeSpan.FromHours(1);
            DateTime dt_R = BaseTime.ConvertDeviceToRemoteTime(dt_D);
            return dt_R - TimeSpan.FromHours(1);
        }


        #region OBJECTVALUES ====================================================================================================

        //Conventionalhourgasday
        protected override bool Store_ConventionalGasDayStart(IStrategyResult sr, object oResult)
        {
            //Verifica esistenza oggetti ed eventuale loro creazione
            //if (sr.CurrentDeviceConfiguration == null)
            //    sr.CurrentDeviceConfiguration = new DeviceConfiguration();
            sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = (byte)oResult;
            LoggerManager.Debug("ID {0} - Got start of conventional gas day: {1}", sr.IDTLT, sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour);
            return true;
        }

        //Itron CIG non usa questo OBIS ma sia Compact che Gallus sì quindi lo metto qui a comune con le due sottoclassi
        protected override bool Store_CCbatteryremain(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            UInt16 retValUShort = (UInt16)oResult;
            //sr.MeterInfo.BatteryCharge2 = (double)retValUShort * 5.0 * 365.0 * 24.0 / 10000.0; //Ipotesi che al 100% duri 5 anni
            sr.MeterInfo.BatteryModem = (double)retValUShort * 5.0 * 365.0 * 24.0 / 10000.0; //Ipotesi che al 100% duri 5 anni
            LoggerManager.Debug("ID {0} - Got converter battery estimated residual time: {1} hours", sr.IDTLT, sr.MeterInfo.BatteryModem);
            return true;
        }

        protected override bool Store_AirVolumicMass(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            VolumeConversion.AIRDENSITY = (Single)oResult;
            LoggerManager.Debug("ID {0} - Got air density: {1}", sr.IDTLT, VolumeConversion.AIRDENSITY);
            return true;
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        protected override bool Store_Diagnostic_shortformat(IStrategyResult sr, object oResult)
        {
            byte result = (oResult as byte[])[0];
            sr.InternalInfo.DiagnosticaRidotta = result;
            LoggerManager.Debug("ID {0} - Current diagnostic word states: {1:X4}", sr.IDTLT, sr.InternalInfo.DiagnosticaRidotta);
            return true;
        }

        #endregion


        #region Trace validation ================================================================================================
        [Flags]
        private enum Status0 : byte
        {
            Generic_severe_condition            = 1,
            Volume_conversion_algorithm_failure = 2,
            Clock_synchronization_failure       = 4,
            Fraud_condition                     = 8,
            Mode1                               = 0x10,
            Mode2                               = 0x20,
            ReservedBit6                        = 0x40,
            ReservedBit7                        = 0x80,
        }

        [Flags]
        private enum Status1 : byte
        {
            Metrological_event_register_full      = 1,
            ReservedBit9                          = 2,
            Measure_out_of_physical_working_range = 4,
            Sensor_broken                         = 8,
            ReservedBit12                         = 0x10,
            ReservedBit13                         = 0x20,
            ReservedBit14                         = 0x30,
            ReservedBit15                         = 0x40,
        }

        protected virtual ValidityCheck CheckStatusForDbaseDay(byte[] status)
        {
            //Byte 0 -----------------------------------------------------------------------------------------------------------------------------
            byte byFailure = (byte)(Status0.Generic_severe_condition | Status0.Volume_conversion_algorithm_failure | Status0.Clock_synchronization_failure | Status0.Fraud_condition);
            if ((status[0] & byFailure) != 0)
            {
                return ValidityCheck.Invalid;
            }
            //Byte 1 -----------------------------------------------------------------------------------------------------------------------------
            if ((status[1] & (byte)Status1.Sensor_broken) != 0)
            {
                return ValidityCheck.Invalid;
            }
            if ((status[1] & (byte)Status1.Measure_out_of_physical_working_range) != 0)
            {
                //return ValidityCheck.OutOfRange;
            }
            return ValidityCheck.Ok;
        }

        protected ValidityCheck CheckStatusForDbaseHour(byte status)
        {
            byte byFailure = (byte)(Status0.Generic_severe_condition | Status0.Volume_conversion_algorithm_failure | Status0.Clock_synchronization_failure | Status0.Fraud_condition);
            if ((status & byFailure) != 0)
            {
                return ValidityCheck.Invalid;
            }
            return ValidityCheck.Ok;
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            switch (obisId)
            {
                case DlmsObjectId.Dbase_Billing:
                    return ValidityCheck.Ok;
                case DlmsObjectId.Dbase_Day:
                    return CheckStatusForDbaseDay(status);
                case DlmsObjectId.Dbase_Hour:
                    return CheckStatusForDbaseHour(status[0]);
            }
            return base.CheckRecordValidity(obisId, status);
        }


        #endregion

        #region Ridefinizione classi per Log Eventi specifico Itron ==================================================================

        protected class EventLog_BaseItron : EventLog
        {
            //public DateTime DateTime { get; set; }    Definiti nel base
            //public byte IdEvent { get; set; }
            public byte[] Status { get; set; }
            public ushort User { get; set; }
        }


        protected class EventLog_Itron : EventLog_BaseItron
        {
            ////public DateTime DateTime { get; set; }    Definiti nel base
            ////public byte IdEvent { get; set; }
            //public byte[] Status { get; set; }
            //public ushort User { get; set; }
            public uint Tot_Vb { get; set; }
            public string ObisCode { get; set; }
            public string OldValue { get; set; }
            public string NewValue { get; set; }
        }

        #endregion

        #region Event Log =======================================================================================================

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            EventLog_Itron eventLog = new EventLog_Itron();
            try
            {
                XmlNodeList xmlElementsList = nodeStructure.SelectNodes("*");

                eventLog.DateTime = CosemOctetStringToDateTime(xmlElementsList[0].Attributes[0].Value);
                eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                eventLog.Status = CosemBitStringToBytes_LittleEndian(xmlElementsList[1].Attributes[0].Value);
                eventLog.IdEvent = CosemHexStringToUshort(xmlElementsList[2].Attributes[0].Value);
                eventLog.User = CosemHexStringToUshort(xmlElementsList[3].Attributes[0].Value);
                eventLog.Tot_Vb = CosemHexStringToUint(xmlElementsList[4].Attributes[0].Value);

                //eventLog.DateTime = CosemOctetStringToDateTime(nodeStructure.SelectSingleNode("OctetString/@Value").Value);
                //eventLog.Status = CosemBitStringToBytes(nodeStructure.SelectSingleNode("BitString/@Value").Value);
                //eventLog.IdEvent = (byte)CosemHexStringToUint(nodeStructure.SelectSingleNode("Unsigned/@Value").Value);
                //eventLog.User = (ushort)CosemHexStringToUint(nodeStructure.SelectSingleNode("LongUnsigned/@Value").Value);
                //eventLog.Tot_Vb = CosemHexStringToUint(nodeStructure.SelectSingleNode("DoubleLongUnsigned/@Value").Value);

                if (xmlElementsList.Count > 5)
                    if (xmlElementsList[5].Name != "NullData")
                    {
                        eventLog.ObisCode = xmlElementsList[5].ChildNodes[0].Attributes[0].Value;
                        if (xmlElementsList[5].ChildNodes.Count >= 3)
                        {
                            eventLog.OldValue = string.Format("({0}){1}", xmlElementsList[5].ChildNodes[1].Name, xmlElementsList[5].ChildNodes[1].Attributes[0].Value);
                            eventLog.NewValue = string.Format("({0}){1}", xmlElementsList[5].ChildNodes[2].Name, xmlElementsList[5].ChildNodes[2].Attributes[0].Value);
                        }
                    }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error while extracting event logs: {0}", ex.Message, ex);
                return null;
            }
            return eventLog;
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = new MeterEvent();
            EventLog_Itron specificEvent = (EventLog_Itron)eventLog;

            //meterEvent.ProgressivoEvento = 0;
            meterEvent.DataEvento = eventLog.DateTime;
            meterEvent.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(eventLog.DateTime);
            meterEvent.HexEvento = eventLog.IdEvent.ToString("X2", CultureInfo.InvariantCulture);
            meterEvent.InfoAggiuntive1 = "Tot_Vb = " + specificEvent.Tot_Vb.ToString();
            meterEvent.InfoAggiuntive2 = string.Format("User={0}", specificEvent.User);
            meterEvent.SourceQueue = (int)logSrc;
            var EventDescriptor = CorusDescription(eventLog.IdEvent);
            //if (logSrc == (int)LogSource.standard)    //Gli eventi hanno (quasi) tutti Id diverso, a prescindere dalla Source

            meterEvent.Descrizione = EventDescriptor.description;
            meterEvent.InizioFine = EventDescriptor.fase;
            meterEvent.GlobalID = EventDescriptor.globalID;
         
            if (eventLog.IdEvent == 15 || eventLog.IdEvent == 16)
                meterEvent.Descrizione = $"{meterEvent.Descrizione} in {specificEvent.ObisCode}: from {specificEvent.OldValue} to {specificEvent.NewValue}";   

            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return false;
            lme.Add(meterEvent);
            return true;
        }

        #endregion
        //protected void CheckValidMeterInfo(MeterInfo mi)
        //{
        //    //Se la versione firmware non è completa in tutte le sue parti meglio cancellarla
        //    if (mi != null && mi.VF != null && mi.VF.Contains("--"))
        //        mi.VF = null;
        //}


        protected EgId.EInfoBase CorusDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.CorusDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }
    }
}
