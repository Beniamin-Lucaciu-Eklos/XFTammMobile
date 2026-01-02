using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketPfModSlimSgRxStrategy : Ctrv8SocketIgsRxStrategy
    {
        //Questo in realtà non serve perchè questa strategia è riservata agli apparati FIORENTINI_MODUSSLIM_SG che sono gestiti solo
        //in TSG, e quindi dobbiamo SEMPRE fare la strategia per Smartgrid. Però lo metto perchè chissà che in futuro questi stessi
        //apparati (che poi altro non sono che dei TECLAB GENIUS SLIM) non debbano essere gestiti anche per lo smartMetering.
        private readonly bool ForSmartGrid = true;

        public CtrV8SocketPfModSlimSgRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8PfModslimsgDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode/*, forSmartGrid*/);

            waitForEndSessionAnswer = false; //qui e' necessario perche' nella classe CTRBaseStrategy e' a true
        }

        protected override void AskForMissingTotalizers(CtrObj grandezza, byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            //In smartgrid non servono i totalizzatori. Quindi se arriva qualche trace con i totalizzatori mancanti non importa.
            if (ForSmartGrid)
                return;

            base.AskForMissingTotalizers(grandezza, byChannel, passw, when, sr);
        }

        #region Verifica della presenza della misura nelle TraceMeasureLastTime per gestione degli IGS (e suoi derivati) in SmartGrid

        protected override DateTime GetEarlierDayToBeRequested()
        {
            //Limito le richieste agli ultimi 20 giorni perchè nella traceMeasureLastTime si
            //verifica la presenza del dato solo per gli ultimi 20 giorni. Da prove fatte
            //abbiamo visto che se si richiede da -70 giorni come avviene usualmente nel CTR 
            //in alcuni casi il meter potrebbe rimanere indietro.
            return DateTime.Today.AddDays(-21);
        }

        protected override bool CheckForDailyTracePresence(OutType physicalQuantity, DateTime startDate, int days)
        {
            if (ForSmartGrid)
                return CheckForDailyTracePresenceLastTime(physicalQuantity, startDate, days);
            return base.CheckForDailyTracePresence(physicalQuantity, startDate, days);
        }

        protected bool CheckForDailyTracePresenceLastTime(OutType physicalQuantity, DateTime startDate, int days)
        {
            DateTime lastReadTimeStamp = anagrafica.Parameters.GetLastTimestampReadFromLog(physicalQuantity);
            return startDate <= lastReadTimeStamp;
        }

        protected override bool CheckForMonthlyMeasurePresence(OutType physicalQuantity, DateTime when)
        {
            if (ForSmartGrid)
                return CheckForMonthlyMeasurePresenceLastTime(physicalQuantity, when);
            return base.CheckForMonthlyMeasurePresence(physicalQuantity, when);
        }

        protected bool CheckForMonthlyMeasurePresenceLastTime(OutType physicalQuantity, DateTime when)
        {
            DateTime firstDayOfMonth = new DateTime(when.Year, when.Month, 1);
            DateTime lastDayOfMonth = firstDayOfMonth.AddDays(DateTime.DaysInMonth(firstDayOfMonth.Year, firstDayOfMonth.Month) - 1);
            DateTime lastReadTimeStamp = anagrafica.Parameters.GetLastTimestampReadFromLog(physicalQuantity);
            return lastDayOfMonth <= lastReadTimeStamp;
        }

        protected override bool CheckForMeasurePresence(OutType physicalQuantity, DateTime when)
        {
            if (ForSmartGrid)
                return CheckForMeasurePresenceLastTime(physicalQuantity, when);
            return base.CheckForMeasurePresence(physicalQuantity, when);
        }

        protected bool CheckForMeasurePresenceLastTime(OutType physicalQuantity, DateTime when)
        {
            OutType outTypeToSearch = DataHelper.GetOutTypeForSingleSample(physicalQuantity);
            if (outTypeToSearch == OutType.None)
            {
                LoggerManager.Warn($"Can't find SingleSample type for {physicalQuantity}");
                outTypeToSearch = physicalQuantity;
            }
            DateTime lastReadTimeStamp = anagrafica.Parameters.GetLastTimestampReadFromLog(outTypeToSearch);

            //Nella TraceMeasureLastTime viene salvato l'orario del campione più recente (spero)
            //ossia l'orario del giorno a OFG. Ma "when" è una data, ossia è alla mezzanotte, pertanto nel caso di
            //curva oraria, se la ultima curva letta era quella del giorno X-1, il campione del giorno X alle 00 è
            //già presente nel database, quindi la richiesta mi dice che il giorno X è presente anche se in realtà
            //è presente solo il giorno X-1. Per risolvere il problema, nel caso di richiesta di grandezze orarie, 
            //(e quartorarie), per capire se il giorno X è presente devo vedere se è presente il campione del 
            //giorno X alle ore OFG + il periodo di campionamento. Ossia in caso di traces orarie devo verificare
            //che sia presente il campione delle 7:00, mentre in caso di quatorarie devo verificare che siapresente
            //il campione delle 6:15 

            TimeSpan period = DataHelper.GetSamplePeriod(physicalQuantity);
            double totalMinutes = period.TotalMinutes;
            if ((totalMinutes > 0) && (totalMinutes <= 60))
            {
                when = when.AddHours(anagrafica.OFGC).Add(period);
            }
            return when <= lastReadTimeStamp;
        }

        #endregion Verifica della presenza della misura nelle TraceMeasureLastTime per gestione degli IGS (e suoi derivati) in SmartGrid

        #region Correzione della lista degli oggetti da chiedere per SmartGrid

        //Adesso che la portata misurata è gestita anche in TSG. Commento il metodo custom in modo 
        //che venga chiesta anche la Qm_1h.
        ////protected override void customIdsCorrection(CTRObjectLists objectListsToQuery)
        ////{
        ////    if (forSmartGrid)
        ////    {
        ////        objectListsToQuery.clear();
        ////        objectListsToQuery.addCtrObjToTraceCHList(CTRObj.P_h);
        ////        objectListsToQuery.addCtrObjToTraceCHList(CTRObj.T_h);
        ////        objectListsToQuery.addCtrObjToTraceCHList(CTRObj.Qb_h);
        ////    }
        ////}
        #endregion Correzione della lista degli oggetti da chiedere per SmartGrid

        public override void OffLineExecute(IStrategyResult sr)
        {
            base.OffLineExecute(sr);

            //Questo non dovrebbe servire perchè le singleSample derivano dalla MeterTrace
            //e le meterTrave vengono inserite solo se non sono già presenti
            StrategyHelper.RemoveAlreadyKnownSamples(anagrafica, sr);

            //Aggiorno il dizionario delle TmLastTime della anagrafica in cache con le date dei SingleSamples rimasti
            StrategyHelper.UpdateTmLastTimeWithSamples(anagrafica, sr, true);
        }
    }
}
