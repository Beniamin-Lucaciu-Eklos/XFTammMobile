using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_Itron_Compact_DataManager : Dlms_Itron_DataManager
    {
        static DlmsProfileElement ItronCompactBilling_ProfileElement = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,  DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.Tot_Vm_pf,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f1,      OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f2,      OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f3,      OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vb_pf,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vme_pf,       OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Ve_f1,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Ve_f2,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Ve_f3,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,  DlmsDataType.LongUnsigned),
                });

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
                    new CapturedEntityDescriptor(OutType.T_h,              OutType.T_h,       DlmsDataType.Float32,  KelvinUnitConverter), // DlmsParameter.T                        
                });

        public Dlms_Itron_Compact_DataManager()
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
            LoggerManager.Debug("ID {0} - Got start of conventional gas day: {1}", sr.IDTLT, sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour);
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

        protected abstract class EventLog_Itron_Compact_Modem : EventLog_BaseItron
        {
            ////public DateTime DateTime { get; set; }    Definiti nel base
            ////public ushort IdEvent { get; set; }
            //public byte[] Status { get; set; }        Definito nel padre
            //public ushort User { get; set; }
            public ushort Counter { get; set; }
        }
        protected class EventLog_Itron_Compact_ModemEve : EventLog_Itron_Compact_Modem
        {
            //////public DateTime DateTime { get; set; }    Definiti nel base
            //////public ushort IdEvent { get; set; }
            ////public byte[] Status { get; set; }
            ////public ushort User { get; set; }
            //public ushort Counter { get; set; }
            public byte? StartStopEvent { get; set; }
        }
        protected class EventLog_Itron_Compact_ModemPar : EventLog_Itron_Compact_Modem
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

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            //n base alla struttura della risposta occorre capire se è un evento del correttore o del modem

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
                XmlNodeList xmlElementsList = nodeStructure.SelectNodes("*");
                if (xmlElementsList[4].Name == "DoubleLongUnsigned")
                {
                    EventLog_Itron eventLog = new EventLog_Itron();
                    eventLog.DateTime = CosemOctetStringToDateTime(xmlElementsList[0].Attributes[0].Value);
                    eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                    eventLog.Status = CosemBitStringToBytes_LittleEndian(xmlElementsList[1].Attributes[0].Value);
                    eventLog.IdEvent = CosemHexStringToUshort(xmlElementsList[2].Attributes[0].Value);
                    eventLog.User = CosemHexStringToUshort(xmlElementsList[3].Attributes[0].Value);
                    eventLog.Tot_Vb = CosemHexStringToUint(xmlElementsList[4].Attributes[0].Value);
                    return eventLog;
                }
                else
                {
                    //Gli eventi del modem hanno al 4° posto un UNSIGNED8, mentre i cambi parametro una OCTETSTRING
                    if (xmlElementsList[5].Name != "OctetString")
                    {
                        EventLog_Itron_Compact_ModemEve eventLog = new EventLog_Itron_Compact_ModemEve();
                        eventLog.DateTime = CosemOctetStringToDateTime(xmlElementsList[0].Attributes[0].Value);
                        eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                        eventLog.Status = CosemBitStringToBytes_LittleEndian(xmlElementsList[1].Attributes[0].Value);
                        eventLog.Counter = CosemHexStringToUshort(xmlElementsList[2].Attributes[0].Value);
                        eventLog.User = CosemHexStringToUshort(xmlElementsList[3].Attributes[0].Value);
                        eventLog.IdEvent = CosemHexStringToUshort(xmlElementsList[4].Attributes[0].Value);
                        eventLog.StartStopEvent = (byte)CosemHexStringToUint(xmlElementsList[5].Attributes[0].Value);
                        return eventLog;
                    }
                    else
                    {
                        EventLog_Itron_Compact_ModemPar eventLog = new EventLog_Itron_Compact_ModemPar();
                        eventLog.DateTime = CosemOctetStringToDateTime(xmlElementsList[0].Attributes[0].Value);
                        eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                        eventLog.Status = CosemBitStringToBytes_LittleEndian(xmlElementsList[1].Attributes[0].Value);
                        eventLog.Counter = CosemHexStringToUshort(xmlElementsList[2].Attributes[0].Value);
                        eventLog.User = CosemHexStringToUshort(xmlElementsList[3].Attributes[0].Value);
                        eventLog.ParameterID = CosemHexStringToUshort(xmlElementsList[4].Attributes[0].Value);
                        eventLog.OldValue = StringByteHelper.DecodeOctetStringAsAsciiString(xmlElementsList[5].Attributes[0].Value, false);
                        return eventLog;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error while extracting event logs: {0}", ex.Message, ex);
                return null;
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
            meterEvent.InfoAggiuntive2 = string.Format("User={0}", ((EventLog_BaseItron)eventLog).User);
            meterEvent.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(meterEvent.DataEvento);

            switch (logSrc)
            {
                case LogSource.communication:
                    {
                        EventLog_Itron_Compact_ModemEve specificEvent = (EventLog_Itron_Compact_ModemEve)eventLog;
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
                        EventLog_Itron_Compact_ModemPar specificEvent = (EventLog_Itron_Compact_ModemPar)eventLog;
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
                        EventLog_Itron specificEvent = (EventLog_Itron)eventLog;
                        EgId.EInfoBase EventDescriptor = CorusCompactDescription(0xCCC);
                        meterEvent.HexEvento = "CCC";
                        meterEvent.Descrizione = $"{EventDescriptor.description}: {specificEvent.IdEvent}";
                        meterEvent.InfoAggiuntive1 = "Tot_Vb = " + ((specificEvent.Tot_Vb > 0) ? specificEvent.Tot_Vb.ToString() : "n/a");
                        meterEvent.InizioFine = EventDescriptor.fase;
                    }
                    break;
                case LogSource.standard:
                    {
                        EventLog_Itron specificEvent = (EventLog_Itron)eventLog;
                        EgId.EInfoBase EventDescriptor = CorusCompactDescription(specificEvent.IdEvent);
                        meterEvent.HexEvento = specificEvent.IdEvent.ToString("X4", System.Globalization.CultureInfo.InvariantCulture);
                        meterEvent.Descrizione = EventDescriptor.description;
                        meterEvent.InfoAggiuntive1 = "Tot_Vb = " + ((specificEvent.Tot_Vb > 0) ? specificEvent.Tot_Vb.ToString() : "n/a");
                        meterEvent.InizioFine = EventDescriptor.fase;
                    }
                    break;
                default:
                    throw new Exception(string.Format("Log source {0} not implemented yet", logSrc));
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
