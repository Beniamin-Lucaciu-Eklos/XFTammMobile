using PersistentStore;
using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public static class DTMCache
    {
        private static Dictionary<string, Parameters> DTMByIDTLT;

        static DTMCache()
        {
            LoggerManager.Debug("Inizialization of DTMCache");
            //Alla partenza viene caricata la copia su disco per permettere ai listener di partire subito.
            //Infatti la creazione della nuova cache (letta dal SACRT) potrebbe prendere molto tempo in caso siano censiti molti device 
            Load(false);
        }
        public static void Touch()
        {
            LoggerManager.Debug("Touch!");
        }
        public static bool Rinnova()
        {
            return Load(true);
        }


        public static int Count()
        {
            if (DTMByIDTLT != null)
                return DTMByIDTLT.Count;
            return 0;
        }

        public static void CreateDiz(Dictionary<string, Parameters> dict)
        {
            DTMByIDTLT = dict;
        }

        /// <summary>
        /// Aggiornamento delle anagrafiche tramite chiamata al SACRT
        /// </summary>
        /// <param name="fromRemote">Indica se caricare da remoto o da locale</param>
        /// <returns></returns>
        private static bool Load(bool fromRemote)
        {
            string loginfo = fromRemote ? "remote" : "local";
            LoggerManager.Debug($"[DTM refresh] - Begin ({loginfo})");

            try
            {
                Dictionary<string, Parameters> DTMNew;

                if (PDRCacheFilter.source == PDRCacheFilter.Source.PDRCsv)
                {
                    //@Francesco: stiamo supponendo che per il driver la DTM non sia mai significativa (del resto nel file ci sono solo gli IDTLT)
                    DTMNew = new Dictionary<string, Parameters>();
                }

                else if (fromRemote)
                    DTMNew = ReadDTMFromRemote();
                else
                {
                    IRegistryReader registryReader = SacApplication.Current.GetRegistryReader();
                    DTMNew = registryReader.GetDTMStore();
                }

                if (DTMNew == null)
                {
                    LoggerManager.Info("[DTMCache refresh] - Failed");
                    return false;
                }
                else
                {
                    DTMNew = ConditionalFilterApply(DTMNew);

                    //§§ Modifica necessaria per un periodo limitato ma che non arreca problemi (serve nel passaggio alla 1.6.8)
                    //I FC non disponibili nella DTM vengono prese dalla PDRcache
                    foreach (Parameters item in DTMNew.Values)
                    {
                        if (!item.FCON.HasValue && PDRCache.GetRegistryByIDTLT(item.IDTLT, out DeviceRegistry anagrafica))
                        {
                            item.FCON = anagrafica.Profile.FCON;
                        }
                    }

                    DTMByIDTLT = DTMNew;
                    LoggerManager.Debug("[DTMCache refresh] - Completed");
                    return true;
                }
            }
            catch (Exception ex)
            {
                if (ex.HResult == -2147467259) //0x80004005
                    LoggerManager.Warn($"[DTMCache refresh] - Exception ({loginfo}): {ex.Message}");
                else
                    LoggerManager.Error($"[DTMCache refresh] - Exception ({loginfo}): {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Rimuove dal dizionario delle DTM le informazioni relative a dispositivi non presenti nella REG.
        /// Questa pulizia viene effettuata se nella PDRcache è presente una condizione di filtro che ha rimosso alcuni
        /// dispositivi. Potrebbe essere eseguita sempre ma preferisco limitare a quando serve sicuramente
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static Dictionary<string, Parameters> ConditionalFilterApply(Dictionary<string, Parameters> source)
        {
            //Riccardo: Sembra che questo filtraggio non sia mai eseguito neanche nella PDRCache
            //Francesco: il filtraggio è eseguito nell'ReceivingServiceDeD.
            //Se il filtraggio è eseguito sulla PDRCache si filtra anche la DTM in modo da lasciar
            //passare solo quei Parameters che hanno l'IDTLT di un DeviceRegistry presente in PDRCache
            if (PDRCacheFilter.RemoveCondition != null)
            {
                HashSet<string> Existing = PDRCache.IdtltCollection();
                return source.Where(q => Existing.Contains(q.Key)).ToDictionary(q => q.Key, q => q.Value);
            }
            return source;
        }

        private static Dictionary<string, Parameters> ReadDTMFromRemote()
        {
            //Chiedo la DTM al SACRT, se non disponibile carico il file      
            LoggerManager.Debug("[Reading remote DTM] - Begin hashcode generation");

            ICacheReader cacheReader = SacApplication.Current.GetCacheReader();

            Dictionary<string, int> hashdiz = DTMByIDTLT.ToDictionary(k => k.Key, v => cacheReader.GetLrc(v.Value));
            LoggerManager.Debug("[Reading remote registries] - End hashcode generation");

            Dictionary<string, Parameters> DTMNew = cacheReader.ReadDTMCacheFromSACRT(hashdiz);

            if (DTMNew == null)
            {
                LoggerManager.Warn($"[Reading remote DTM] - No DTM update received from remote");
                return null;
            }
            LoggerManager.Debug($"[Reading remote DTM] - received {DTMNew.Count} new DTM from remote");

            ConcurrentSafeMerge(DTMNew);
            LoggerManager.Debug($"[Reading remote DTM] - {DTMNew.Count} DTM rebuilt");

            //Lettura corretta, aggiorno il file DTMStore per backup
            //TODO verificare la necessità della conversione a SerializableDictionary

#if REDIS
            //Scrittura anagrafiche su redis (solo test)
            ISacRedis redis = SacApplication.Current.GetRedis();
            redis.DeleteAllStrategyRegistry();
            foreach (StrategyRegistry tmp in AnagraficaByIDTLT.Values)
                redis.AddStrategyRegistry(tmp);
#else
            SaveOnFile(DTMNew);
#endif
            LoggerManager.Debug($"[Reading remote registries] - Backup file for {DTMNew.Count} registries created");
            return DTMNew;
        }

        private static bool SaveOnFile(Dictionary<string, Parameters> DTM)
        {
            Dictionary<string, Parameters> toFile = new Dictionary<string, Parameters>();
            foreach (KeyValuePair<string, Parameters> kvp in DTM)
                toFile[kvp.Key] = kvp.Value;

            IRegistryWriter registryWriter = SacApplication.Current.GetRegistryWriter();
            return registryWriter.RenewDTMStore(toFile);
        }

        /// <summary>
        /// Sono arrivate le novità da remoto, occorre fonderle alle vecchie dando la precedenza a quelle appena arrivate
        /// </summary>
        /// <param name="DTMNew">Le informazioni ricevute da itegrare con le precedenti</param>
        private static void ConcurrentSafeMerge(Dictionary<string, Parameters> DTMNew)
        {
            //La via più veloce sarebbe l'update del vecchio con le nuove ma in questo modo si creano problemi per l'accesso concorrente
            //Dobbiamo quindi integrare il nuovo con le vecchie e poi sostituire 'al volo' il dizionario
            //Per la rimozione delle DTM non più presenti, ipotizzo che il SAC RT mi abbia spedito dei record con il campo AUX="Purge" (tanto sono record da rimuovere)
            string[] removed = DTMNew.Where(t => t.Value.AUX == "Purge").Select(t => t.Key).ToArray(); //Anticipo qui la ricerca aprrofittando che il dizionario è piccolo

            foreach (KeyValuePair<string, Parameters> KVsr in DTMByIDTLT)
            {
                if (!DTMNew.ContainsKey(KVsr.Key))
                    DTMNew.Add(KVsr.Key, KVsr.Value);
            }
            //Solo ora posso rimuovere i Parameters con AUX="Purge" perché altrimenti sarebbero stati riempiti con i valori vecchi
            LoggerManager.Debug($"There are {removed.Length} old DTM to remove");
            foreach (string item in removed)
            {
                DTMNew.Remove(item);
            }
        }

        public static bool GetParametersFromCacheByIdtlt(string sIDTLT, out Parameters parameters)
        {
            parameters = null;
            try
            {
                if (string.IsNullOrEmpty(sIDTLT))
                    return false;

                if (DTMByIDTLT.TryGetValue(sIDTLT, out parameters))
                {
                    LoggerManager.Debug($"ID {sIDTLT} DTM found in Cache");
                    return true;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sIDTLT} - Error reading DTM for {sIDTLT} - {ex.Message}");
                return false;
            }

            LoggerManager.Info($"ID {sIDTLT} - IDTLT not present in cache");
            return false;
        }

        //public static string GetDownloadStatusByPDR(string idtlt)
        //{
        //    Parameters sr;
        //    if (DTMByIDTLT.TryGetValue(idtlt, out sr))
        //        return sr.DLWFST;
        //    return null;
        //}

        public static bool UpdateFCs(string idtlt, int profile_id, int? on_line, int? off_line)
        {
            if (string.IsNullOrEmpty(idtlt))
                return false;
            //Prevedo il solo utilizzo del profile 0
            if (profile_id != 0)
                throw new ArgumentException("Multiple profiles not implemented", "profile_id");

            Parameters anagrafica;
            if (!DTMByIDTLT.TryGetValue(idtlt, out anagrafica))
            {
                LoggerManager.Warn("ID {0} - IDTLT not present in cache", idtlt);
                return false;
            }
            if (on_line.HasValue)
                anagrafica.FCON = on_line.Value;
            if (off_line.HasValue)
                anagrafica.FCOFF = off_line.Value;
            return true;
        }

        public static bool UpdateCODEVEs(string idtlt, string CODEVE1, string CODEVE2, string CODEVE3, string CODEVE4, string CODEVE5)
        {
            if (string.IsNullOrEmpty(idtlt))
                return false;
            Parameters anagrafica;
            if (!DTMByIDTLT.TryGetValue(idtlt, out anagrafica))
            {
                LoggerManager.Warn("ID {0} - IDTLT not present in cache", idtlt);
                return false;
            }
            if (CODEVE1 != null)
                anagrafica.CODEVE1 = CODEVE1;
            if (CODEVE2 != null)
                anagrafica.CODEVE2 = CODEVE2;
            if (CODEVE3 != null)
                anagrafica.CODEVE3 = CODEVE3;
            if (CODEVE4 != null)
                anagrafica.CODEVE4 = CODEVE4;
            if (CODEVE5 != null)
                anagrafica.CODEVE5 = CODEVE5;
            return true;
        }
        public static void CondizioniInzialiPerStressTest()
        {
            foreach (Parameters par in DTMByIDTLT.Select(t => t.Value))
            {
                par.CODEVE2 = "0";
            }
        }
    }
}
