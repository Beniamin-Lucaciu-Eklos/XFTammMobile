using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspp4WatertechDataManagerTnv : DlmsUniTsPxxDataManagerTnv
    {
        public DlmsUniTspp4WatertechDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone) { }

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            base.ProcessDati(sr, Dtm);
            CheckValidMeterInfo(sr.MeterInfo);
        }

        /*
         * Come da mail di Umberto del 04-03-2021,
            Cerco di rispondere brevemente:
            	Le norme non indicano se il timestamp dell’archivio giornaliero debba essere quello di fine o di inizio
            	Il contatore WaterTech ha come “timestamp” del record giornaliero il valore di “inizio giorno gas”
            	Esempio
                	Il giorno 2021-01-18 alle 18:11:38 si troverà come ultimo record il valore seguente
                	Tempo unix: 1610859600 (0x6003C450)
                	Che corrisponde a domenica 17 gennaio 2021 06:00:00 GMT+01:00
         */
        public override void GetDeviceTimeInterval(DataHelper.Period dbPeriod, DaysInterval daysInterval, out DateTime tsStart, out DateTime tsEnd)
        {
            base.GetDeviceTimeInterval(dbPeriod, daysInterval, out tsStart, out tsEnd);
            tsStart = tsStart.AddDays(-1);
            tsEnd = tsEnd.AddDays(-1);
        }

        /*Sempre in riferimento alla mail di Umberto */
        protected override DateTime FixTimeStamp(DlmsDataManagerHelper.DlmsProfileElement elemento, DateTime dttimeStamp)
        {
            return dttimeStamp.AddDays(1);
        }

        /// <summary>
        /// Siccome i Missing Days sono calcolati in base alla richiesta fatta e questa è stata spostata di un giorno in dietro, allora devo ripristinare
        /// i valori corretti
        /// </summary>
        /// <param name="lp"></param>
        /// <param name="dtBeginRequest_R"></param>
        /// <param name="dtEndRequest_R"></param>
        protected override void CreateMissingDaysFromRequest(DlmsProfileElement element, List<DlmsObjectInfo.DlmsDataParameter> lp, out DateTime dtBeginRequest_R, out DateTime dtEndRequest_R)
        {
            base.CreateMissingDaysFromRequest(element, lp, out dtBeginRequest_R, out dtEndRequest_R);
            dtBeginRequest_R = dtBeginRequest_R.AddDays(1);
            dtEndRequest_R = dtEndRequest_R.AddDays(1);
        }

        /// <summary>
        /// In Watertech hanno interpretato l'etichetta del Timestamp in maniera originale: giorno di riferimento anziché istante di lettura (ma allora perchè anche l'ora?)
        /// Usato da NB-IoT
        /// </summary>
        /// <param name="compactFrame"></param>
        /// UpdateCompactFrameForCustomPushes
        protected override void UpdateCompactFrameForCustomPushes(CompactFrames.DataPush compactFrame)
        {
            if (compactFrame?.DailyReading?.Length > 0)
            {
                //Il timestamp è stato convertito in ora remota, per evitare errori nel giorno di cambio DST
                // occorre ripassare in UTC e poi modificare il timestamp
                for (int i = 0; i < compactFrame?.DailyReading.Length; i++)
                {
                    DateTime TimestampUtc = BaseTime.ConvertRemoteToUTC(compactFrame.DailyReading[i].EndOfGasDayTimestamp);
                    TimestampUtc += TimeSpan.FromDays(1);
                    compactFrame.DailyReading[i].EndOfGasDayTimestamp = BaseTime.ConvertUTCToRemoteTime(TimestampUtc);
                }
            }
        }

        /// <summary>
        /// La versione Watertech ha il CellId doublelongunsigned (come versione 1) ma solo 4 elementi come versione 0
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="oResult"></param>
        /// <returns></returns>
        protected override bool StoreGsmDiagnosticExtraV0(IStrategyResult sr, object oResult)
        {
            try
            {
                if (sr.InternalInfo.NetMonitoring == null)
                    sr.InternalInfo.NetMonitoring = new NetworkMonitoring();

                DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;

                sr.InternalInfo.NetMonitoring.CellId = (uint)oVector[0].value;
                sr.InternalInfo.NetMonitoring.LocationID = (ushort)oVector[1].value;
                byte SignalStrength = (byte)oVector[2].value;
                if (SignalStrength != 99)
                    sr.InternalInfo.NetMonitoring.SignalQuality = RadioLevel.ConvertCSQ(SignalStrength);
                byte Ber = (byte)oVector[3].value;
                if (Ber < 8)
                    sr.InternalInfo.NetMonitoring.Ber = Ber;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got Cell_Info V0: cell_ID {sr.InternalInfo.NetMonitoring.CellId}; location_ID {sr.InternalInfo.NetMonitoring.LocationID};" +
                   $" signal_quality {sr.InternalInfo.NetMonitoring.SignalQuality} dBm; ber {sr.InternalInfo.NetMonitoring.Ber}");

                return true;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error(Ex.Message);
                return false;
            }
        }

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            return GetEventDescription_12(id, logSrc);
        }

        protected override void updateOutputState(bool outputState, IStrategyResult sr)
        {
            //Attenzione: Questa estrazione segue le indicazioni riportate nella versione 11 e 12 del blue book in cui True significa Utenza CONNESSA. 
            //Che nel caso del gas corrisponde a valvola aperta. Per questo chiamo il metodo base che usa la logica del Blue Book 10 (con logica inversa
            //per il gas) passandogli il booleano invertito.
            base.updateOutputState(!outputState, sr);
        }
    }
}
