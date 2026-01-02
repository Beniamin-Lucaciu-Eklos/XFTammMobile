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
    public class Dlms_Levertech_DataManager : Dlms_DataManager
    {
        public DateTime LastMeasuredDay;

        /* Values Scaler */
        public double CT_Value = 1.0;

        /* Mul by 4 to get energy (KWh) from 15 min periodic value */
        static double? DBase15_Adjust(double? value) { return value * 4; }

        static DlmsProfileElement Billing_ProfileElement = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Electric_Dbase_Billing, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,           OutType.None,         DlmsDataType.DateTime),
                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,       OutType.Tot_EP,       DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,    OutType.Tot_EPexp,    DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,    OutType.Tot_EQInd,    DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf, OutType.Tot_EQexpInd, DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.PiccoPotAtt_pf,  OutType.PiccoPotAtt,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.None,            OutType.None,         DlmsDataType.DoubleLongUnsigned),
                });

        static DlmsProfileElement DBase15_ProfileElement = new DlmsProfileElement(DataHelper.Period.QuarterHour, DlmsObjectId.LoadProfileRecordingPeriod1, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,           OutType.None,         DlmsDataType.DateTime),
                    new CapturedEntityDescriptor(OutType.EP_15,           OutType.EP_15,        DlmsDataType.DoubleLongUnsigned, DBase15_Adjust),
                    new CapturedEntityDescriptor(OutType.EPexp_15,        OutType.EPexp_15,     DlmsDataType.DoubleLongUnsigned, DBase15_Adjust),
                    new CapturedEntityDescriptor(OutType.EQInd_15,        OutType.EQInd_15,     DlmsDataType.DoubleLongUnsigned, DBase15_Adjust),
                    new CapturedEntityDescriptor(OutType.EQexpInd_15,     OutType.EQexpInd_15,  DlmsDataType.DoubleLongUnsigned, DBase15_Adjust),
                });

        public Dlms_Levertech_DataManager(TimeZoneHelper.Zone remoteZone, DateTime installationDay, string KPDR)
            : base()
        {
            BaseTime = new TimeZoneHelper(TimeZoneHelper.OFG_STANDARD_ELE, remoteZone, true);
            ActualLogSources.Insert(DlmsObjectId.EventLog1_ACTARIS, LogSource.standard);
            ActualDBases.Add(Billing_ProfileElement);
            ActualDBases.Add(DBase15_ProfileElement);

            LastMeasuredDay = BaseTime.ConventionalNow.Date.AddDays(-1); /* default value */

            /* Il codice seguente funzionava in ambiente pre-PES4, adesso non funziona più
             * Non sapendo esistono clienti che lo usano preferisco non perderci tempo e rimuovere l'eventuale lettura dei dati storici
             * Se fosse necessario andrebbe introdotto l'utilizzo della LastTime su TM

            /* Check if we can re-get the last TraceMeasures day, and save is its value for later use.
            DateTime end = BaseTime.ConventionalNow.Date;
            DateTime start = end.AddDays(-TraceMeasures.MaxDaysStored);
            if (start < installationDay)
                start = installationDay;
            if (start < TraceMeasures.Instance.GetOldestTimestamp(KPDR, OutType.EP_15))
            {
                /* There is at least one Trace Measure element (after DTI) 
                DaysIntervalsCollection missingDays = TraceMeasures.Instance.GetMissings(KPDR, OutType.EP_15, start, end);
                if (missingDays.CountDays > 0)
                    /* There is at least one complete missing day 
                    LastMeasuredDay = missingDays.YoungestMissing;
            }
            */
        }

#region Event Log =======================================================================================================

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            EventLog eventLog = new EventLog();
            try
            {
                XmlNodeList xmlElementsList = nodeStructure.SelectNodes("*");
                eventLog.DateTime = CosemOctetStringToDateTime(xmlElementsList[0].Attributes[0].Value);
                eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                eventLog.IdEvent = CosemHexStringToUshort(xmlElementsList[1].Attributes[0].Value);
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
            meterEvent.SourceQueue = (int)logSrc;
            meterEvent.DataEvento = eventLog.DateTime;
            meterEvent.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(eventLog.DateTime);
            meterEvent.HexEvento = eventLog.IdEvent.ToString("X2", CultureInfo.InvariantCulture);
            meterEvent.InizioFine = LeverTechEvent.EventStartEndInfo(eventLog.IdEvent);
            meterEvent.Descrizione = LeverTechEvent.EventDescription(eventLog.IdEvent);
            meterEvent.GlobalID = LeverTechEvent.EventGlobalID(eventLog.IdEvent);
            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return false;
            lme.Add(meterEvent);
            return true;
        }

        #endregion

        /* Adjust the CT rate and eventually set the ForceWriting flag. */
        protected override void ReadingsAggregation(IStrategyResult sr)
        {
            MeasuresContainer.ForEach(measure => measure.Valore *= CT_Value);
            base.ReadingsAggregation(sr);
            foreach (MeterTrace mt in sr.Trace)
            {
                if (mt.ReferenceDate == LastMeasuredDay || mt.ReferenceDate == BaseTime.ConventionalNow.Date)
                    mt.ForceWriting = true; 
            }
        }

        private static class LeverTechEvent
        {
            private static Dictionary<int, EgId.EInfoBase> _diz = new Dictionary<int, EgId.EInfoBase>();
            private static void Insert(int i, string desc, EventStartEnd phase, int? globID)
            {
                _diz.Add(i, new EgId.EInfoBase(desc, phase));
            }
            public static string EventDescription(int iEventId)
            {
                EgId.EInfoBase sAppo;
                if (!_diz.TryGetValue(iEventId, out sAppo))
                {
                    return "[UNKNOWN EVENT]";
                }
                return sAppo.description;
            }
            public static EventStartEnd EventStartEndInfo(int iEventId)
            {
                EgId.EInfoBase sAppo;
                if (!_diz.TryGetValue(iEventId, out sAppo))
                {
                    return EventStartEnd.NonDefinito;
                }
                return sAppo.fase;
            }
            public static int? EventGlobalID(int iEventId)
            {
                EgId.EInfoBase sAppo;
                if (!_diz.TryGetValue(iEventId, out sAppo))
                {
                    return -1;   //* -1 is used to mark an UNKNOWN EVENT   */
                }
                return sAppo.globalID;
            }
            static LeverTechEvent()
            {
                // TODO : Aggiungi i GLOBALID dopo aver aggiunto le costanti all'EventHelper
                /* Standard Log */
                Insert(1, "Power Down", EventStartEnd.Inizio, null);
                Insert(2, "Power Up", EventStartEnd.Fine, null);
                Insert(3, "Daylight saving time enabled or disabled", EventStartEnd.NonDefinito, null);
                Insert(4, "Clock adjusted(old date / time)", EventStartEnd.NonDefinito, null);
                Insert(5, "Clock adjusted(new date/ time)", EventStartEnd.NonDefinito, null);
                Insert(6, "Clock invalid", EventStartEnd.NonDefinito, null);
                Insert(7, "Replace Battery", EventStartEnd.NonDefinito, null);
                Insert(8, "Battery voltage low", EventStartEnd.NonDefinito, null);
                Insert(9, "Passive TOU activated", EventStartEnd.NonDefinito, null);
                Insert(10, "Error register cleared", EventStartEnd.NonDefinito, null);
                Insert(11, "Alarm register cleared", EventStartEnd.NonDefinito, null);
                Insert(12, "Program memory error", EventStartEnd.NonDefinito, null);
                Insert(13, "RAM  error", EventStartEnd.NonDefinito, null);
                Insert(14, "NV memory error", EventStartEnd.NonDefinito, null);
                Insert(15, "Watchdog error", EventStartEnd.NonDefinito, null);
                Insert(16, "Measurement system error", EventStartEnd.NonDefinito, null);
                Insert(17, "Firmware ready for activation", EventStartEnd.NonDefinito, null);
                Insert(18, "Firmware activated", EventStartEnd.NonDefinito, null);
                Insert(19, "Passive TOU programmed", EventStartEnd.NonDefinito, null); // Change of tariff shift times has occurred
                Insert(20, "Succesfull selfcheck after Firmware update", EventStartEnd.NonDefinito, null);
                Insert(21, "Succesful Power Down", EventStartEnd.NonDefinito, null);
                Insert(22, "MD_Reset", EventStartEnd.NonDefinito, null);
                Insert(23, "Meter Error", EventStartEnd.NonDefinito, null);
                Insert(24, "Data Readout", EventStartEnd.NonDefinito, null); //  Indicates that the meter have been read out
                Insert(255, "Event Log Cleared", EventStartEnd.NonDefinito, null);

                /* Fraud Log */
                Insert(40, "Terminal cover removed", EventStartEnd.Inizio, null);
                Insert(41, "Terminal cover closed", EventStartEnd.Fine, null);
                Insert(42, "Strong DC field detected", EventStartEnd.Inizio, null);
                Insert(43, "Strong DC field no more detected", EventStartEnd.Fine, null);
                Insert(44, "Meter cover removed", EventStartEnd.Inizio, null);
                Insert(45, "Meter cover closed", EventStartEnd.Fine, null);
                Insert(46, "Login failed", EventStartEnd.NonDefinito, null);
                Insert(47, "Meter parameterization ", EventStartEnd.NonDefinito, null);
                Insert(48, "Global key(s) changed", EventStartEnd.NonDefinito, null);
                Insert(49, "Decryption authentication failure", EventStartEnd.NonDefinito, null);
                Insert(50, "Replay attack", EventStartEnd.NonDefinito, null);

                /* Control Log */
                Insert(60, "Manual disconnection", EventStartEnd.Inizio, null);
                Insert(61, "Manual connection", EventStartEnd.Fine, null);
                Insert(62, "Remote disconnection", EventStartEnd.Inizio, null);
                Insert(63, "Remote connection", EventStartEnd.Fine, null);
                Insert(64, "Local disconnection", EventStartEnd.Inizio, null);
                Insert(69, "Local connection", EventStartEnd.Fine, null);
                Insert(65, "Limiter threshold exceeded", EventStartEnd.NonDefinito, null);
                Insert(66, "Limiter threshold ok", EventStartEnd.NonDefinito, null);
                Insert(67, "Limiter threshold changed", EventStartEnd.NonDefinito, null);
                Insert(68, "Disconnect/Reconnect failure", EventStartEnd.NonDefinito, null);
                Insert(71, "Supervision monitor 1 threshold ok", EventStartEnd.NonDefinito, null);
                Insert(72, "Supervision monitor 2 threshold exceeded", EventStartEnd.NonDefinito, null);
                Insert(73, "Supervision monitor 2 threshold ok", EventStartEnd.NonDefinito, null);
                Insert(74, "Supervision monitor 3 threshold exceeded", EventStartEnd.NonDefinito, null);
                Insert(75, "Supervision monitor 3 threshold ok", EventStartEnd.NonDefinito, null);

                /* Power Net Log */
                Insert(76, "Undervoltage L1", EventStartEnd.NonDefinito, null);
                Insert(77, "Undervoltage L2", EventStartEnd.NonDefinito, null);
                Insert(78, "Undervoltage L3", EventStartEnd.NonDefinito, null);
                Insert(79, "Overvoltage L1", EventStartEnd.NonDefinito, null);
                Insert(80, "Overvoltage L2", EventStartEnd.NonDefinito, null);
                Insert(81, "Overvoltage L3", EventStartEnd.NonDefinito, null);
                Insert(82, "Missing voltage L1", EventStartEnd.NonDefinito, null);
                Insert(83, "Missing voltage L2", EventStartEnd.NonDefinito, null);
                Insert(84, "Missing voltage L3", EventStartEnd.NonDefinito, null);
                Insert(85, "Voltage L1 normal", EventStartEnd.NonDefinito, null);
                Insert(86, "Voltage L2 normal", EventStartEnd.NonDefinito, null);
                Insert(87, "Voltage L3 normal", EventStartEnd.NonDefinito, null);
                Insert(88, "Phase sequence reversal", EventStartEnd.NonDefinito, null);
                Insert(89, "Missing neutral", EventStartEnd.NonDefinito, null);
                Insert(90, "Bypass Start", EventStartEnd.NonDefinito, null);

                /* Manufacturer Log (Inserire i vari "END" come controparti degli stardard sopra?)*/
                Insert(200, "Long power down", EventStartEnd.NonDefinito, null);
                Insert(201, "L1 undervotage end", EventStartEnd.NonDefinito, null);
                Insert(202, "L2 undervotage end", EventStartEnd.NonDefinito, null);
                Insert(203, "L3 undervotage end", EventStartEnd.NonDefinito, null);
                Insert(204, "L1 overvotage end", EventStartEnd.NonDefinito, null);
                Insert(205, "L2 overvotage end", EventStartEnd.NonDefinito, null);
                Insert(206, "L3 overvotage end", EventStartEnd.NonDefinito, null);
                Insert(207, "L1 Missing voltage end", EventStartEnd.NonDefinito, null);
                Insert(208, "L2 Missing voltage end", EventStartEnd.NonDefinito, null);
                Insert(209, "L3 Missing voltage end", EventStartEnd.NonDefinito, null);
                Insert(210, "Voltage unbalance start", EventStartEnd.Inizio, null);
                Insert(211, "Voltage unbalance stop", EventStartEnd.Fine, null);
                Insert(212, "Current unbalance start", EventStartEnd.Inizio, null);
                Insert(213, "Current unbalance stop", EventStartEnd.Fine, null);
                Insert(214, "Over current L1 start", EventStartEnd.Inizio, null);
                Insert(218, "Over current L1 end", EventStartEnd.Fine, null);
                Insert(215, "Over current L2 start", EventStartEnd.Inizio, null);
                Insert(219, "Over current L2 end", EventStartEnd.Fine, null);
                Insert(216, "Over current L3 start", EventStartEnd.Inizio, null);
                Insert(220, "Over current L3 end", EventStartEnd.Fine, null);
                Insert(217, "Over current total start", EventStartEnd.Inizio, null);
                Insert(221, "Over current total end", EventStartEnd.Fine, null);
                Insert(222, "Energy reverse start", EventStartEnd.Inizio, null);
                Insert(226, "Energy reverse end", EventStartEnd.Fine, null);
                Insert(223, "Current reverse L1 start", EventStartEnd.Inizio, null);
                Insert(227, "Current reverse L1 end", EventStartEnd.Fine, null);
                Insert(224, "Current reverse L2 start", EventStartEnd.Inizio, null);
                Insert(228, "Current reverse L2 end", EventStartEnd.Fine, null);
                Insert(225, "Current reverse L3 start", EventStartEnd.Inizio, null);
                Insert(229, "Current reverse L3 end", EventStartEnd.Fine, null);
                Insert(230, "Low PF start", EventStartEnd.Inizio, null);
                Insert(231, "Low PF end", EventStartEnd.Fine, null);
                Insert(232, "Front cover open", EventStartEnd.Inizio, null);
                Insert(233, "Front cover closed", EventStartEnd.Fine, null);
                Insert(235, "Bypass end", EventStartEnd.NonDefinito, null);
                Insert(237, "Phase sequence reversal end", EventStartEnd.NonDefinito, null);
            }
        }
    }
}
