using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Dlms_UNITS_DataManager.CompactFrames;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;


namespace SACObjects.Communications.DataManagers.DLMS
{
    public class DlmsPP4EdmiNbiotDataManager : Dlms_UNITSpxx_DataManager
    {
        public DlmsPP4EdmiNbiotDataManager(TimeSpan OFG, TimeZoneHelper.Zone Zona)
        : base(OFG, Zona)
        {
            ActualLogSources.Insert(DlmsObjectId.EventLogMetEdmi, LogSource.metrological_alarm); 
        }

        #region Estrazioni ------------------------------------------------------------------------


        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            sr.MeterInfo.VF = string.Join(".", ((byte[])oResult).Select(b => b.ToString()));
            return true;
        }

        protected override bool StoreCustomEvent(object listEve, IStrategyResult sr)
        {
            List<DataPush.EdmiEvent> EdmiEve = (List<DataPush.EdmiEvent>)listEve;
            if (EdmiEve.Count > 0)
            {
                List<MeterEvent> lme = new List<MeterEvent>();
                foreach (var item in EdmiEve)
                {
                    UNITS_GdMEventLog tmp = new UNITS_GdMEventLog
                    {
                        DateTime = BaseTime.ConvertUTCToRemoteTime(item.EventTimestamp.Value),
                        Diagnostic = 0,
                        IdEvent = (ushort)item.EventCode.Value
                    };
                    //ReservedBit & MoreDataAvailable
                    FillStrategyResultWithEvent(tmp, lme, LogSource.metrological_alarm);
                }
                sr.AlarmEvent.AddRange(lme);
            }

            return true;
        }

        protected MeterEvent BuildUNITSEventMet(EventLog eventLog, LogSource logSrc)
        {
            MeterEvent meterEvent = new MeterEvent();
            UNITS_GdMEventLog specificEvent = (UNITS_GdMEventLog)eventLog;

            meterEvent.DataEvento = specificEvent.DateTime;
            meterEvent.ProgressivoEvento = specificEvent.Counter;
            meterEvent.HexEvento = specificEvent.IdEvent.ToString("X2", System.Globalization.CultureInfo.InvariantCulture);
            meterEvent.SourceQueue = (int)logSrc;

            EgId.EInfoBase EventInformation = GetEventDescription(specificEvent.IdEvent, logSrc);
            meterEvent.Descrizione = EventInformation.description;
            meterEvent.InizioFine = EventInformation.fase;
            meterEvent.GlobalID = EventInformation.globalID;

            return meterEvent;
        }

        #endregion

        #region Eventi ----------------------------------------------------------------------------

        protected override bool Store_Events(IStrategyResult sr, LogSource src, object[] vResult)
        {
            foreach (object item in vResult)
            {
                //[ Reserved bit ][ More Data Available bit ][ Timestamp (17 bits) ][ Event code (13 bits) ]
                //The timestamp is relative to the push time in the packet, i.e. seconds before the push.
                //Example:
                //1E0C501B = 0001 1110 0000 1100 0100 0000 0010 0100
                //Reserved: 0
                //More data available: 0
                //Timestamp: 61538 seconds before push = 17h 5m 38s before the push = Dec 11 18:57:24 EST 2019
                //Event code: 0x101B = EVENT_BATTERY_TAMPER_LATCHED
                if (item is object[])
                {
                    try
                    {
                        object[] x = item as object[];
                        MeterEvent me = new MeterEvent();
                        me.DataEvento = BaseTime.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime((UInt32)x[0]));
                        me.ProgressivoEvento = (UInt16)x[2];
                        UInt16 id = (byte)x[1];
                        me.HexEvento = (id).ToString("X2");
                        me.SourceQueue = (int)src;
                        me.InfoAggiuntive1 = (((UInt32)x[4]) / 1000).ToString("F3");

                        EgId.EInfoBase EventInformation = GetEventDescription(id, src);
                        me.Descrizione = EventInformation.description;
                        me.InizioFine = EventInformation.fase;
                        me.GlobalID = EventInformation.globalID;
                        sr.Events.Add(me);
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT} - Exception extracting {src} event: {ex.Message}");
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Error extracting {src} events");
                }
            }
            return true;
        }

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.Edmi_Nbiot_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

       
        #endregion
    }
}
