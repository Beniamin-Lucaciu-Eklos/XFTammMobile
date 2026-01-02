using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_Itron_Ismp_DataManager : Dlms_Itron_DataManager
    {
        protected readonly static DlmsProfileElement ItronIsmpDay_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
        {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vb,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vm,
                    new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),     //DlmsParameter.Tot_Vb,
                    new CapturedEntityDescriptor(OutType.Tot_Vm_g,         OutType.Tot_Vm_g,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),    // DlmsParameter.Tot_Vm (con italgas),
                    new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),    // DlmsParameter.Tot_VmAl,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tot_VmAl_F1,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tot_VmAl_F2,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Tot_VmAl_F3,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.Float32),               // DlmsParameter.QbMax,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.QbMax_hour
        });
        //protected readonly static DBasess.ProfileElement ItronIsmpBilling_ProfileElement = new DBasess.ProfileElement(DBasess.Period.Billing, DlmsObjectId.Dbase_Billing, new CapturedEntityDescriptor[]
        //{
        //            new CapturedEntityDescriptor(OutType.Clock,            OutType.None, DlmsDataType.OctetString),
        //            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None, DlmsDataType.BitString),
        //            new CapturedEntityDescriptor(OutType.Tot_Vm_pf,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),
        //            new CapturedEntityDescriptor(OutType.Tot_Vcor_f1,      OutType.DFA,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),
        //            new CapturedEntityDescriptor(OutType.Tot_Vcor_f2,      OutType.DFA,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),
        //            new CapturedEntityDescriptor(OutType.Tot_Vcor_f3,      OutType.DFA,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),
        //            new CapturedEntityDescriptor(OutType.Tot_Vb_pf,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),
        //            new CapturedEntityDescriptor(OutType.Tot_Vme_pf,       OutType.DFA,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),
        //            new CapturedEntityDescriptor(OutType.Tot_Ve_f1,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),
        //            new CapturedEntityDescriptor(OutType.Tot_Ve_f2,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),
        //            new CapturedEntityDescriptor(OutType.Tot_Ve_f3,        OutType.DFA,  DlmsDataType.DoubleLongUnsigned,MillimateUnitConverter),
        //            new CapturedEntityDescriptor(OutType.None,             OutType.None, DlmsDataType.LongUnsigned),               // Tariff table ID
        //});

        public Dlms_Itron_Ismp_DataManager()
            : base()
        {
            ActualDBases = new DlmsDBasess();
            ActualDBases.Add(ItronIsmpDay_ProfileElement);
            // Si è deciso di non chiedere il billing in quando il meter ha in memoria solo il valore di un mese, tanto abbiamo i totalizzatori giornalieri
            //ActualDBases.Add(ItronIsmpBilling_ProfileElement);  
        }

        #region Store Object

        //Conventionalhourgasday
        protected override bool Store_ConventionalGasDayStart(IStrategyResult sr, object oResult)
        {
            sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = ((byte[])oResult)[0];
            LoggerManager.Debug("ID {0} - Got start of conventional gas day: {1}", sr.IDTLT, sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour);
            return true;
        }

        //CCbatteryremain
        // Da scommentare se ITRON ci fornisce informazioni diverse sulla durata della batteria
        //protected override bool Store_CCbatteryremain(IStrategyResult sr, object oResult)
        //{
        //    UInt16 retValUShort = (UInt16)oResult;
        //    sr.MeterInfo.BatteryCharge2 = (double)retValUShort * 5.0 * 365.0 * 24.0 / 10000.0; //Ipotesi che al 100% duri 5 anni da verificare su Ismp
        //    LoggerManager.Debug("ID {0} - Got converter battery estimated residual time: {1} hours", sr.IDTLT, sr.MeterInfo.BatteryCharge2);
        //    return true;
        //}

        protected override bool Store_Tb_reference(IStrategyResult sr, object oResult)
        {
            ConfigParametersGroup ConfigParameters = GetSrConfigParameters(sr);
            if (ConfigParameters == null)
                return false;
            try
            {
                double temp = Convert.ToDouble(oResult);
                ConfigParameters.Tb = Math.Round(temp + 273.15,2);
                LoggerManager.Debug("ID {0} - Got Tb_reference: {1:0.0}", sr.IDTLT, ConfigParameters.Tb);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("ID {0} - Got Tb_reference: {1}", sr.IDTLT,ex.Message);
                return false;
            }
        }


        #endregion

        #region Trace validation ================================================================================================
        [Flags]
        private enum Status0 : byte
        {                                                       // Diagnostica ricavata dal documento ISMP_DLMS_COSEM_Delta_CorusCIG.pdf
            Generic_severe_condition = 0x01,                    // che sembra il più recente
            Volume_conversion_algorithm_failure = 0x02,
            Clock_synchronization_failure = 0x04,
            ReservedBit3 = 0x08,
            Mode1 = 0x10,
            Mode2 = 0x20,
            Tamper_Alarm_Metrology_Cover = 0x40,
            Tamper_Alarm_Battery_Cover = 0x80,
        }

        [Flags]
        private enum Status1 : byte
        {
            Metrological_event_register_full = 0x01,               
            ReservedBit9 = 0x02,
            ReservedBit10 = 0x04,
            ReservedBit11 = 0x08,
            ReservedBit12 = 0x10,
            ReservedBit13 = 0x20,
            ReservedBit14 = 0x40,
            ReservedBit15 = 0x80,          
        }

        protected override ValidityCheck CheckStatusForDbaseDay(byte[] status)
        {
            //Byte 0 -----------------------------------------------------------------------------------------------------------------------------
            byte byFailure = (byte)(Status0.Generic_severe_condition | Status0.Volume_conversion_algorithm_failure | Status0.Clock_synchronization_failure | Status0.Tamper_Alarm_Battery_Cover | Status0.Tamper_Alarm_Metrology_Cover);
            if ((status[0] & byFailure) != 0)
            {
                return ValidityCheck.Invalid;
            }
            //Byte 1 -----------------------------------------------------------------------------------------------------------------------------
            byte byFailure1 = (byte)(Status1.Metrological_event_register_full);
            if ((status[1] & byFailure1) != 0)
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
                    return CheckStatusForDbaseDay(status);  //Serve? 
                case DlmsObjectId.Dbase_Day:
                    return CheckStatusForDbaseDay(status);               
            }
            return base.CheckRecordValidity(obisId, status);
        }

        #endregion

        protected override IEnumerable<MeasureDescriptor> AggregateTotalsByBand(IEnumerable<MeasureDescriptor> readings)
        {
            return readings;
        }

        #region Post Process

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            base.ProcessDati(sr, Dtm);
            CheckValidMeterInfo(sr.MeterInfo);
        }

        protected override void ProcessDiag(IStrategyResult sr)
        {
            LoggerManager.Debug("ID {0} - Setting diagnostics = 0x{1:X2}", sr.IDTLT, sr.InternalInfo.DiagnosticaRidotta);
            sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList(sr.InternalInfo.DiagnosticaRidotta, IsmpDiagnostic));
        }

        static readonly MeterDiag?[] IsmpDiagnostic = new MeterDiag?[] {
            MeterDiag.Allarme_generico,         //01    Bit 0 Generic severe condition
            MeterDiag.Allarme_generico,         //02    Bit 1 Volume conversion algorithm failure
            MeterDiag.Disallineamento_clock,    //04    Bit 2 clock synchronization failure
            null,                               //08
            null,                               //10
            null,                               //20
            MeterDiag.Allarme_generico,         //40    Bit 6 Tamper Alarm - Metrology Cover
            MeterDiag.Allarme_generico          //80    Bit 7 Tamper Alarm - Battery cover
        };

        #endregion

        #region Log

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

                if (xmlElementsList.Count > 5)
                    if ((xmlElementsList[5].Name != "NullData") && (xmlElementsList[5].Attributes[0].Value != "0000"))
                    {
                        eventLog.ObisCode = string.Format("({0}){1}", xmlElementsList[5].ChildNodes[0].Name, xmlElementsList[5].ChildNodes[0].Attributes[0].Value);
                        if (xmlElementsList[5].ChildNodes.Count >= 3)    // Andrebbe gestita meglio perchè potrebbero esserci più valori all'interno delle structure
                        {
                            eventLog.OldValue = string.Format("({0}){1}", xmlElementsList[5].ChildNodes[1].Name, xmlElementsList[5].ChildNodes[1].Attributes[0].Value);
                            eventLog.NewValue = string.Format("({0}){1}", xmlElementsList[5].ChildNodes[2].Name, xmlElementsList[5].ChildNodes[2].Attributes[0].Value);
                        }
                    }
            }
            catch (Exception ex)
            {
                LoggerManager.GetInstance().Write(string.Format("Error while extracting event logs: {0}", ex.Message), LoggerLevel.Error, LoggerType.TextFile, ex);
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
            meterEvent.HexEvento = eventLog.IdEvent.ToString("X2", CultureInfo.InvariantCulture); //Forse "X4"

            meterEvent.InfoAggiuntive1 = "Tot_Vb = " + ((specificEvent.Tot_Vb > 0) ? millime(specificEvent.Tot_Vb) : "n/a");
            meterEvent.InfoAggiuntive2 = string.Format("User={0}", specificEvent.User);
            meterEvent.SourceQueue = (int)logSrc;
            switch (logSrc)
            {
                case LogSource.standard://Event_Log_MID  
                    {                                          
                        EgId.EInfoBase einfo = IsmpEventDescription(specificEvent.IdEvent);
                        meterEvent.Descrizione = einfo.description;                      
                        meterEvent.InizioFine = einfo.fase;
                        meterEvent.GlobalID= einfo.globalID;
                    }
                    break;
                case LogSource.metrological: //Event_Log_Met(param)
                    {
                        EgId.EInfoBase einfo = IsmpParameterDescription(specificEvent.IdEvent);
                        if (specificEvent.ObisCode==null)
                            meterEvent.Descrizione = string.Format("{0}: Parameter change", einfo.description);
                        else
                            meterEvent.Descrizione = string.Format("{0}: Parameter change in {1}: from {2} to {3}", einfo.description, specificEvent.ObisCode, specificEvent.OldValue, specificEvent.NewValue);
                        meterEvent.InizioFine = einfo.fase;
                        meterEvent.GlobalID = einfo.globalID;                                              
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

        protected static string millime(uint value) {
            try
            {
                double d_p = (double)value;
                d_p = d_p / 1000.0;
                return d_p.ToString("F3", CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                return "ERRORE";
            }
        }

        // Descrizione ID Eventi ########################################################

        protected EgId.EInfoBase IsmpEventDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.IsmpEventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        protected EgId.EInfoBase IsmpParameterDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.IsmpParameterDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        // Descrizione ID Parametri #####################################################
     

        #endregion
    }
}
