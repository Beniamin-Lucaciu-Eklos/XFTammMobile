using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsItronCompactDataManagerTnv : DlmsItronDataManagerTnv
    {
        //NOTA: Commentato perchè non usato
        ////static DlmsProfileElement ItronCompactBilling_ProfileElement = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing, new CapturedEntityDescriptor[]
        ////{
        ////            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,  DlmsDataType.OctetString),
        ////            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,  DlmsDataType.BitString),
        ////            new CapturedEntityDescriptor(OutType.Tot_Vm_pf,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
        ////            new CapturedEntityDescriptor(OutType.Tot_Vcor_f1,      OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
        ////            new CapturedEntityDescriptor(OutType.Tot_Vcor_f2,      OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
        ////            new CapturedEntityDescriptor(OutType.Tot_Vcor_f3,      OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
        ////            new CapturedEntityDescriptor(OutType.Tot_Vb_pf,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
        ////            new CapturedEntityDescriptor(OutType.Tot_Vme_pf,       OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
        ////            new CapturedEntityDescriptor(OutType.Tot_Ve_f1,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
        ////            new CapturedEntityDescriptor(OutType.Tot_Ve_f2,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
        ////            new CapturedEntityDescriptor(OutType.Tot_Ve_f3,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
        ////            new CapturedEntityDescriptor(OutType.None,             OutType.None,  DlmsDataType.LongUnsigned),
        ////});

        static DlmsProfileElement ItronCompactDay_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.Vb_g,             OutType.Vb_g,      DlmsDataType.BitString),           // DlmsParameter.Vb,
                    new CapturedEntityDescriptor(OutType.Vm_g,             OutType.Vm_g,      DlmsDataType.BitString),           // DlmsParameter.Vm,
                    new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,  DlmsDataType.DoubleLongUnsigned),  // DlmsParameter.Tot_Vb,
                    new CapturedEntityDescriptor(OutType.Tot_Vm_g,         OutType.Tot_Vm_g,  DlmsDataType.DoubleLongUnsigned),  // DlmsParameter.Tot_Vm,
                    new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned),  // DlmsParameter.Tot_VmAl,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),  // DlmsParameter.Tot_VmAl_F1,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),  // DlmsParameter.Tot_VmAl_F2,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),  // DlmsParameter.Tot_VmAl_F3,
                    new CapturedEntityDescriptor(OutType.Qbc_max_g,        OutType.Qbc_max_g, DlmsDataType.Float32),             // DlmsParameter.QbMax,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.OctetString),         // DlmsParameter.QbMax_hour                        
                });

        static DlmsProfileElement ItronCompactHour_ProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.Qb_h,             OutType.Qb_h,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vb,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tariff,
                    new CapturedEntityDescriptor(OutType.Qm_1h,            OutType.Qm_1h,     DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vm,
                    new CapturedEntityDescriptor(OutType.P_h,              OutType.P_h,       DlmsDataType.Float32),               // DlmsParameter.P,
                    new CapturedEntityDescriptor(OutType.T_h,              OutType.T_h,       DlmsDataType.Float32,  0, UnityConverterHelper.KelvinUnitConverter), // DlmsParameter.T
                });

        public DlmsItronCompactDataManagerTnv()
        : base()
        {
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Modem, LogSource.communication);
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Modem_Par, LogSource.commparameter);

            ActualDBases = new DlmsDBasess();
            //ActualDBases.Add(ItronCompactBilling_ProfileElement);
            ActualDBases.Add(ItronCompactDay_ProfileElement);
            ActualDBases.Add(ItronCompactHour_ProfileElement);
        }

        #region OBJECTVALUES ====================================================================================================

        //Conventionalhourgasday
        protected override bool Store_ConventionalGasDayStart(IStrategyResult sr, object oResult)
        {
            //Verifica esistenza oggetti ed eventuale loro creazione
            //if (sr.CurrentDeviceConfiguration == null)
            //    sr.CurrentDeviceConfiguration = new DeviceConfiguration();
            sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = ((byte[])oResult)[0];
            LoggerManager.Debug($"ID {sr.IDTLT}: Got start of conventional gas day: {sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour}");
            return true;
        }
        //DlmsObjectId.Firmware_version UNI-TS - Attr2
        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }
        ////DlmsObjectId.FirmwareVersionNonMetrological - Attr2
        //protected override bool Store_FirmwareVersionNonMetrological(StrategyResult sr, object oResult, DlmsObjectId objId)
        //{
        //    return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        //}

        #endregion

        #region Ridefinizione classi per Log Eventi specifico Itron ===========================================================

        protected abstract class EventLogItronCompactModem : EventLogBaseItron
        {
            ////public DateTime DateTime { get; set; }    Definiti nel base
            ////public ushort IdEvent { get; set; }
            //public byte[] Status { get; set; }        Definito nel padre
            //public ushort User { get; set; }
            public ushort Counter { get; set; }
        }

        protected class EventLogItronCompactModemEve : EventLogItronCompactModem
        {
            //////public DateTime DateTime { get; set; }    Definiti nel base
            //////public ushort IdEvent { get; set; }
            ////public byte[] Status { get; set; }
            ////public ushort User { get; set; }
            //public ushort Counter { get; set; }
            public byte? StartStopEvent { get; set; }
        }
        protected class EventLogItronCompactModemPar : EventLogItronCompactModem
        {
            //////public DateTime DateTime { get; set; }    Definiti nel base
            //////public ushort IdEvent { get; set; }
            ////public byte[] Status { get; set; }
            ////public ushort User { get; set; }
            //public ushort Counter { get; set; }           Definito nel padre
            public ushort? ParameterID { get; set; }
            public string OldValue { get; set; }
        }

        #endregion

        #region Event Log =====================================================================================================

        protected override void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            //In base alla struttura della risposta occorre capire se è un evento del correttore o del modem

            //Correttore:                       Modem Evento:               Modem Par Chg:
            //DateTime  OctetString             DateTime  OctetString       DateTime  OctetString
            //Status    BitString               Status    BitString         Status    BitString
            //ID_Event  LongUnsigned            EventCnt  LongUnsigned      EventCnt  LongUnsigned
            //User      LongUnsigned            User      LongUnsigned      User      LongUnsigned
            //Tot_Vb    DoubleLongUnsigned      ID_Event  LongUnsigned      ParamID   LongUnsigned
            //                                  Ev_Status Unsigned          [OldValue]OctetString

            //Il 5° elemento della struttura è la chiave per riconoscere i due eventi
            //DoubleLongUnsigned => Correttore
            //LongUnsigned       => Modem

            try
            {
                if (((DlmsValueAndType[])dlmsValueAndType.value)[4].dlmsDataType == DlmsDataType.DoubleLongUnsigned)
                {
                    EventLogItron eventLog = new EventLogItron();
                    //eventLog.DateTime = CosemOctetStringToDateTime((((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value)));
                    eventLog.DateTime = CosemOctetStringToClockValueDate(((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value));
                    eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                    eventLog.Status = (BitArray)(((DlmsValueAndType[])dlmsValueAndType.value)[1].value);  //Era Little endian.verificare
                    eventLog.IdEvent = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[2].value);
                    eventLog.User = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[3].value);
                    eventLog.Tot_Vb = (uint)(((DlmsValueAndType[])dlmsValueAndType.value)[4].value);
                    eventLogs.Add(eventLog);
                }
                else
                {
                    //Gli eventi del modem hanno al 4° posto un UNSIGNED8, mentre i cambi parametro una OCTETSTRING
                    if (((DlmsValueAndType[])dlmsValueAndType.value)[5].dlmsDataType != DlmsDataType.OctetString)
                    {
                        EventLogItronCompactModemEve eventLog = new EventLogItronCompactModemEve();
                        eventLog.DateTime = CosemOctetStringToClockValueDate(((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value));
                        eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                        eventLog.Status = (BitArray)(((DlmsValueAndType[])dlmsValueAndType.value)[1].value);  //Era Little endian.verificare
                        eventLog.Counter = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[2].value);
                        eventLog.User = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[3].value);
                        eventLog.IdEvent = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[4].value);
                        eventLog.StartStopEvent = (byte)(((DlmsValueAndType[])dlmsValueAndType.value)[5].value);
                        eventLogs.Add(eventLog);
                    }
                    else
                    {
                        EventLogItronCompactModemPar eventLog = new EventLogItronCompactModemPar();
                        eventLog.DateTime = CosemOctetStringToClockValueDate(((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value));
                        eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                        eventLog.Status = (BitArray)(((DlmsValueAndType[])dlmsValueAndType.value)[1].value);  //Era Little endian.verificare
                        eventLog.Counter = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[2].value);
                        eventLog.User = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[3].value);
                        eventLog.ParameterID = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[4].value);
                        eventLog.OldValue = StringByteHelper.ExtendedAsciiGetString((byte[])(((DlmsValueAndType[])dlmsValueAndType.value)[5].value)).TrimEnd('\0');
                        eventLogs.Add(eventLog);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"Error while extracting event logs: {ex.Message}", ex);
            }
        }

        //Verificare che i valori indicati da Itron a pag.12 corrispondano:           0                     1                   2
        static readonly EventStartEnd[] _stEvento = new EventStartEnd[] { EventStartEnd.NonDefinito, EventStartEnd.Inizio, EventStartEnd.Fine };

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = new MeterEvent();
            meterEvent.DataEvento = eventLog.DateTime;
            meterEvent.SourceQueue = (int)logSrc;
            meterEvent.InfoAggiuntive2 = string.Format("User={0}", ((EventLogBaseItron)eventLog).User);
            meterEvent.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(meterEvent.DataEvento);

            switch (logSrc)
            {
                case LogSource.communication:
                    {
                        EventLogItronCompactModemEve specificEvent = (EventLogItronCompactModemEve)eventLog;
                        EgId.EInfoBase EventDescriptor = CorusCompactDescription(specificEvent.IdEvent);
                        meterEvent.HexEvento = specificEvent.IdEvent.ToString("X4", System.Globalization.CultureInfo.InvariantCulture);
                        meterEvent.Descrizione = EventDescriptor.description;
                        meterEvent.InfoAggiuntive1 = string.Empty;
                        meterEvent.InfoAggiuntive2 += " - Progressive: #" + specificEvent.Counter.ToString();
                        meterEvent.InizioFine = _stEvento[specificEvent.StartStopEvent.Value];
                    }
                    break;
                case LogSource.commparameter:
                    {
                        EventLogItronCompactModemPar specificEvent = (EventLogItronCompactModemPar)eventLog;
                        EgId.EInfoBase EventDescriptor = CorusCompactDescription(0xBBB);
                        meterEvent.HexEvento = "BBB";
                        meterEvent.Descrizione = $"{EventDescriptor.description}: {specificEvent.ParameterID}";
                        meterEvent.InfoAggiuntive1 = string.Format("Old value: {0}", specificEvent.OldValue);
                        meterEvent.InfoAggiuntive2 += " - Progressive: #" + specificEvent.Counter.ToString();
                        meterEvent.InizioFine = EventDescriptor.fase;
                    }
                    break;

                case LogSource.metrological:
                    {
                        EventLogItron specificEvent = (EventLogItron)eventLog;
                        meterEvent.HexEvento = "CCC";
                        EgId.EInfoBase EventDescriptor = CorusCompactDescription(0xCCC);
                        meterEvent.Descrizione = $"{EventDescriptor.description}: {specificEvent.IdEvent}";
                        meterEvent.InfoAggiuntive1 = "Tot_Vb = " + ((specificEvent.Tot_Vb > 0) ? specificEvent.Tot_Vb.ToString() : "n/a");
                        meterEvent.InizioFine = EventDescriptor.fase;
                    }
                    break;
                case LogSource.standard:
                    {
                        EventLogItron specificEvent = (EventLogItron)eventLog;
                        EgId.EInfoBase EventDescriptor = CorusCompactDescription(specificEvent.IdEvent);
                        meterEvent.HexEvento = specificEvent.IdEvent.ToString("X4", System.Globalization.CultureInfo.InvariantCulture);
                        meterEvent.Descrizione = EventDescriptor.description;
                        meterEvent.InfoAggiuntive1 = "Tot_Vb = " + ((specificEvent.Tot_Vb > 0) ? specificEvent.Tot_Vb.ToString() : "n/a");
                        meterEvent.InizioFine = EventDescriptor.fase;
                    }
                    break;
                default:
                    throw new NotImplementedException($"Log source {logSrc} not implemented yet");
            }
            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return false;
            lme.Add(meterEvent);
            return true;
        }

        protected EgId.EInfoBase CorusCompactDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.CorusCompactDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        #endregion

        // PostProcess
        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            base.ProcessDati(sr, Dtm);
            CheckValidMeterInfo(sr.MeterInfo);
        }

    }
}
