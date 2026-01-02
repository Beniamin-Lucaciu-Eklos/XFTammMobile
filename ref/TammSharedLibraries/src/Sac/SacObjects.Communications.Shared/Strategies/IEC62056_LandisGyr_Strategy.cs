using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class IEC62056_LandisGyr_Strategy : IEC62056Strategy
    {

        public IEC62056_LandisGyr_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            try
            {
                BaseDataMan = new IEC62056_LandisGyr_DataManager(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
            }
            catch (Exception ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - {ex.Message}");
            }

            MAX_MONTHS_STORED = PersistentStoreGlobals.MEASURE_RANGE_MAX_MONTHS_STORED;
            // Temporary to allow a smooth transaction to meter readings
            bUseMeterReadings = true;


        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.BaseDevice);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            try
            {
                if (sr.CommunicationResult != MeterCommunicationResult.OK_OK)
                    return sr;

                DiscardInBuffer();

                bool someDataCollected = false;

                #region clock

                sr.Bookmark = BookMarks.Clock;
                GestoreClock.AdjustClock(sr, Policy, false);

                #endregion

                if (ExecuteNormalStrategy)  //Per evitare di leggere misure nel caso di direttiva anonima
                {
                    AskForPeriodicData(sr, ref someDataCollected);

                    someDataCollected |= AskEventLogs(sr);
                    someDataCollected |= AskDbase15(sr);

                    SendCommands(sr);

                    someDataCollected |= AskDbaseBilling(sr); //<<Lasciare per ultima perchè occorre passare in modalità ReadOut per estrarre i valori di Fatturazione            
                }
                else
                {
                    SetCommunicationResultForCallWithParameters(sr);
                }
                if (!someDataCollected)
                {
                    LoggerManager.Info("ID {0} - No new data acquired", anagrafica.IDTLT);
                }
            }
            catch (Iec62056ExecuteCommandException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - {ex.Message}");
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Exception {ex.Message}");
            }

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Strategy terminated for {executeResult}");
                sr.CommunicationResult = executeResult;
            }

            return sr;
        }


        #region clock
        protected override DateTime GetDeviceClock()
        {
            string retValData;
            retValData = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_DATETIME, string.Empty);
            if (retValData == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Date object invalid or not received, unable to adjust clock");
                return DateTime.MinValue;
            }
            string retValOra;


            // Risposta = C001(221102132932003)   -> retValData=221102132932003
            if (retValData.Length == 15)
            {
                retValOra = retValData.Substring(6, 6);
                retValData = retValData.Substring(0, 6);
            }
            else
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Date object invalid or not received, unable to adjust clock");
                return DateTime.MinValue;
            }

            DateTime dtGiorno = _DataManager.ExtractDate(retValData);
            if (dtGiorno == DateTime.MinValue)
                return DateTime.MinValue;

            TimeSpan tsOrario = _DataManager.ExtractTime(retValOra);
            if (tsOrario == TimeSpan.MinValue)
                return DateTime.MinValue;

            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Detected device date time: {tsOrario:T} {dtGiorno:d}");
            return dtGiorno + tsOrario;
        }

        /// <summary>
        /// Imposta nel meter l'orario e la data se necessario
        /// </summary>
        /// <param name="dt">Nuovo orario da impostare</param>
        /// <returns></returns>
        protected override bool SetDeviceClock(ClockValue cv)
        {
            string sDateTime = cv.When.ToString("yyMMddHHmmssfff");

            return SetDeviceClock(sDateTime);
        }

        #endregion

        protected override void GetTimeLimitsForDailyRequest(DateTime dt, out DateTime dtStart, out DateTime dtEnd)
        {
            dtStart = dt.Date.AddMinutes(15);  //00:15  consumi tra le 00:00 e le 00:15
            dtEnd = dt.Date.AddDays(1);        //00:00  consumi tra le 23:15 e le 00:00
        }

        protected override string GetLimits(DateTime dt)
        {
            //Es (12211020000;12211030000;12)
            //sFormatString  =  "1yyMMddHHmmss" con ora legale altrimenti "0yyMMddHHmmss"
            DateTime dtStart, dtEnd;
            GetTimeLimitsForDailyRequest(dt, out dtStart, out dtEnd);
            string FirstChar = dt.IsDaylightSavingTime() ? "1" : "0";
            string sFormatString = FirstChar + _DataManager.COMMAND_DBASE15.DateFormat.Substring(1);
            return string.Format("{0:" + sFormatString + "};{1:" + sFormatString + "};12", dtStart, dtEnd);
        }


        protected override string ExtractValue(string sAnswer, IEC62056Command cAddress)
        {
            //Esempio di lettura del DataTime: C001(221107101939001)
            if (sAnswer.StartsWith("ER"))
                return null;
            if (!sAnswer.Contains("(") || !sAnswer.Contains(")"))
                return null;
            string[] sTemp = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            if (sTemp.Length == 0)
                return null;
            return sTemp[1];
        }

        protected override string GetData(DateTime dtSelectiveAccessStart, string sFormat)
        {
            return string.Format("{0:" + sFormat + "};{1:" + sFormat + "}", dtSelectiveAccessStart, DateTime.Now);
        }

        /// <summary>
        /// Cerca tutti i periodi di fatturazione e ritorna i relativi indici
        /// </summary>
        /// <param name="Readout"></param>
        /// <returns></returns>
        public override int[] FindAllBilling(IEC62056_DataManager.tReadOut Readout)
        {
            // Il Landis ha solo un periodo di fatturazione. il relativo indice si trova chiedendo il BILLINGCOUNTER
            string s = Readout.GetPar(_DataManager.READOUT_BILLINGCOUNTER);
            int[] result = new int[] { int.Parse(s) };
            return result;
        }

        protected override string GetBillingDate(IEC62056_DataManager.tReadOut ReadOut, int iIndexPostfix)
        {
            try
            {
                string BillingDate = ReadOut.GetPar(_DataManager.READOUT_BILLINGDATE);  //(22-11-01)
                string BillingTime = ReadOut.GetPar(_DataManager.READOUT_BILLINGTIME);  //(00:00)
                                                                                        //Formato standard: 0221101000000
                                                                                        //Il primo carattere, come al solito, indica se l'ora è legale (1) o solare (0). Per semplicità lascio sempre a 0, non dovrebbe influire.
                string[] data = BillingDate.Split(new char[] { '-' });
                string[] time = BillingTime.Split(new char[] { ':' });
                return $"0{data[0]}{data[1]}{data[2]}{time[0]}{time[1]}00";
            }
            catch (Exception)
            {
                return null;
            }

        }

        protected override DateTime CreateMissedTimestamp()
        {
            //In alcuni casi potrebbe non essere disponibile la data, la ricostruisco ipotizzando che sia sempre il primo del mese
            return new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);  //Primo del mese corrente
        }


    }
}
