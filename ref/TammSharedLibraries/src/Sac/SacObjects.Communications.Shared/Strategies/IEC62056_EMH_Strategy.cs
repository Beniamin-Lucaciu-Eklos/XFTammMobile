using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class IEC62056_EMH_Strategy : IEC62056Strategy
    {
        public IEC62056_EMH_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new IEC62056_EMH_DataManager(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
            MAX_MONTHS_STORED = 1;
            bUseMeterReadings = true;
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

                #region Adjust Clock and TMZ

                sr.Bookmark = BookMarks.Clock;

                GestoreClock.AdjustClock(sr, Policy, false);

                #endregion

                if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                {
                    someDataCollected |= AskEventLogs(sr);
                    someDataCollected |= AskDbase15(sr);
                    SendCommands(sr);
                    someDataCollected |= AskDbaseBilling(sr); //<<Lasciare per ultima perchè occorre passare in modalità ReadOut per estrarre i valori di Fatturazione
                    sr.Bookmark = BookMarks.Logout;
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

        protected override string ExtractValue(string sAnswer, IEC62056Command cAddress)
        {
            if (sAnswer.StartsWith("ER"))
                return null;
            if (!sAnswer.Contains("(") || !sAnswer.Contains(")"))
                return null;
            string[] sTemp = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            if (sTemp.Length == 0)
                return null;
            return sTemp[0];
        }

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
            //Risposta  (YYMMDDhhmmsswwnz)
            if (retValData.Length == 16)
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
            string sDateTime;
            //Il comando è questo, non è necessario fornire la password perchè è stata fatta la login:
            //<SOH>W5<STX>C003(YYMMDDhhmmss000z)<ETX><BCC>
            // z = season identification of the date (0=normal time, 1=summer time, 2=UTC)
            // Nell'esempio il numero della settimana e il giorno della settimana sono 000
            string z = (cv.IsLegal) ? "1" : "0";
            string passwd = StringByteHelper.ConvertHexToAscii(anagrafica.Profile.PSW0);
            sDateTime = cv.When.ToString("yyMMdd") + cv.When.ToString("HHmmss") + "000" + z;

            return SetDeviceClock(sDateTime);
        }

        protected override void GetTimeLimitsForDailyRequest(DateTime dt, out DateTime dtStart, out DateTime dtEnd)
        {
            // Il formato della data è [z]YYMMDDhhmm:
            // z: Format of the data information (optional)
            // (0 = normal time / 1 = summer time / 2 = UTC)
            // If this data is missing, depending on the meter setting, season z = 2 or, depending on the season, z = 0 or 1 is assumed.
            // E' rischioso usare il formato della data senza [z] perchè i meter potrebbero essere stati programmati diversamente tra loro
            // Se non si vuole gestire ma lasciare sempre 1 come per il PAFAL allora 
            // bisogna tenerne conto al momento della richiesta e "giocare" con l'ora
            // Esempio 1: ora solare, richiesta 00:00 il formato giusto sarebbe 0xxxxxx0000 (UTC=23)
            // Se però fissiamo z=1 allora la richiesta è 1xxxxxx0100 (UTC=23 infatti viene considerata come fosse ora legale e quindi tolta un'ora)
            // Esempio 2:ora legale, richiesta 00:00 il formato giusto è 1xxxxxx0000

            if (dt.IsDaylightSavingTime())
            {
                dtStart = dt.Date;
                //Il giorno di fine DST occorre chiedere un'ora in più altrimenti mancano gli ultimi 4 campioni
                if (dt.Date == CalendarHelper.GetEndOfDaylightSaving(dt.Year).Date)
                    dtEnd = dt.Date.AddDays(1).AddHours(1);
                else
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
