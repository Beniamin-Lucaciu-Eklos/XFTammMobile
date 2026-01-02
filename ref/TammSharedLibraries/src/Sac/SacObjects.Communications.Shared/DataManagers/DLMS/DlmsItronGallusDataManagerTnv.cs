using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsItronGallusDataManagerTnv : DlmsItronDataManagerTnv
    {
        protected readonly static DlmsProfileElement ItronGallusBilling_ProfileElement = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,  DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,  DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,  DlmsDataType.Unsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vb_pf,        OutType.DFA,   DlmsDataType.DoubleLongUnsigned, -3),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,  DlmsDataType.DoubleLongUnsigned, -3),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,  DlmsDataType.DoubleLongUnsigned, -3),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,  DlmsDataType.DoubleLongUnsigned, -3),
                    new CapturedEntityDescriptor(OutType.Tot_Vme_pf,       OutType.DFA,   DlmsDataType.DoubleLongUnsigned, -3),
                    new CapturedEntityDescriptor(OutType.Qbc_max_pf,       OutType.DFA,   DlmsDataType.Float32),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,  DlmsDataType.OctetString),
                    //new CapturedEntityDescriptor(OutType.Qmax_time,        OutType.DFA,   DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,  DlmsDataType.LongUnsigned),
                });

        protected readonly static DlmsProfileElement ItronGallusDay_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,             OutType.None,       DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo,  OutType.None,       DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.Tot_Vb_g,          OutType.Tot_Vb_g,   DlmsDataType.DoubleLongUnsigned, -3),
                    new CapturedEntityDescriptor(OutType.Tot_Vme_g,         OutType.Tot_Vme_g,  DlmsDataType.DoubleLongUnsigned, -3),
                });

        private ITRON_Type Modello;

        public DlmsItronGallusDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona, bool DSTenabled) : base()
        {
            BaseTime = new TimeZoneHelper(OFG, Zona, DSTenabled);
        }

        public void PresetModel(string idtlt, ITRON_Type Modello)
        {
            LoggerManager.Debug($"ID {idtlt} - Setting model to {Modello}");
            this.Modello = Modello;
            ActualLogSources.Clear();
            ActualDBases = new DlmsDBasess();

            // Nota su versioni e Gallus
            // Sembra (ripeto sembra) che i dispositivi R2 e CELL siano identificati dalla versione firm >= 2.016 (se servisse differenziare R2 e CELL bisogna guardare il 4° carattere dell'IDTLT, se è 'G' è un CELL)
            // I vecchi modelli Itron Gallus (indicati qui con R1) si differenziano a loro volta in base alla versione firmware
            // Alcune cose sono implementate per VF <= 0.71 ed altre per VF >= 0.71 (sempre a giudicare dal software) e quindi non si può inserire un altro tipo (es R0)


            //if VF < 02.016, cannot ask DBase Day
            //if (FirmwareVersionComparer.IsGallusAtLeast(vf_MotherBoard, "02.016"))
            if (Modello == ITRON_Type.R2_CELL)
            {
                ActualLogSources.Insert(DlmsObjectId.EventLog2, LogSource.metrological); //Event_Log_MID   // CIG Metrological Event Logbook (manuale Cell) (UNI/TS) 
                ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.standard); // CIG Event_Logbook (manuale Cell)  (UNI/TS)
                ActualDBases.Add(ItronGallusDay_ProfileElement);
            }
            else
            {
                ActualLogSources.Insert(DlmsObjectId.Event_Log_Met, LogSource.metrological); //Event_Log_Met(param)  (?? non esiste per R2, sostituito da Event_Log_Met_Gallus_02016)
                ActualLogSources.Insert(DlmsObjectId.EventLog2, LogSource.standard); //Event_Log_MID   //Per adesso li metto come eventi standard. Vedere se devo gestirli in maniera diversa.
                //ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.standard); // CIG Event_Logbook (manuale Cell)  (UNI/TS)
                ActualDBases.Add(ItronGallusBilling_ProfileElement);
            }
            //25/03/2021 Nell'ottica di leggere solo gli eventi metrologici commento le seguenti 2 righe
            //(a seguito di segnalazione di IV che indica una mole enorme di eventi che fa andare in TO la comuncazione)
            //ActualLogSources.Insert(DlmsObjectId.Event_Log_Modem, LogSource.communication); //ISMP_GPRS_Event_Log
            //ActualLogSources.Insert(DlmsObjectId.Event_Log_Modem_Par, LogSource.commparameter); //ISMP_GPRS_ParamChange_Log
        }

        #region Options

        protected override bool IsPgvSupported { get { return true; } }

        #endregion

        #region  store objects

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        protected override bool Store_CCbatteryremain(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            if (Modello == ITRON_Type.R2_CELL)
            {
                uint retValUint = (uint)oResult; //Stavolta è in secondi
                sr.MeterInfo.BatteryModem = (double)retValUint / 3600;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got converter battery estimated residual time: {sr.MeterInfo.BatteryModem} hours");
                return true;
            }
            else
            {
                return base.Store_CCbatteryremain(sr, oResult);
            }
        }

        protected override bool Store_BatteryResidual(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            if (Modello == ITRON_Type.R2_CELL)
            {
                UInt32 BatteryResidual = (UInt32)oResult; //Stavolta è in secondi
                sr.MeterInfo.BatteryDataLogger = (double)BatteryResidual / 3600;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got modem battery estimated residual time: {sr.MeterInfo.BatteryDataLogger} hours");
                return true;
            }
            else
            {
                return base.Store_BatteryResidual(sr, oResult);
            }
        }

        protected override void updateOutputState(bool outputState, IStrategyResult sr)
        {
            if (Modello == ITRON_Type.R1)
                base.updateOutputState(outputState, sr);
            else
                //Attenzione: Questa estrazione segue le indicazioni riportate nella versione 11+ del blue book in cui True significa Utenza CONNESSA. 
                //Per questo chiamo il metodo base che usa la logica del Blue Book 10 (con logica inversa per il gas) passandogli il booleano invertito.
                base.updateOutputState(!outputState, sr);
        }

        #endregion

        #region Trace validation ================================================================================================

        private ValidityCheck CheckMeasureWithDiagnosticR2_CELL(BitArray status)
        {
            // Esempio DTS: arrivato 00000000 00010000,  Status0=00000000  Status1=00001000
            // Esempio Tamper: arrivato 00000000 00100000,  Status0=00000000   Status1=00000100

            //Diagnostica R2_CELL
            //BIT 0: Clock synchronisation failed
            //BIT 1: Metrological Event Log full
            //BIT 2: Metrological Event Log >=90%
            //BIT 3: Measurement algorithm failure
            //BIT 4: Device General Failure / Server Software error
            //BIT 5: Gas Flow Error: overflow/reverse flow detected
            //BIT 6: Memory failue
            //BIT 7: Less Significant bit of UNI-TS Status
            //BIT 8: Battery Level Below 10%
            //BIT 9: Battery Critical Level
            //BIT 10: Device Tamper Detection
            //BIT 11: DST(Daylight Saving Time) active
            //BIT 12: Valve Closed Bacause Of Leakage... 
            //BIT 13: Reserved
            //BIT 14: Reserved
            //BIT 15: Reserved

            // BitString:  0  1  2  3  4  5  6  7  8  9  10  11  12  13  14  15
            // status[0]:  7  6  5  4  3  2  1  0
            // status[1]: 15 14 13 12 11 10  9  8

            //Lettura invalidata se presenti i seguenti BIT
            //B00: Sincronizzazione orologio fallita        0x01
            //B03: Algoritmo di misura in errore            0x08
            //B04: Errore generico apparato                 0x10
            //B05: Errore portata: rilevato overflow        0x20 <-- Rimosso alla luce della norma 11291-2 (o 6?) per cui l'Overflow avviene al  95% della portata utile che è il 20% sotto il limite di misura
            /*if ((status[0] & 0x19) != 0)*/    //Bit 4,3,0  -> 0x19 
            if (status[0] || status[3] || status[4])
                return ValidityCheck.Invalid;
            return ValidityCheck.Ok;
        }

        private ValidityCheck CheckMeasureWithDiagnosticR1(BitArray status)
        {
            //BIT 0: Generic severe condition
            //BIT 1: Volume Conversion Algorithm Failure
            //BIT 2: Clock Synchronization Failure
            //BIT 3: Fraud Condition
            //BIT 4: CC Mode
            //BIT 5: CC Mode
            //BIT 6: Record invalidated
            //BIT 7: Reserved
            //BIT 8: Metrological Event Register Full
            //BIT 9: Reserved
            //BIT 10: Measure out of physical working range
            //BIT 11: Reserved
            //BIT 12: Tamper Openhousing
            //BIT 13: External measure conversion unit failure
            //BIT 14: Tamper Magnet
            //BIT 15: Tamper Metrological

            // BitString:  0  1  2  3  4  5  6  7  8  9  10  11  12  13  14  15
            // status[0]:  7  6  5  4  3  2  1  0
            // status[1]: 15 14 13 12 11 10  9  8

            //Lettura invalidata se presenti i seguenti BIT

            //BIT 0: Generic severe condition                   0x01
            //BIT 1: Volume Conversion Algorithm Failure        0x02
            //BIT 2: Clock Synchronization Failure              0x04
            //BIT 3: Fraud Condition                            0x08
            //BIT 6: Record invalidated                         0x40  -> 0x4F

            //BIT 10: Measure out of physical working range     0x04
            //BIT 13: External measure conversion unit failure  0x20  -> 0x24

            if (status[0] || status[1] || status[2] || status[3] || status[6] || status[10] || status[13])
                return ValidityCheck.Invalid;
            return ValidityCheck.Ok;
        }

        protected override ValidityCheck CheckStatusForDbaseDay(BitArray status)
        {
            if (Modello == ITRON_Type.R2_CELL)
            {
                return CheckMeasureWithDiagnosticR2_CELL(status);
            }
            else
            {
                return CheckMeasureWithDiagnosticR1(status);
            }
        }
        #endregion

        #region Ridefinizione classi per Log Eventi specifico Itron Gallus ===========================================================
        //Questa è una duplicazione di codice. ho cambiato nome per comodità ma sono identici a quelli dell'Itron Compact 
        protected abstract class EventLogItronGallusModem : EventLogBaseItron
        {
            ////public DateTime DateTime { get; set; }    Definiti nel base
            ////public ushort IdEvent { get; set; }
            //public byte[] Status { get; set; }        Definito nel padre
            //public ushort User { get; set; }
            public ushort Counter { get; set; }
        }
        protected class EventLogItronGallusModemEve : EventLogItronGallusModem
        {
            //////public DateTime DateTime { get; set; }    Definiti nel base
            //////public ushort IdEvent { get; set; }
            ////public byte[] Status { get; set; }
            ////public ushort User { get; set; }
            //public ushort Counter { get; set; }
            //public byte? StartStopEvent { get; set; }
            // public ushort? ParameterID { get; set; }
            public string OldValue { get; set; }
        }

        #endregion

        #region Event Log =====================================================================================================

        protected EventLog ExtractEvent_R1_METR_STANDARD(DlmsValueAndType dlmsValueAndType)
        {
            EventLogItron result = new EventLogItron
            {
                DateTime = BaseTime.ConvertDeviceToRemoteTime(CosemOctetStringToClockValueDate((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value)),
                Status = (BitArray)((DlmsValueAndType[])dlmsValueAndType.value)[1].value,  //Controllare se mettere in littleEndian
                IdEvent = (ushort)((DlmsValueAndType[])dlmsValueAndType.value)[2].value,
                User = (ushort)((DlmsValueAndType[])dlmsValueAndType.value)[3].value,
                Tot_Vb = (uint)((DlmsValueAndType[])dlmsValueAndType.value)[4].value
            };

            if (((DlmsValueAndType[])dlmsValueAndType.value).Length > 5  // Nei vecchi ISMP potrebbe esserci una struttura, nei nuovi non c'è
            && ((DlmsValueAndType[])dlmsValueAndType.value)[5].dlmsDataType == DlmsDataType.Structure)
            {
                DlmsValueAndType[] structNodes = (DlmsValueAndType[])((DlmsValueAndType[])dlmsValueAndType.value)[5].value;
                if (structNodes?.Length >= 3)
                {
                    result.ObisCode = $"({structNodes[0].dlmsDataType}){structNodes[0].value}";
                    result.OldValue = $"({structNodes[1].dlmsDataType}){structNodes[1].value}";
                    result.NewValue = $"({structNodes[2].dlmsDataType}){structNodes[2].value}";
                }
            }
            return result;
        }

        protected EventLog ExtractEvent_R2_METR(DlmsValueAndType dlmsValueAndType)
        {
            // Metrologico R2
            EventLogItron result = new EventLogItron();
            result.DateTime = CosemOctetStringToClockValueDate(((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value));
            result.DateTime = BaseTime.ConvertDeviceToRemoteTime(result.DateTime);
            result.Status = (BitArray)((DlmsValueAndType[])dlmsValueAndType.value)[5].value;  //Controllare se mettere in littleEndian
            result.IdEvent = (byte)((DlmsValueAndType[])dlmsValueAndType.value)[1].value;
            //eventLog.User = CosemHexStringToUshort(xmlElementsList[3].Attributes[0].Value);
            result.Tot_Vb = (uint)((DlmsValueAndType[])dlmsValueAndType.value)[4].value;
            return result;
        }

        protected EventLog ExtractEvent_R2_STANDARD(DlmsValueAndType dlmsValueAndType)
        {
            // standard  R2 
            EventLogItron result = new EventLogItron();
            result.DateTime = CosemOctetStringToClockValueDate((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value);
            result.DateTime = BaseTime.ConvertDeviceToRemoteTime(result.DateTime);
            result.Status = ((BitArray)(((DlmsValueAndType[])dlmsValueAndType.value)[3].value));  //Controllare se mettere in littleEndian
            result.IdEvent = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[2].value);
            //eventLog.User = CosemHexStringToUshort(xmlElementsList[3].Attributes[0].Value);
            //eventLog.Tot_Vb = CosemHexStringToUint(xmlElementsList[4].Attributes[0].Value);
            return result;
        }

        protected EventLog ExtractEvent_Modem(DlmsValueAndType dlmsValueAndType)
        {
            //      ISMP_GPRS_Event_Log                      ISMP_GPRS_ParamChange_Log
            //Date_Time             OCTETSTRING         Date_Time               OCTETSTRING         eventLog.DateTime
            //Modem device status   BITSTRING           Modem device status     BITSTRING           eventLog.Status
            //Event Counter         UNSIGNED16          ParamLog Counter        UNSIGNED16          eventLog.Counter
            //user                  UNSIGNED16          user                    UNSIGNED16          eventLog.User
            //Event ID              UNSIGNED16          Param_ID                UNSIGNED16          eventLog.IdEvent
            //Event Status          UNSIGNED8           Old value               CHOICE              eventLog.OldValue

            DlmsValueAndType[] Elements = (DlmsValueAndType[])dlmsValueAndType.value;

            //Questi sono gli eventi provenienti da ISMP_GPRS_Event_Log e ISMP_GPRS_ParamChange_Log
            EventLogItronGallusModemEve result = new EventLogItronGallusModemEve
            {
                DateTime = BaseTime.ConvertDeviceToRemoteTime(CosemOctetStringToClockValueDate((byte[])Elements[0].value)),
                Status = (BitArray)Elements[1].value,  //Controllare se mettere in littleEndian
                Counter = (ushort)Elements[2].value,
                User = (ushort)Elements[3].value,
                IdEvent = (ushort)Elements[4].value
            };
            try
            {
                switch (Elements[5].dlmsDataType)     // Il parametro (almeno per i CELL) potrebbe essere DoubleLongUnsigned,LongUnsigned,Unsigned. 
                {
                    case DlmsDataType.OctetString:
                        result.OldValue = Encoding.ASCII.GetString((byte[])Elements[5].value);
                        break;
                    case DlmsDataType.DoubleLongUnsigned:
                        result.OldValue = ((uint)Elements[5].value).ToString();
                        break;
                    case DlmsDataType.LongUnsigned:
                        result.OldValue = ((ushort)Elements[5].value).ToString();
                        break;
                    case DlmsDataType.Unsigned:
                        result.OldValue = ((byte)Elements[5].value).ToString();
                        break;
                }
            }
            catch
            {
                result.OldValue = "";
            }
            return result;
        }


        protected override void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            try
            {
                //Event_Log_Met, EventLog2, Event_Log_Std  (CIG Event_Logbook e CIG Metrological_Logbook versione R1 che differiscono dalla versione CIG R2/CELL)              
                if (((DlmsValueAndType[])dlmsValueAndType.value)[4].dlmsDataType == DlmsDataType.DoubleLongUnsigned)
                {
                    if (((DlmsValueAndType[])dlmsValueAndType.value)[1].dlmsDataType == DlmsDataType.BitString)   //R1 (dopo la data c'è la DIAG8)                   
                    {
                        eventLogs.Add(ExtractEvent_R1_METR_STANDARD(dlmsValueAndType));
                    }
                    else //CIG Metrological Event Logbook versione R2 e CELL 
                    {
                        eventLogs.Add(ExtractEvent_R2_METR(dlmsValueAndType));
                    }
                }
                else
                {
                    if (((DlmsValueAndType[])dlmsValueAndType.value)[3].dlmsDataType == DlmsDataType.BitString)     // CIG Standard Event Logbook R2 e CELL               
                    {
                        eventLogs.Add(ExtractEvent_R2_STANDARD(dlmsValueAndType));
                    }
                    else  // Modem   (R1, R2 e CELL) 
                    {
                        eventLogs.Add(ExtractEvent_Modem(dlmsValueAndType));
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error while extracting event logs: {0}", ex.Message, ex);
            }
        }

        //Verificare che i valori indicati da Itron a pag.12 corrispondano:           0                     1                   2
        static readonly EventStartEnd[] _stEvento = new EventStartEnd[] { EventStartEnd.NonDefinito, EventStartEnd.Inizio, EventStartEnd.Fine };

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = new MeterEvent
            {
                DataEvento = eventLog.DateTime,
                SourceQueue = (int)logSrc,
                InfoAggiuntive2 = string.Format("User={0}", ((EventLogBaseItron)eventLog).User),
                ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(eventLog.DateTime)
            };

            DeviceEventInfoV1 DeviceEventInfo = GetEventInfoNormalized(((EventLogBaseItron)eventLog).IdEvent, logSrc);
            if (DeviceEventInfo != null)
            {
                CharacterizeEvent(meterEvent, DeviceEventInfo);
            }
            else
            {
                //Old event management, without shared events dictionary
                switch (logSrc)
                {
                    case LogSource.standard:
                        {
                            EventLogItron specificEvent = (EventLogItron)eventLog;
                            meterEvent.HexEvento = specificEvent.IdEvent.ToString("X4", System.Globalization.CultureInfo.InvariantCulture);
                            if (Modello == ITRON_Type.R2_CELL)
                            {
                                EgId.EInfo einfo = GallusCIGEventDescription(specificEvent.IdEvent);
                                meterEvent.Descrizione = einfo.description;
                                meterEvent.InizioFine = einfo.fase;
                                meterEvent.GlobalID = einfo.globalID;
                            }
                            else
                            {
                                meterEvent.InfoAggiuntive1 = SetInfoAggiuntive1(specificEvent);
                                EgId.EInfoBase einfo = GallusEventDescription(specificEvent.IdEvent);
                                meterEvent.Descrizione = einfo.description;
                                meterEvent.InizioFine = einfo.fase;
                            }
                        }
                        break;
                    case LogSource.metrological:
                        {
                            EventLogItron specificEvent = (EventLogItron)eventLog;
                            meterEvent.InfoAggiuntive1 = SetInfoAggiuntive1(specificEvent);
                            if (Modello == ITRON_Type.R2_CELL)
                            {
                                EgId.EInfo einfo = GallusCIGEventDescription(specificEvent.IdEvent);
                                meterEvent.HexEvento = specificEvent.IdEvent.ToString("X4", System.Globalization.CultureInfo.InvariantCulture);
                                meterEvent.Descrizione = einfo.description;
                                meterEvent.InizioFine = einfo.fase;
                                meterEvent.GlobalID = einfo.globalID;
                            }
                            else
                            {
                                meterEvent.HexEvento = "CCC";
                                EgId.EInfoBase einfo = GallusEventDescription(0xCCC);
                                meterEvent.Descrizione = $"{einfo.description}: {specificEvent.IdEvent}";
                                meterEvent.InizioFine = einfo.fase;
                            }
                        }
                        break;
                    case LogSource.communication:
                        {
                            // ISMP_GPRS_Event_Log                      ISMP_GPRS_ParamChange_Log
                            //Date_Time             OCTETSTRING         Date_Time               OCTETSTRING         eventLog.DateTime
                            //Modem device status   BITSTRING           Modem device status     BITSTRING           eventLog.Status
                            //Event Counter         UNSIGNED16          ParamLog Counter        UNSIGNED16          eventLog.Counter
                            //user                  UNSIGNED16          user                    UNSIGNED16          eventLog.User
                            //Event ID              UNSIGNED16          Param_ID                UNSIGNED16          eventLog.IdEvent
                            //Event Status          UNSIGNED8           Old value               CHOICE              eventLog.OldValue
                            EventLogItronGallusModemEve specificEvent = (EventLogItronGallusModemEve)eventLog;
                            meterEvent.HexEvento = specificEvent.IdEvent.ToString("X4", System.Globalization.CultureInfo.InvariantCulture);
                            if (Modello == ITRON_Type.R2_CELL)
                            {
                                EgId.EInfoBase einfo = GallusNEWEventDescription(specificEvent.IdEvent);
                                meterEvent.Descrizione = einfo.description;
                            }
                            else
                            {
                                EgId.EInfoBase einfo = GallusEventDescription(specificEvent.IdEvent);
                                meterEvent.Descrizione = einfo.description;
                            }
                            meterEvent.InfoAggiuntive1 = string.Empty;
                            meterEvent.InfoAggiuntive2 += " - Progressive: #" + specificEvent.Counter.ToString();
                            try
                            {
                                meterEvent.InizioFine = _stEvento[CosemHexStringToByte(specificEvent.OldValue)];
                            }
                            catch (Exception)
                            {
                                LoggerManager.Error("ID {0} - Invalid value for EventStartEnd");
                                meterEvent.InizioFine = EventStartEnd.Errore;
                            }
                        }
                        break;
                    case LogSource.commparameter:
                        {
                            EventLogItronGallusModemEve specificEvent = (EventLogItronGallusModemEve)eventLog;
                            meterEvent.HexEvento = "BBB";
                            EgId.EInfoBase einfo = GallusEventDescription(0xBBB);
                            meterEvent.Descrizione = $"{einfo.description}: {specificEvent.IdEvent}";
                            meterEvent.InfoAggiuntive1 = string.Format("Old value: {0}", specificEvent.OldValue);
                            meterEvent.InfoAggiuntive2 += " - Progressive: #" + specificEvent.Counter.ToString();
                            meterEvent.InizioFine = einfo.fase;
                        }
                        break;
                    default:
                        throw new FormatException($"Log source {logSrc} not implemented yet");
                }
            }

            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return false;
            lme.Add(meterEvent);
            return true;
        }

        private string SetInfoAggiuntive1(EventLogItron specificEvent)
        {
            return "Tot_Vb = " + ((specificEvent.Tot_Vb > 0) ? (specificEvent.Tot_Vb / 1000.0).ToString("F3", System.Globalization.CultureInfo.InvariantCulture) : "n/a");
        }

        protected EgId.EInfo GallusCIGEventDescription(ushort id)
        {
            EgId.EInfo Result;
            if (EventDescriptors.GallusCIGEventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        protected EgId.EInfoBase GallusEventDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.GallusEventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        protected EgId.EInfoBase GallusNEWEventDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.GallusNEWEventDescription.TryGetValue(id, out Result))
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
