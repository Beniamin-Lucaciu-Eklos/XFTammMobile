using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsItronIsmpDataManagerTnv : DlmsItronDataManagerTnv
    {
        protected readonly static DlmsProfileElement ItronIsmpDay_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
        {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vb,
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),    // DlmsParameter.Vm,
                    new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,  DlmsDataType.DoubleLongUnsigned,-3),     //DlmsParameter.Tot_Vb,
                    new CapturedEntityDescriptor(OutType.Tot_Vm_g,         OutType.Tot_Vm_g,  DlmsDataType.DoubleLongUnsigned,-3),    // DlmsParameter.Tot_Vm (con italgas),
                    new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned,-3),    // DlmsParameter.Tot_VmAl,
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

        public DlmsItronIsmpDataManagerTnv()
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
            LoggerManager.Debug($"ID {sr.IDTLT} - Got start of conventional gas day: {sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour}");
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
                ConfigParameters.Tb = Math.Round(temp + 273.15, 2);
                LoggerManager.Debug($"ID {sr.IDTLT} - Got Tb_reference: {ConfigParameters.Tb}:0.0");
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Got exception Tb_reference: {ex.Message}");
                return false;
            }
        }


        #endregion

        #region Trace validation ================================================================================================
        //NOTA: Enumerati non più usati, lasciati per chiarezza sul significato dei bit
        //[Flags]
        //private enum Status0 : byte
        //{                                                       // Diagnostica ricavata dal documento ISMP_DLMS_COSEM_Delta_CorusCIG.pdf
        //    Generic_severe_condition = 0x01,                    // che sembra il più recente
        //    Volume_conversion_algorithm_failure = 0x02,
        //    Clock_synchronization_failure = 0x04,
        //    ReservedBit3 = 0x08,
        //    Mode1 = 0x10,
        //    Mode2 = 0x20,
        //    Tamper_Alarm_Metrology_Cover = 0x40,
        //    Tamper_Alarm_Battery_Cover = 0x80,
        //}

        //[Flags]
        //private enum Status1 : byte
        //{
        //    Metrological_event_register_full = 0x01,
        //    ReservedBit9 = 0x02,
        //    ReservedBit10 = 0x04,
        //    ReservedBit11 = 0x08,
        //    ReservedBit12 = 0x10,
        //    ReservedBit13 = 0x20,
        //    ReservedBit14 = 0x40,
        //    ReservedBit15 = 0x80,
        //}

        protected override ValidityCheck CheckStatusForDbaseDay(BitArray status)
        {
            //Byte 0 -----------------------------------------------------------------------------------------------------------------------------
            //byte byFailure = (byte)(Status0.Generic_severe_condition | Status0.Volume_conversion_algorithm_failure | Status0.Clock_synchronization_failure | Status0.Tamper_Alarm_Battery_Cover | Status0.Tamper_Alarm_Metrology_Cover);
            //if ((status[0] & byFailure) != 0)
            if (status[0] || status[1] || status[2] || status[4] || status[6] || status[3] || status[5])
                return ValidityCheck.Invalid;

            //Byte 1 -----------------------------------------------------------------------------------------------------------------------------
            //byte byFailure1 = (byte)(Status1.Metrological_event_register_full);
            //if ((status[1] & byFailure1) != 0)
            if (status[8])
                return ValidityCheck.Invalid;

            return ValidityCheck.Ok;
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, BitArray status)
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
            LoggerManager.Debug($"ID {sr.IDTLT} - Setting diagnostics = 0x{sr.InternalInfo.DiagnosticaRidotta:X2}");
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

        #region Events

        protected override void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            EventLogItron eventLog = new EventLogItron();
            try
            {
                DlmsValueAndType[] receivedValues = (DlmsValueAndType[])dlmsValueAndType.value;
                eventLog.DateTime = CosemOctetStringToClockValueDate((byte[])receivedValues[0].value);
                eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                eventLog.Status = (BitArray)receivedValues[1].value;  //Controllare se mettere in littleEndian
                eventLog.IdEvent = (ushort)receivedValues[2].value;
                eventLog.User = (ushort)receivedValues[3].value;
                eventLog.Tot_Vb = (uint)receivedValues[4].value;

                if (receivedValues.Length > 5)
                {
                    if ((receivedValues[5].dlmsDataType != DlmsDataType.NullData) && (((DlmsValueAndType[])(((DlmsValueAndType[])dlmsValueAndType.value)[5].value)).Length > 0))
                    {
                        DlmsValueAndType[] structNodes = (DlmsValueAndType[])receivedValues[5].value;
                        eventLog.ObisCode = Encoding.ASCII.GetString((byte[])structNodes[0].value);
                        if (structNodes.Length >= 3)
                        {
                            eventLog.OldValue = Encoding.ASCII.GetString((byte[])structNodes[1].value);
                            eventLog.NewValue = Encoding.ASCII.GetString((byte[])structNodes[2].value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error while extracting event logs: {ex.Message}");
            }
            eventLogs.Add(eventLog);
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = new MeterEvent();
            EventLogItron specificEvent = (EventLogItron)eventLog;

            meterEvent.DataEvento = eventLog.DateTime;
            meterEvent.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(eventLog.DateTime);

            meterEvent.InfoAggiuntive1 = "Tot_Vb = " + ((specificEvent.Tot_Vb > 0) ? millime(specificEvent.Tot_Vb) : "n/a");
            meterEvent.InfoAggiuntive2 = string.Format($"User={specificEvent.User}");
            meterEvent.SourceQueue = (int)logSrc;

            DeviceEventInfoV1 EventInfo = GetEventInfoNormalized(specificEvent.IdEvent, logSrc);
            if (EventInfo != null)
            {
                CharacterizeEvent(meterEvent, EventInfo);
                meterEvent.HexEvento = eventLog.IdEvent.ToString("X", CultureInfo.InvariantCulture);
            }
            else
            {
                LoggerManager.Error($"ID {eventLog.IdEvent} - No event info found for event ID {specificEvent.IdEvent} in log source {logSrc}");
            }

            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return false;
            lme.Add(meterEvent);
            return true;
        }

        protected static string millime(uint value)
        {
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

        #endregion Events
    }
}
