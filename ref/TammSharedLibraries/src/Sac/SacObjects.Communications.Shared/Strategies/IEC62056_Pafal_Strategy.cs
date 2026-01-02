using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class IEC62056_Pafal_Strategy : IEC62056Strategy
    {
        //protected new const int MAX_MONTHS_STORED = 1;

        public IEC62056_Pafal_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new IEC62056_Pafal_DataManager(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
            MAX_MONTHS_STORED = 1;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.BaseDevice);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            try
            {
                bool someDataCollected = false;

                AskForPeriodicData(sr, ref someDataCollected);

                //if (anagrafica.FST == "P")
                //{
                //    AskForMeterConfigurationParameters(sr, ref someDataCollected);
                //}

                sr.Bookmark = BookMarks.Clock;
                GestoreClock.AdjustClock(sr, Policy, false);

                if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                {
                    //Device Status (diagnostic)
                    //AskValue(sr.IDTLT, DlmsObjectId.Diagnostic_longformat, DlmsAttributeId.Attr2, out retVal); // 00000...

                    //Gestione semplificata degli eventi
                    someDataCollected |= AskEventLogs(sr);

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
                LoggerManager.Debug($"ID {IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"ID {IDTLT} - Exception {ex.Message}", ex);
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }

            // sr.CommunicationResult has priority over CommunicationResult
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        /// <summary>
        /// Seconda  possibilità di estrare il timestamp giusto per i PAFAL
        /// </summary>
        /// <param name="ReadOut"></param>
        /// <returns></returns>
        protected override DateTime ExtractTimeStampSecondChance(IEC62056_DataManager.tReadOut ReadOut, int LastBilling)
        {

            // Il Pafal ha la data del periodo di fatturazione in questo formato: 0.1.2*11(1180601000000)
            // Il primo carattere potrebbe essere l'ora legale.

            string s = ReadOut.GetBillingPar(_DataManager.READOUT_BILLINGDATE.Address, 0, LastBilling);

            if ((s == null) || (s == ""))
            {
                return DateTime.MinValue;
            }
            s = s.Substring(1, s.Length - 1) + "0";

            return _DataManager.ExtractTimeStamp(s);
        }

        protected override void GetTimeLimitsForDailyRequest(DateTime dt, out DateTime dtStart, out DateTime dtEnd)
        {
            ////Commento del 25/09/2014 Perché viene aggiunta un'ora? Con le prove che sto facendo così non mi pare funzionare
            ////dtStart = dt.Date.AddHours(1);
            ////dtEnd = dt.Date + new TimeSpan(1, 1, 0, 0);
            ////Provo a forzare invece le istruzioni che vanno bene con il dispositivo di Terni
            //dtStart = dt.Date;
            //dtEnd = dt.Date.AddDays(1);

            // Commento del 06/02/2017
            // Dipende dalla data per la quale si ricavno le trace
            // se e' un orario DST estivo va bene la richiesta 
            // dtStart = dt.Date;
            // dtEnd = dt.Date.AddDays(1);
            // altrimenti, non si capisce perche', e' necessario lo shift in avanti di un'ora sulla richiesta
            // e risponde con i dati del giorno voluto
            // N.B. da vedere come gestire i due giorni di cambio ora
            if (dt.IsDaylightSavingTime())
            {
                dtStart = dt.Date;
                dtEnd = dt.Date.AddDays(1);
            }
            else
            {
                dtStart = dt.Date.AddHours(1);
                dtEnd = dt.Date + new TimeSpan(1, 1, 0, 0);
            }
        }

    }
}
