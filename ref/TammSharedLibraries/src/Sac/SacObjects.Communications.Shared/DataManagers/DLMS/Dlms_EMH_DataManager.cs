using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_EMH_DataManager : Dlms_DataManager
    {
        readonly DlmsProfileElement EMHQuarter_ProfileElement = new DlmsProfileElement(DataHelper.Period.QuarterHour, DlmsObjectId.LoadProfileRecordingPeriod1, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,                OutType.None,         DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo,     OutType.None,         DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.EP_15,                OutType.EP_15,        DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQInd_15,             OutType.EQInd_15,     DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQexpCap_15,          OutType.EQexpCap_15,  DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EPexp_15,             OutType.EPexp_15,     DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQCap_15,             OutType.EQCap_15,     DlmsDataType.DoubleLong,         DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQexpInd_15,          OutType.EQexpInd_15,  DlmsDataType.DoubleLong,         DecimateUnitConverter)
                });

        readonly DlmsProfileElement EMHBilling_ProfileElement = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing_Period_EMH, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,                OutType.None, DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.Parametri,            OutType.DFA,  DlmsDataType.Unsigned),               //Counter
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,                OutType.DFA, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,             OutType.DFA, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,             OutType.DFA, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_pf,             OutType.DFA, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf,          OutType.DFA, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_pf,          OutType.DFA, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.EMaxP_m,              OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),                 
                    new CapturedEntityDescriptor(OutType.EMaxPexp_m,           OutType.DFA, 1, DlmsDataType.DoubleLong, DecimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                    new CapturedEntityDescriptor(OutType.None,                 OutType.None,  DlmsDataType.DoubleLong),
                });

       
        readonly DateTime DTI;



        public Dlms_EMH_DataManager(DateTime dti)
            : base()
        {
          
            BaseTime = new TimeZoneHelper(TimeZoneHelper.OFG_STANDARD_ELE, TimeZoneHelper.Zone.West_Europe_Standard_Time, true);    //Mezzanotte

            ActualLogSources.Insert(DlmsObjectId.EventLog1, LogSource.standard);
            ActualDBases.Add(EMHQuarter_ProfileElement);
            ActualDBases.Add(EMHBilling_ProfileElement);
            base.validity_for_missing_values = ValidityCheck.Ok;
            DTI = dti;
        }

        #region Data validation ===============================================================================================

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            if (obisId == DlmsObjectId.LoadProfileRecordingPeriod1)
                return CheckValidita15_EMH(status);
            return base.CheckRecordValidity(obisId, status);
        }
        protected ValidityCheck CheckValidita15_EMH(byte[] status)
        {
           // "[0] A fatal device error exists (legally relevant error)"
           //" [1] Power reserve of the device clock is exhausted"

            if (((status[0] & 0x01) != 0) ||   //  A fatal device error exists
                ((status[0] & 0x02) != 0)      //  Power reserve of the device clock is exhausted             
                )
                return ValidityCheck.Invalid;
            // Se decidiamo di introdurre dei flag che indicano
            // il power down è qui che vanno messi.
            return ValidityCheck.Ok;
        }
          

        protected override List<MeasureDescriptor> AutoEstrazioneValori(CapturedEntityDescriptor[] elemento, XmlNodeList nodeList, DateTime dtTimeStamp_R, ValidityCheck vStato)
        {
            if (vStato == ValidityCheck.SkipSavingForBug)
            {
                //In questo caso c'è stato un power up e la misura non c'è
                return new List<MeasureDescriptor>(0);
            }
            //Se il timestamp non è un multiplo di 15 minuti vuol dire che è un power down (se è valida).
            //Traslo il timestamp al quarto d'ora successivo per facilitare l'analisi successiva 
            if (vStato == ValidityCheck.Ok)
                TraslaMisuraSeNonQuartoraria(ref dtTimeStamp_R);
            return base.AutoEstrazioneValori(elemento, nodeList, dtTimeStamp_R, vStato);
        }

        /// <summary>
        /// Approssima il timestamp al quarto d'ora per eccesso
        /// Capita in caso di di Power Down
        /// </summary>
        /// <param name="dt_PD">timestamp da approssimare</param>
        private void TraslaMisuraSeNonQuartoraria(ref DateTime dt_PD)
        {
            long ts = (dt_PD.TimeOfDay.Ticks % TimeSpan.FromMinutes(15).Ticks);

            if (ts >= TimeSpan.FromSeconds(1).Ticks)
            {
                long minuti_del_giorno = 15 * ((dt_PD.TimeOfDay.Ticks / TimeSpan.FromMinutes(15).Ticks) + 1);
                dt_PD = new DateTime(dt_PD.Year, dt_PD.Month, dt_PD.Day) + TimeSpan.FromMinutes(minuti_del_giorno);
            }
        }

       
        /// <summary>
        /// Recupera i dati registrati al momento del giorno di inizio DST
        /// </summary>
        /// <param name="dt_D">Timestamp del Device</param>
        /// <returns>Timestamp Remoto</returns>
        protected override DateTime TimeConversionError(DateTime dt_D)
        {
            //Se la data è inesistente è il campione delle ore 2 con valori validi 
            if (!BaseTime.Device.IsInvalidTime(dt_D))
                return DateTime.MinValue;
            dt_D += TimeSpan.FromHours(1);
            DateTime dt_R = BaseTime.ConvertDeviceToRemoteTime(dt_D);
            return dt_R - TimeSpan.FromHours(1);
        }

        #endregion

        protected override void FilterXmlPostProcessUnit(ref DlmsProfileElement elemento, ref XmlDocument docXmlResponse)
        {           
            SetCorrectScaler(elemento);
        }
        
        #region DbaseBilling ==================================================================================================


        protected override List<MeasureDescriptor> ClearNotRequestedMeasures(List<MeasureDescriptor> lTmp, DlmsPostProcessUnit ppu)
        {
            //L'EMH non gestisce l'accesso selettivo per i dati di fatturazione ma restituisce sempre tutti i periodi che possiede
            //quindi devono essere cancellati quelli che non sono all'interno della richiesta effettuata perchè sicuramente già acquisiti

            if (ppu.Request.ObjectId != DlmsObjectId.Dbase_Billing_Period_EMH)
                return lTmp;

            DateTime dtBeginRequest_R = BaseTime.ConvertDeviceToRemoteTime(DateTime.Parse(ppu.Request.lParamList[0].value));
            DateTime dtEndRequest_R = BaseTime.ConvertDeviceToRemoteTime(DateTime.Parse(ppu.Request.lParamList[1].value));

            List<MeasureDescriptor> result = lTmp.Where(t => IsInRange(t.Timestamp_R, dtBeginRequest_R, dtEndRequest_R)).ToList();

            return result;
        }

        private bool IsInRange(DateTime Timestamp, DateTime Start, DateTime Stop)
        {
            if (Timestamp >= Start && Timestamp <= Stop)
                return true;
            else
                return false;
        }


        #endregion

        #region Dbase15 =======================================================================================================

        protected override void AcquireMeasures(IEnumerable<MeasureDescriptor> news)
        {
            MeasuresContainer.AddRange(news);
        }

        // Per l'EMH sommiamo i valori che hanno lo stesso timestamp perchè generati da un set del clock
        protected override void Insert(MeasureDescriptor item, MeterTrace mt, int n)
        {
            mt.Check[n] = (mt.Check[n] == ValidityCheck.Invalid) ? ValidityCheck.Invalid : item.Check;
            mt.Values[n] += item.Valore;
        }


        /// <summary>
        /// Se il timestamp è maggiore dell'ora attuale significa che è la curva del giorno attuale chiesta con comando
        /// </summary>
        /// <param name="Grandezza"></param>
        /// <param name="Timestamp"></param>
        /// <param name="DTNow"></param>
        /// <returns></returns>
        protected override MeasureDescriptor InsertMeasure(OutType Grandezza, OutType GrandezzaTM, DateTime Timestamp, DateTime DTNow)
        {
            ValidityCheck Val = (GrandezzaTM == OutType.DFA) ? ValidityCheck.Null : validity_for_missing_values;
            if (Timestamp > DTNow)
                Val = ValidityCheck.Null;
            return new MeasureDescriptor() { Check = Val, Grandezza = Grandezza, Timestamp_R = Timestamp };
        }

        public override bool ForceMerge(DateTime dt)
        {
            return (dt.Date == DTI.Date);
        }

        #endregion

        #region Event Log =====================================================================================================

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            //Tipica struttura degli eventi per EMH:
            //<Structure Qty = "0003" > 
            //     < OctetString Value = "07E7090F050D3818FF007880" />  Time
            //     < DoubleLongUnsigned Value = "00000040" />           error code object
            //     < Bool Value = "00" />                               ????  Dal manuale: Following this document, also the LSB of the error code is captured separately in data type Boolean.
            //</ Structure >
            // error code potrebbe contenere più eventi, ad esempio potrebbe valere 8020  ->  evento 8000 + evento 0020
            EventLog eventLog = new EventLog();
            try
            {
                XmlNodeList xmlOctetStringList = nodeStructure.SelectNodes("OctetString/@Value");
                string DataStamp = xmlOctetStringList[0].Value;
                if (DataStamp.Substring(1, 1) == "F")
                    return null;
                eventLog.DateTime = CosemOctetStringToDateTime(DataStamp);
                eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);
                eventLog.IdEvent = CosemHexStringToUshort(nodeStructure.SelectSingleNode("DoubleLongUnsigned/@Value").Value);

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

            //IdEvent potrebbe avere più bit alzati e quindi vanno separati ed inseriti entrambe. Se non si separassero la GetInfo restituirebbe una
            //descrizione generica

            List<uint> EventiSeparati = new List<uint>();
            uint m = 1;
            for (int i = 0; i < 32; i++)
            {
                if ((eventLog.IdEvent & m) != 0)
                    EventiSeparati.Add(eventLog.IdEvent & m);
                m = m << 1;
            }

            if (EventiSeparati.Count == 0)
            {
                //E' arrivato zero? Lo tratto come un normale evento
                EventiSeparati.Add(0);
            }

            bool Insert = false;

            foreach (uint Code in EventiSeparati)
            {
                //Le descrizioni degli eventi DLMS sono le stesse di quelli IEC e quindi utiliziamo lo stesso mapper
                DeviceEventInfoV1 item = DeviceEventsMapper.GetInfo(Costruttore.EMH, (int)Code, MdmDeviceEventQueue.NonMetrological);

                MeterEvent meterEvent = FillEventShared(item, eventLog, lme, logSrc);
                if (!lme.Contains(meterEvent))
                {
                    lme.Add(meterEvent);
                    Insert = true;
                }                   
            }

            return Insert;
        }





        #endregion
    }
}
