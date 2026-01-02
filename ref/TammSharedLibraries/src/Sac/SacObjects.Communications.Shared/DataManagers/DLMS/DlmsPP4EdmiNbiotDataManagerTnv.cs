using System;
using System.Collections.Generic;
using System.Linq;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using static SACObjects.Communications.DataManagers.DlmsUniTsDataManagerTnv.CompactFrames;

namespace SACObjects.Communications.DataManagers.DLMS
{
    public class DlmsPP4EdmiNbiotDataManagerTnv : DlmsUniTsPxxDataManagerTnv 
    {
        public DlmsPP4EdmiNbiotDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona)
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
                    UniTsGdmEventLog tmp = new UniTsGdmEventLog();
                    tmp.DateTime = BaseTime.ConvertUTCToRemoteTime(item.EventTimestamp.Value);
                    tmp.Diagnostic = 0;
                    tmp.IdEvent = (ushort)item.EventCode.Value;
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
            UniTsGdmEventLog specificEvent = (UniTsGdmEventLog)eventLog;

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
