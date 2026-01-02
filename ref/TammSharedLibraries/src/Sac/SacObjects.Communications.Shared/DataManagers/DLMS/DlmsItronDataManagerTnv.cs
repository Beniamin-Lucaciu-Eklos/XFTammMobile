using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsItronDataManagerTnv : DlmsDataManagerTnv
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
                    new CapturedEntityDescriptor(OutType.T_h,              OutType.T_h,       DlmsDataType.Float32, 0, UnityConverterHelper.KelvinUnitConverter),  // DlmsParameter.T
                });

        private readonly MeterDiag[] ItronDiag = { MeterDiag.Allarme_generico, MeterDiag.Algoritmo_in_errore, MeterDiag.Disallineamento_clock, MeterDiag.Frode_Meccanica };

        public DlmsItronDataManagerTnv()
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
            LoggerManager.Debug($"ID {sr.IDTLT} - Got start of conventional gas day: {sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour}");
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
            LoggerManager.Debug($"ID {sr.IDTLT} - Got converter battery estimated residual time: {sr.MeterInfo.BatteryModem} hours");
            return true;
        }

        protected override bool Store_AirVolumicMass(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            VolumeConversion.AIRDENSITY = (Single)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got air density: {VolumeConversion.AIRDENSITY}");
            return true;
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        protected override bool Store_Diagnostic_shortformat(IStrategyResult sr, object oResult)
        {
            MeterDiag diag;
            sr.InternalInfo.DiagnosticaRidottaBia = (BitArray)oResult;
            for (int i = 0; i < sr.InternalInfo.DiagnosticaRidottaBia.Length; i++)
            {
                if ((sr.InternalInfo.DiagnosticaRidottaBia[i]) && (i < ItronDiag.Length))
                {
                    diag = ItronDiag[i];
                    if (!sr.DiagnosticInformation.Contains(diag))
                        sr.DiagnosticInformation.Add(diag);
                }
            }
            return true;
        }

        #endregion


        #region Trace validation ================================================================================================

        private enum StatusBitPosition : byte
        {
            Generic_severe_condition = 0,
            Volume_conversion_algorithm_failure = 1,
            Clock_synchronization_failure = 2,
            Fraud_condition = 3,
            Mode1 = 4,
            Mode2 = 5,
            ReservedBit6 = 6,
            ReservedBit7 = 7,
            Metrological_event_register_full = 8,
            ReservedBit9 = 9,
            Measure_out_of_physical_working_range = 10,
            Sensor_broken = 11,
            ReservedBit12 = 12,
            ReservedBit13 = 13,
            ReservedBit14 = 14,
            ReservedBit15 = 15,
        }


        protected virtual ValidityCheck CheckStatusForDbaseDay(BitArray status)
        {
            StatusBitPosition[] positionsInvalid = new StatusBitPosition[]
            {
                StatusBitPosition.Generic_severe_condition, StatusBitPosition.Volume_conversion_algorithm_failure,
                StatusBitPosition.Clock_synchronization_failure, StatusBitPosition.Fraud_condition, StatusBitPosition.Sensor_broken
            };

            for (int i = 0; i < status.Length; i++)
            {
                if (status[i] && positionsInvalid.Contains((StatusBitPosition)i))
                    return ValidityCheck.Invalid;
            }

            //if ((status.Length >= 11) && (status[(int)StatusBitPosition.Measure_out_of_physical_working_range]))
            //    return ValidityCheck.OutOfRange;

            return ValidityCheck.Ok;
        }



        protected ValidityCheck CheckStatusForDbaseHour(BitArray status)
        {
            StatusBitPosition[] positionsInvalid = new StatusBitPosition[]
            {
                StatusBitPosition.Generic_severe_condition, StatusBitPosition.Volume_conversion_algorithm_failure,
                StatusBitPosition.Clock_synchronization_failure, StatusBitPosition.Fraud_condition, StatusBitPosition.Sensor_broken,
            };

            for (int i = 0; i < status.Length; i++)
            {
                if (status[i] && positionsInvalid.Contains((StatusBitPosition)i))
                    return ValidityCheck.Invalid;
            }

            return ValidityCheck.Ok;
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, BitArray status)
        {
            switch (obisId)
            {
                case DlmsObjectId.Dbase_Billing:
                    return ValidityCheck.Ok;
                case DlmsObjectId.Dbase_Day:
                    return CheckStatusForDbaseDay(status);
                case DlmsObjectId.Dbase_Hour:
                    return CheckStatusForDbaseHour(status);
            }
            return base.CheckRecordValidity(obisId, status);
        }


        #endregion

        #region Ridefinizione classi per Log Eventi specifico Itron ==================================================================

        public class EventLogBaseItron : EventLog
        {
            //public DateTime DateTime { get; set; }    Definiti nel base
            //public byte IdEvent { get; set; }
            public BitArray Status { get; set; }
            public ushort User { get; set; }
        }


        public class EventLogItron : EventLogBaseItron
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

        protected override void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            EventLogItron currEventLog = new EventLogItron();
            //EventLog
            currEventLog.DateTime = CosemOctetStringToClockValueDate(((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value));
            currEventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(currEventLog.DateTime);
            currEventLog.IdEvent = (byte)(((DlmsValueAndType[])dlmsValueAndType.value)[2].value);
            //Per estrarre i valori si potrebbe usare anche il metodo ExtractObjectValueFromReceivedData.
            //ma il cast è comunque necessario. Non ha molto senso.
            //currEventLog.IdEvent = (ushort)ExtractObjectValueFromReceivedData(((DlmsValueAndType[])dlmsValueAndType.value)[2]);

            ////EventLog_BaseItron
            currEventLog.Status = (BitArray)(((DlmsValueAndType[])dlmsValueAndType.value)[1].value);
            currEventLog.User = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[3].value);

            ////EventLog_Itron
            currEventLog.Tot_Vb = (uint)(((DlmsValueAndType[])dlmsValueAndType.value)[4].value);
            //currEventLog.ObisCode
            //currEventLog.OldValue
            //currEventLog.NewValue

            eventLogs.Add(currEventLog);
        }


        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = new MeterEvent();
            EventLogItron specificEvent = (EventLogItron)eventLog;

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
