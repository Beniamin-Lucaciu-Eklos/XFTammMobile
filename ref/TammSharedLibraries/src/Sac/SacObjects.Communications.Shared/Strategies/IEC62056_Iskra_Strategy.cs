using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class IEC62056_Iskra_Strategy : IEC62056Strategy
    {
        //protected new const int MAX_MONTHS_STORED = 15;

        public IEC62056_Iskra_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            try
            {
                BaseDataMan = new IEC62056_Iskra_DataManager(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
            }
            catch (Exception ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - {ex.Message}");
            }

            MAX_MONTHS_STORED = PersistentStoreGlobals.MEASURE_RANGE_MAX_MONTHS_STORED;  //Ripristinato il valore della BaseStrategy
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
                //Nota: per l'Iskra manteniamo il login iniziale e non solo contestualmente al set del clock
                //perchè andrebbe gestito il protocollo Consereth ogni volta che facciamo un break e ripartiamo
                //Non è sufficiente mantenere il flag Consereth = true. Andrebbe provato ma siccome è solo sul GPRS
                //non si può fare
                if (LoginIsAllowed(anagrafica.Registry.NCLK, anagrafica.PSW0))
                {
                    sr.Bookmark = BookMarks.Login;

                    string passwd = StringByteHelper.ConvertHexToAscii(anagrafica.PSW0);
                    if (_Protocol.Login(passwd, false))
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - Login Ok");
                    else
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - Login Failed");
                }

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
            //Caso classico  (190305175523)
            if (retValData.Length == 12)
            {
                retValOra = retValData.Substring(6);
                retValData = retValData.Substring(0, 6);
            }
            //Caso del MT851 che invece risponde (19-03-05 14:19:32)
            else if (retValData.Length == 17)
            {
                retValData = new string(retValData.Where(x => char.IsLetterOrDigit(x)).ToArray());
                if (retValData.Length == 12)
                {
                    retValOra = retValData.Substring(6);
                    retValData = retValData.Substring(0, 6);
                }
                else
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Date object invalid or not received, unable to adjust clock");
                    return DateTime.MinValue;
                }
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
            string errMsg = null;
            string sDateTime;

            //Da prove effettuate sembra che la stringa da fornire all'MT851 per il set del clock sia uguale agli altri ISKRA
            //invece quando si legge il clock con l'OBIS 0.9.4 ci sono anche i caratteri - e :  
            sDateTime = cv.When.ToString("yyMMdd") + cv.When.ToString("HHmmss");
            bool b = SetValueWithAck(anagrafica.IDTLT, _DataManager.COMMAND_DATETIME, sDateTime, out errMsg);
            if (b == false)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error setting DateTime, answer: {errMsg}");
                return false;
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - New time set: {sDateTime}");
            return true;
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
            if (!sAnswer.Contains("(") || !sAnswer.Contains(")"))
                return null;
            string[] sTemp = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            if (sTemp.Length == 0)
                return null;
            return sTemp[0];
        }


        /// <summary>
        /// Seconda  possibilità di estrare il timestamp giusto per gli ISKRA
        /// </summary>
        /// <param name="ReadOut"></param>
        /// <returns></returns>
        protected override DateTime ExtractTimeStampSecondChance(IEC62056_DataManager.tReadOut ReadOut, int LastBilling)
        {

            //In alcuni casi il timestamp del periodo di fatturazione dell'ISKRA è così:
            // 0.1.2*01(rtc)(1805010000)CRLF    rtc è un warning non sempre presente. Se c'è allora la data non ha indice 0 ma 1 quindi provo 
            // a vedere se siamo in questo caso

            return _DataManager.ExtractTimeStamp(ReadOut.GetBillingPar(_DataManager.READOUT_BILLINGDATE.Address, 1, LastBilling));
        }

        /// <summary>
        /// Controlla che nel readout non siano presenti errori nonostante il CRC sia corretto
        /// </summary>
        /// <param name="rd"></param>
        /// <returns></returns>
        public override IEC62056_DataManager.tReadOut ReadOutValidate(IEC62056_DataManager.tReadOut rd)
        {
            if (rd.ReadoutValidate("0123456789ABCDEF.*-_Iv:"))
            {
                return rd;
            }
            else
            {
                return null;
            }
        }

        protected override DateTime CreateMissedTimestamp()
        {
            //In alcuni casi (ISKRA 851) potrebbe non essere disponibile la data, la ricostruisco ipotizzando che sia sempre il primo del mese
            return new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);  //Primo del mese corrente
        }

    }
}
