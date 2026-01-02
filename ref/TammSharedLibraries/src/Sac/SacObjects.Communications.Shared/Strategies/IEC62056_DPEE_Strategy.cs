using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class IEC62056_DPEE_Strategy : IEC62056Strategy
    {
        //protected new const int MAX_MONTHS_STORED = 15;

        public IEC62056_DPEE_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            try
            {
                BaseDataMan = new IEC62056_DPEE_DataManager(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - {1}", anagrafica.IDTLT, ex.Message);
            }

            MAX_MONTHS_STORED = 1;
            // Temporary to allow a smooth transaction to meter readings
            bUseMeterReadings = true;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.BaseDevice);
            try
            {
                sr.IDTLT = anagrafica.IDTLT;
                sr.CommMode = communicationMode;

                if (sr.CommunicationResult != MeterCommunicationResult.OK_OK)
                    return sr;

                bool someDataCollected = false;

                #region Adjust Clock and TMZ
                //La login verrà fatta solo se occorrerà fare il set del clock
                sr.Bookmark = BookMarks.Clock;
                GestoreClock.AdjustClock(sr, Policy, false);

                #endregion


                //Gestione semplificata degli eventi
                //someDataCollected |= AskEventLogs(sr);

                if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                {

                    someDataCollected |= AskDbase15(sr);

                    SendCommands(sr);

                    someDataCollected |= AskDbaseBilling(sr); //<<Lasciare per ultima perchè occorre passare in modalità ReadOut per estrarre i valori di Fatturazione
                }
                else
                {
                    SetCommunicationResultForCallWithParameters(sr);
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Debug("ID {0} - Terminating strategy: {1}", anagrafica.IDTLT, ex.Message);
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("ID {0} - Exception {1}", anagrafica.IDTLT, ex.Message, ex);
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }

            // sr.CommunicationResult has priority over CommunicationResult
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        //valori negativi di offset significano periodi precedenti
        protected override int GetBillingIndex(int iIdBilling, int offset)    //Per DPEE l'ultimo billing registrato ha sempre indice 1
        {
            return 1 - offset;
        }

        protected override void GetTimeLimitsForDailyRequest(DateTime dt, out DateTime dtStart, out DateTime dtEnd)
        {
            dtStart = dt.Date;  //Simone (commento del 8/7/13): non andrebbero aggiunti i 15' classici per la curva quartoraria? (come nel metodo base)
            dtEnd = dt.Date.AddDays(1);
        }

        protected override string ExtractValue(string sAnswer, IEC62056Command cAddress)
        {
            if (sAnswer.StartsWith("ER"))
                return null;
            string[] sTemp = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            if (sTemp.Length == 0)
                return null;
            return sTemp[0];
        }

        // Overload richiesto. Il 12 in coda alla richiesta non gli piace.
        protected override bool AddDailyLoadProfile(ref IStrategyResult sr, DateTime dt, ref int currentNumberOfDays)
        {
            LoggerManager.Debug("ID {0} - Asking DBase15 for day {1:d}", sr.IDTLT, dt);

            DateTime dtStart, dtEnd;
            GetTimeLimitsForDailyRequest(dt, out dtStart, out dtEnd);

            string sFormatString = _DataManager.COMMAND_DBASE15.DateFormat;
            string sData = string.Format("{0:" + sFormatString + "};{1:" + sFormatString + "}", dtStart, dtEnd);
            string sAnswer = _Protocol.ExecuteRead(_DataManager.COMMAND_DBASE15, sData);
            if (sAnswer == null)
            {
                LoggerManager.Warn("ID {0} - Error receiving DBase data", sr.IDTLT);
                return false;
            }

            if (!sAnswer.EndsWith("(ERROR)"))   //L'intenzione è di beccare le risposte vuote per non contarle tra le letture avvenute
                currentNumberOfDays++;

            _DataManager.ElementsForPostProcess.Add(new IEC62056PostProcessDbUnit(_DataManager.COMMAND_DBASE15.Address, sData, sAnswer));     //Le risposte vuote faranno generare trace con validatori null
            return true;
        }

        protected override DateTime CreateMissedTimestamp()
        {
            return new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);  //Primo del mese corrente
        }

        /// <summary>
        /// Imposta nel meter l'orario e la data se necessario
        /// </summary>
        /// <param name="dt">Nuovo orario da impostare</param>
        /// <returns></returns>
        protected override bool SetDeviceClock(ClockValue cv)
        {
            string sDateTime;
            //Il registro è:  0.9.4 com W1
            //Il formato è:   yymmddFHHMMSS
            // F è il flag per l'ora legale ma non è usato dal contatore (dal manuale)
            // ma siccome il tecnico DPEE nella sua prova ha usato sempre 0 facciamo anche noi così
            string F = "0"; // (cv.IsLegal) ? "1" : "0";
            sDateTime = cv.When.ToString("yyMMdd") + F + cv.When.ToString("HHmmss");

            return SetDeviceClock(sDateTime);

        }

    }
}
