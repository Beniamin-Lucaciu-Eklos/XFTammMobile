using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public class StrategyHelper
    {
        public static (string, string) SplitInnerResultKey(string key)
        {
            if (key.Length > 17 && key[key.Length - 17] == '^')
                return (key.Substring(0, key.Length - 17), key.Substring(key.Length - 16));

            return (key, null);
        }

        public static string IdtltFromInnerResultKey(string key)
        {
            if (key.Length > 17 && key[key.Length - 17] == '^')
                return key.Substring(0, key.Length - 17);
            return key;
        }

        public static string KpdrFromInnerResultKey(string key)
        {
            if (key.Length > 17 && key[key.Length - 17] == '^')
                return key.Substring(key.Length - 16);
            return string.Empty;
        }

        public static string InnerResultKey(string idtlt, string kpdr)
        {
            return idtlt + "^" + kpdr;
        }

        public static void BuildInnerResults(IStrategyResult sr, IEnumerable<IStrategyResultEx> results)
        {
            //In alternativa potrebbe essere opportuno raggruppare per KPDR, dipende da come implementare il campo InnerKey
            foreach (var item in results.GroupBy(t => t.Result.IDTLT))
            {
                Dictionary<DateTime, IStrategyResultLite> tmp = new Dictionary<DateTime, IStrategyResultLite>();
                foreach (var isr in item)
                    SecureAdd(tmp, isr.Result);

                sr.InnerResultsAdapter.SetValue(InnerResultKey(item.Key, item.First().Kpdr), tmp);
            }
        }

        /// <summary>
        /// Se non si può inserire la SR è perchè ci sono satte push multiple nello stesso secondo, falsifico leggermente il timestamp delle successive per farle inserire
        /// </summary>
        /// <param name="tmp"></param>
        /// <param name="result"></param>
        private static void SecureAdd(Dictionary<DateTime, IStrategyResultLite> tmp, IStrategyResult result)
        {
            while (true)
            {
                try
                {
                    tmp.Add(result.CommunicationStartTime, GetLightResult(result));
                    return;
                }
                catch (ArgumentException)
                {
                    result.CommunicationStartTime += TimeSpan.FromSeconds(1);
                }
            }
        }

        private static IStrategyResultLite GetLightResult(IStrategyResult src)
        {
            IStrategyResultLite last_push = SacApplication.Current.CreateStrategyResultLite();
            last_push.CurrentDeviceConfiguration = src.CurrentDeviceConfiguration;
            last_push.DiagnosticInformation = src.DiagnosticInformation;
            last_push.CommandResults = src.CommandResults;
            last_push.Readings = src.Readings;
            last_push.SamplesList = src.SamplesList;
            last_push.MeterInfo = src.MeterInfo;
            last_push.Events = src.Events;
            last_push.Trace = src.Trace;
            last_push.CommunicationResult = src.CommunicationResult;
            last_push.CommMode = src.CommMode;
            last_push.TM = src.TM;
            return last_push;
        }

        /// <summary>
        ///  Estrae il ticket della direttiva per restituirlo all'MDM che ha generato la richiesta
        /// </summary>
        /// <param name="Anagrafica"></param>
        /// <returns></returns>
        public static string GetCommunicationTkt(StrategyRegistryEnhanced Anagrafica)
        {
            if (IsDirective(Anagrafica))
                return Anagrafica.Parameters.TktCommunicationTest.Substring(Anagrafica.Parameters.TktCommunicationTest.IndexOf(":") + 1);

            return string.Empty;
        }

        public static bool IsDirective(StrategyRegistryEnhanced Anagrafica)
        {
            if (Anagrafica?.Parameters.TktCommunicationTest != null)
            {
                return Anagrafica.Parameters.TktCommunicationTest.StartsWith("Directive");
            }
            return false;
        }

        public static string ExtraInfoForMDM(string Tkt, string ModemMessage)
        {
            return $"{Tkt};{ModemMessage}";
        }

        public static ErrorResponse GetModemResponse(string Answer)
        {
            if (Answer.Contains("CONNECT"))
                return ErrorResponse.ModemConnect;
            else if (Answer.Contains("BUSY"))
                return ErrorResponse.ModemBusy;
            else if (Answer.Contains("NO ANSWER"))
                return ErrorResponse.ModemNoAnswer;
            else if (Answer.Contains("NO CARRIER"))
                return ErrorResponse.ModemNoCarrier;
            else
                return ErrorResponse.ModemError;
        }

        #region Rimozione delle SingleSamples già presenti nella LastTime

        /// <summary>
        /// Rimuove dalla IStrategyResult tutte le SingleSamples che hanno una data inferiore 
        /// o uguale a quella presente nella TmLastTime.
        /// </summary>
        /// <param name="anagrafica"></param>
        /// <param name="sr"></param>
        public static void RemoveAlreadyKnownSamples(StrategyRegistryEnhanced anagrafica, IStrategyResult sr)
        {
            List<SingleSample> toBeRemoved = new List<SingleSample>();

            //Prendo tutti gli OutType che ho raccolto nella chiamata
            IEnumerable<OutType> outTypes = sr.SamplesList.Select(ss => ss.PhysicalQuantity).Distinct();
            List<(OutType outType, DateTime dateTime)> timedOutTypes = new List<(OutType outType, DateTime dateTime)>();
            foreach (OutType ot in outTypes)
            {
                timedOutTypes.Add((ot, anagrafica.Parameters.GetLastTimestampReadFromLog(ot)));
            }

            //TimedOutTypes contiene la lista degli Outtype che sono presenti nela IStrategyResult
            //e delle date con cui sono presenti nella TmLastTime.
            //Devo rimuovere tutte le SingleSample che hanno lo specifico OutType e timestamp uguale o più basso
            foreach ((OutType outType, DateTime dateTime) record in timedOutTypes)
            {
                toBeRemoved.AddRange(sr.SamplesList.Where(s => (s.PhysicalQuantity == record.outType && s.TimeStamp <= record.dateTime)));
            }

            sr.SamplesList = sr.SamplesList.Except(toBeRemoved).ToList();
        }

        /// <summary>
        /// Aggiorna il dizionario delle TmLastTime della anagrafica in cache con le date più alte, 
        /// per ogni OutType, prese dalla SingleSample presenti in IStrategyResult. 
        /// </summary>
        /// <param name="anagrafica"></param>
        /// <param name="sr"></param>
        /// <param name="lastTimeOnly"></param>
        public static void UpdateTmLastTimeWithSamples(StrategyRegistryEnhanced anagrafica, IStrategyResult sr, bool lastTimeOnly)
        {
            if (lastTimeOnly)
                anagrafica.Parameters.MeasuresRange = new Dictionary<OutType, DaysIntervalsCollection>();

            if ((sr.SamplesList == null) || (sr.SamplesList.Count == 0))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Samples list is empty");
                return;
            }


            //Prendo tutti gli OutType che ho raccolto nella chiamata
            IEnumerable<OutType> outTypes = sr.SamplesList.Select(ss => ss.PhysicalQuantity).Distinct();

            //Per ogni Outtype trivato mi creo un record contenente l'OutType e il Timestamp più alto con cui 
            //quell'Outtype compare nelle SingleSamples della IStrategyResult
            List<(OutType outType, DateTime dateTime)> lastTimes = new List<(OutType outType, DateTime dateTime)>();
            foreach (OutType ot in outTypes)
            {
                lastTimes.Add((ot, sr.SamplesList.Where(ss => ss.PhysicalQuantity == ot).Max(ss => ss.TimeStamp)));
            }

            //Aggiorno le last time in anagrafica nel caso in cui l'apparato chiamasse nuovamente
            foreach ((OutType outType, DateTime dateTime) in lastTimes)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} LastTimes in Single Samples: {outType} - {dateTime}");
                anagrafica.Parameters.UpdateLast(outType, dateTime);
            }
        }

        #endregion Rimozione delle SingleSamples già presenti nella LastTime


        //Rimozione eventi già noti

        public static void RemoveAlreadyKnownEvents(Parameters parameters, List<MeterEvent> lme, params LogSource[] logSources)
        {
            Codeves codeves = new Codeves(parameters);
            foreach (var logSource in logSources)
            {
                uint lastKnownEvent = codeves.GetLastKnown(logSource);
                lme.RemoveAll(me => me.SourceQueue == (int)logSource && me.ProgressivoEvento <= lastKnownEvent);
            }
        }
        public static void RemoveAlreadyKnownEvents(Parameters parameters, List<MeterEvent> lme)
        {
            Codeves codeves = new Codeves(parameters);
            foreach (var item in lme.GroupBy(t => t.SourceQueue))
            {
                uint lastKnownEvent = codeves.GetLastKnown((LogSource)item.Key);
                lme.RemoveAll(me => me.SourceQueue == item.Key && me.ProgressivoEvento <= lastKnownEvent);
            }
        }

        #region Aggiornamento dei Codeve

        public static void UpdateDinChangeCodeve(StrategyRegistryEnhanced anagrafica, IStrategyResult sr)
        {
            //Aggiorno il codeve relativo ai DIN
            //Sarebbe bello che ogni strategia decidesse su quale codeve memorizzare il massimo progressivo dei DIN.
            //Nell'aggiornamento dei CODEVE del campo parameters della anagrafica in memoria si riesce a fare, ma
            //Quando si crea la IStrategyResultLocal per aggiornare la DTM nel DB del SAC non possiamo sapere quale è
            //la coda scelta dalla strategia.
            //Per adesso uso sempre CODEVE5 per i DIN.
            //Vorrei poter usare una costante, ma se la metto in Codeves non posso usarla nel costrittore della 
            //IStrategyResultLocal perchè dovrei includere SACObjects.Communications.
            //Non posso nemmeno metterla in DinStatusInfo o in IStrategyResultLocal perchè sono classi che poi vengono 
            //serializzate, e temo che questo crei problemi alla serializzazione.  
            //Non vale la pena.
            LogSource logSource = (LogSource)4;

            //Rimuovo i DinChanges che avevo già scaricato
            Codeves codeves = new Codeves(anagrafica.Parameters.parameters);
            uint lastKnownDin = codeves.GetLastKnown(logSource);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} Last KnownCodeve per coda {logSource} ({(int)logSource}) DIN: {lastKnownDin} corrispondente a {EpochLibrary.Unix.ToDateTime(lastKnownDin)} (Device Time)");

            foreach (DinStatusInfo dsi in sr.DinStatusInfos)
            {
                LoggerManager.Debug($"{dsi}");
            }

            int numbOfReadDins = sr.DinStatusInfos.Count;

            //Il progressivo contiene lo UnixTime ricevuto dall'apparato.
            sr.DinStatusInfos.RemoveAll(dsi => dsi.ProgressivoDin <= lastKnownDin);

            int numbOfSavedDins = sr.DinStatusInfos.Count;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} Number of read Dins: {numbOfReadDins} Number of saved Dins: {numbOfSavedDins}. {numbOfReadDins - numbOfSavedDins} were not saved because already known");

            //Qui facevo l'aggiornamento dei CODEVE nei paraeters della anagrafica in memoria.
            //Non è più necessario darlo qui perchè l'aggiornamento viene eseguito codeves.UpdateAnagrafica
        }

        #endregion Aggiornamento dei Codeve

    }
}
