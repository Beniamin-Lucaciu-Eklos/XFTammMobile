//#define REDIS
using PersistentStore;
using SACObjects.Abstractions;
using SharedDataStore;
using SlimCryptoLib2;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public static class PDRCacheFilter
    {
        /// <summary>
        /// Delegato per consentire la rimozione di determinati elementi dalla PDRcache prima che carichino troppo la memoria
        /// Deve essere instanziato prima della prima chiamata alla PDRcache
        /// </summary>
        public static Func<DeviceRegistry, bool> RemoveCondition = null;

        public enum Source
        {
            PDRStore,
            PDRCsv
        }

        /// <summary>
        /// Necessario in GrDF. Indica alla PDRCache di caricare le anagrafiche da file csv e non da PDRStore
        /// Per GrDF deve essere modificato prima della prima chiamata alla PDRcache
        /// </summary>
        public static Source source = Source.PDRStore;
    }
    //TODO: il caricamento di una classe statica non è propriamente definito. L'attuale implementazione del C# prevede la chiamata del costruttore statico
    //immediatamente prima della prima chiamata ad uno dei suoi membri ma non è garantito che in futuro resti così
    //si potrebbe ovviare all'incoveniente ricorrendo ad un Singleton
    //Il Singleton permetterebbe anche di gestire in maniera ottimale il Refresh (condizionandolo all'avvenuto caricamento in memoria)
    public static class PDRCache
    {
        private static Dictionary<string, DeviceRegistry[]> AnagraficaByNumTel;
        private static Dictionary<string, DeviceRegistry> AnagraficaByIDTLT;
        private static Dictionary<string, DeviceRegistry> AnagraficaBySysT;       //Simone: Potrei usare una chiave 'byte[]' anzichè 'string': le performance migliorano ma dovrei usare un comparer per gli array basato sul SequenceEqual anzichè sull'indirizzo

        public static List<DeviceRegistry> StrategyRegistries
        {
            get { return AnagraficaByIDTLT?.Values.ToList(); }
        }

        public static HashSet<string> IdtltCollection()
        {
            return AnagraficaByIDTLT != null ? new HashSet<string>(AnagraficaByIDTLT.Keys) : null;
        }

        public static int Count()
        {
            if (AnagraficaByIDTLT != null)
                return AnagraficaByIDTLT.Count;
            return 0;
        }

        // Costruttore statico eseguito alla prima invocazione di un metodo
        // statico della classe
        static PDRCache()
        {
            LoggerManager.Debug("Inizialization of PDRCache");
            //Alla partenza viene caricata la copia su disco per permettere ai listener di partire subito.
            //Infatti la creazione della nuova cache (letta dal SACRT) potrebbe prendere molto tempo in caso siano censiti molti device 
            Load(false);
        }

        public static void ReloadFromServiceRequest()
        {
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

        /// <summary>
        /// Aggiornamento delle anagrafiche tramite chiamata al SACRT
        /// </summary>
        /// <param name="fromRemote">In caso di Source.PdrStore indica se caricare da remoto o da locale</param>
        /// <returns></returns>
        private static bool Load(bool fromRemote)
        {
            string loginfo = fromRemote ? "remote" : "local";
            LoggerManager.Debug($"[PdrCache refresh] - Begin ({loginfo})");

            try
            {
                Dictionary<string, DeviceRegistry> anagraficaNew;
                if (PDRCacheFilter.source == PDRCacheFilter.Source.PDRCsv)
                    anagraficaNew = SacApplication.Current.GetRegistryReader().GetPDRCsv();
                else if (fromRemote)
                    anagraficaNew = ReadRegistriesFromRemote();
                else
                    anagraficaNew = SacApplication.Current.GetRegistryReader().GetPDRStore();

                if (anagraficaNew == null)
                {
                    LoggerManager.Info("[PdrCache refresh] - Failed");
                    return false;
                }
                else
                {
                    CreateDiz(anagraficaNew);
                    LoggerManager.Debug("[PdrCache refresh] - Completed");
                    return true;
                }
            }
            catch (Exception ex)
            {
                if (ex.HResult == -2147467259) //0x80004005
                    LoggerManager.Warn($"[PdrCache refresh] - Exception ({loginfo}): {ex.Message}");
                else
                    LoggerManager.Error($"[PdrCache refresh] - Exception ({loginfo}): {ex.Message}", ex);
                return false;
            }
        }

        private static Dictionary<string, DeviceRegistry> ReadRegistriesFromRemote()
        {
            //Chiedo la cache al SACRT, se non disponibile carico il file      
            LoggerManager.Debug("[Reading remote registries] - Begin hashcode generation");

            ICacheReader cacheReader = SacApplication.Current.GetCacheReader();

            Dictionary<string, int> hashdiz = AnagraficaByIDTLT.ToDictionary(k => k.Key, v => cacheReader.GetLrc(v.Value));
            LoggerManager.Debug("[Reading remote registries] - End hashcode generation");

            Dictionary<string, DeviceRegistry> AnagraficaNew = cacheReader.ReadPdrCacheFromSACRT(hashdiz);

            if (AnagraficaNew == null)
            {
                LoggerManager.Warn($"[Reading remote registries] - No registries update received from remote");
                return null;
            }
            LoggerManager.Debug($"[Reading remote registries] - received {AnagraficaNew.Count} new registries from remote");

            ConcurrentSafeMerge(AnagraficaNew);
            LoggerManager.Debug($"[Reading remote registries] - {AnagraficaNew.Count} registries rebuild");

            //Lettura corretta, aggiorno il file PDRStore per backup
            //TODO verificare la necessità della conversione a SerializableDictionary
#if REDIS
            //Scrittura anagrafiche su redis (solo test)
            ISacRedis redis = SacApplication.Current.GetRedis();
            redis.DeleteAllStrategyRegistry();
            foreach (StrategyRegistry tmp in AnagraficaByIDTLT.Values)
                redis.AddStrategyRegistry(tmp);
#else
            SaveOnFile(AnagraficaNew);
#endif
            LoggerManager.Debug($"[Reading remote registries] - Backup file for {AnagraficaNew.Count} registries created");
            return AnagraficaNew;
        }

        private static void SaveOnFile(Dictionary<string, DeviceRegistry> AnagraficaNew)
        {
            Dictionary<string, DeviceRegistry> toFile = new Dictionary<string, DeviceRegistry>();
            foreach (KeyValuePair<string, DeviceRegistry> kvp in AnagraficaNew)
                toFile[kvp.Key] = kvp.Value;

            SacApplication.Current.GetRegistryWriter().RenewPDRStore(toFile);
        }

        private static void ConcurrentSafeMerge(Dictionary<string, DeviceRegistry> AnagraficaNew)
        {
            //Sono arrivate le novità da remoto, occorre fonderle alle vecchie dando la precedenza a quelle appena arrivate
            //La via più veloce sarebbe l'update del vecchio con le nuove ma in questo modo si creano problemi per l'accesso concorrente
            //Dobbiamo quindi integrare il nuovo con le vecchie e poi sostituire 'al volo' il dizionario
            //Per la rimozione delle anagrafiche non più presenti, ipotizzo che il SAC RT mi abbia spedito dei record con il campo value annullato
            string[] removed = AnagraficaNew.Where(t => t.Value.DISCO == null).Select(t => t.Key).ToArray(); //Anticipo qui la ricerca aprrofittando che il dizionario è piccolo
            foreach (KeyValuePair<string, DeviceRegistry> KVsr in AnagraficaByIDTLT)
            {
                if (!AnagraficaNew.ContainsKey(KVsr.Key))
                    AnagraficaNew.Add(KVsr.Key, KVsr.Value);
            }
            //Solo ora posso rimuovere i null perché altrimenti sarebbero stati riempiti con i valori vecchi
            LoggerManager.Debug($"There are {removed.Length} old REG to remove");
            foreach (string item in removed)
                AnagraficaNew.Remove(item);
        }

        /// <summary>
        /// Creazione dei dizionari presenti nella cache
        /// </summary>
        /// <returns></returns>
        public static void CreateDiz(Dictionary<string, DeviceRegistry> anagraficaNew)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            TimeSpan tspan;
            LoggerManager.Debug("Start CreateDiz");
            try
            {
                Dictionary<string, DeviceRegistry> anagrafica = ConditionalFilterApply(anagraficaNew);

                //AnagraficaByNumTel
                Dictionary<string, DeviceRegistry[]> AnagraficaByNumTel_NEW = new Dictionary<string, DeviceRegistry[]>();
                int DevicesWithoutPhoneNumber = 0;
                int DevicesWithAmbiguousPhoneNumber = 0;
                foreach (var gruppo in anagrafica.Values.GroupBy(t => string.IsNullOrEmpty(t.NFON)))
                {
                    if (!gruppo.Key)
                        foreach (var item in gruppo.GroupBy(t => t.NFON))
                        {
                            DeviceRegistry[] tmp = item.ToArray();
                            AnagraficaByNumTel_NEW.Add(item.Key, tmp);
                            if (tmp.Length > 1)
                                DevicesWithAmbiguousPhoneNumber += tmp.Length;
                        }
                    else
                    {
                        DevicesWithoutPhoneNumber = gruppo.Count();
                    }
                }

                //AnagraficaBySysT
                Dictionary<string, DeviceRegistry> AnagraficaBySysT_NEW = new Dictionary<string, DeviceRegistry>();
                foreach (string s in anagrafica.Keys)
                {
                    try
                    {
                        MacAddress mc = new MacAddress(s);
                        if (mc.Indirizzo.Any(singleByte => singleByte != 0))
                            AnagraficaBySysT_NEW.Add(StringByteHelper.ByteArrayToString(mc.Indirizzo), anagrafica[s]);
                    }
                    catch
                    {
                        //Se fallisce non lo metto in cache, evidentemente non era un DLMS valido (o un IKSRA_DLMS)
                    }
                }

                //Rimpiazzo rapidamente le anagrafiche per ridurre al minimo la probabilità di inconistenze
                AnagraficaByIDTLT = anagrafica;
                AnagraficaByNumTel = AnagraficaByNumTel_NEW;
                AnagraficaBySysT = AnagraficaBySysT_NEW;

                if (PDRCacheFilter.source == PDRCacheFilter.Source.PDRStore)
                {
                    LoggerManager.Debug($"Items in AnagraficaByIDTLT:  {AnagraficaByIDTLT.Count}");
                    //LoggerManager.Debug($"Items in AnagraficaBySysT:   {AnagraficaBySysT.Count}");
                    LoggerManager.Debug($"Items in AnagraficaByNumTel: {AnagraficaByNumTel.Count} (Missing {AnagraficaByIDTLT.Count - AnagraficaByNumTel.Count}, ambiguous {DevicesWithAmbiguousPhoneNumber})");
                }
                else
                {
                    LoggerManager.Debug($"Items in Stations list: {AnagraficaByIDTLT.Count}");
                }
                tspan = stopWatch.Elapsed;
                LoggerManager.Debug("End CreateDiz: {0:00}:{1:00}:{2:00}.{3:00}", tspan.Hours, tspan.Minutes, tspan.Seconds, tspan.Milliseconds / 10);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception in PDRCache: {ex.Message}", ex);
                throw;
            }
        }

        public static void ReloadRTUList()
        {
            Dictionary<string, DeviceRegistry[]> OldAnagraficaByNumTel = AnagraficaByNumTel;
            Dictionary<string, DeviceRegistry> OldAnagraficaByIDTLT = AnagraficaByIDTLT;
            Rinnova(); //@Francesco: Rinnoviamo solo la PDRcache perchè supponiamo che la DTM non sia mai significativa
            if (AnagraficaByIDTLT.Count == 0 && OldAnagraficaByIDTLT.Count > 0)
            {
                LoggerManager.Warn("New PDR list is empty. Restoring PDR list loaded before file modification");
                AnagraficaByIDTLT = OldAnagraficaByIDTLT;
                AnagraficaByNumTel = OldAnagraficaByNumTel;
                LoggerManager.Debug("Items in Stations list: {0}", AnagraficaByIDTLT.Count);
            }
        }

        public static Dictionary<string, DeviceRegistry> ConditionalFilterApply(Dictionary<string, DeviceRegistry> source)
        {// Riccardo: non sembra che sia mai invocato con il delegato diverso da null. Il delegato viene assegnato nel RealTimeManager e quindi non si passa di qui ma viene 
         // fatta una query su DB
            if (PDRCacheFilter.RemoveCondition == null)
                return source;
            else
                return source.Where(t => !PDRCacheFilter.RemoveCondition(t.Value)).ToDictionary(k => k.Key, v => v.Value);
        }

        public static string GetPhoneNumberByIDTLT(string idtlt)
        {
            DeviceRegistry sr;
            if (AnagraficaByIDTLT.TryGetValue(idtlt, out sr))
                return sr.NFON;
            return null;
        }

        public static Costruttore GetCostByPDR(string idtlt)
        {
            DeviceRegistry sr;
            if (AnagraficaByIDTLT.TryGetValue(idtlt, out sr))
                return sr.COST;
            else
                return 0;
        }

        public static bool PDRExist(string idtlt)
        {
            return AnagraficaByIDTLT.ContainsKey(idtlt);
        }

        public static bool GetKeysByPDR(string sIDTLT, out byte[] KEY_MANAGEMENT, out byte[] KEY_GARANTE, out byte[] passw)
        {
            if (AnagraficaByIDTLT.TryGetValue(sIDTLT, out DeviceRegistry tmp))
            {
                return GetKeysFrom(tmp, out KEY_MANAGEMENT, out KEY_GARANTE, out passw);
            }
            KEY_MANAGEMENT = KEY_GARANTE = passw = null;
            return false;
        }
        private static bool GetKeysFrom(DeviceRegistry anagrafica, out byte[] KEY_MANAGEMENT, out byte[] KEY_GARANTE, out byte[] passw)
        {
            KEY_MANAGEMENT = KEY_GARANTE = passw = null;
            try
            {
                ProfileEntry pe = anagrafica.Profile;
                byte[] initVector = Encoding.UTF8.GetBytes(anagrafica.KPDR.PadRight(16, '0'));

                if (!string.IsNullOrEmpty(pe.KEY_MANAGEMENT))
                    KEY_MANAGEMENT = SlimCryptoLibInterface.GCM.SimpleDecrypt(StringByteHelper.StringToByteArray(pe.KEY_MANAGEMENT), Constants.password, new byte[0], initVector);
                if (!string.IsNullOrEmpty(pe.KEY_GARANTE))
                    KEY_GARANTE = SlimCryptoLibInterface.GCM.SimpleDecrypt(StringByteHelper.StringToByteArray(pe.KEY_GARANTE), Constants.password, new byte[0], initVector);
                if (!string.IsNullOrEmpty(pe.PSW0))
                    passw = SlimCryptoLibInterface.GCM.SimpleDecrypt(StringByteHelper.StringToByteArray(pe.PSW0), Constants.password, new byte[0], initVector);
                if (!string.IsNullOrEmpty(pe.PSW1))
                    passw = SlimCryptoLibInterface.GCM.SimpleDecrypt(StringByteHelper.StringToByteArray(pe.PSW1), Constants.password, new byte[0], initVector);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Eccezione {1}", ex, anagrafica.IDTLT, ex.Message);
                return false;
            }
            return true;
        }


        public static bool GetCommunicationInfoByRadioAddress(string gwRadioAddress, ref Costruttore cost)
        {
            LoggerManager.Debug("gwRadioAddress = {0}", gwRadioAddress);
            if (AnagraficaByIDTLT.ContainsKey(gwRadioAddress))
            {
                cost = AnagraficaByIDTLT[gwRadioAddress].COST;
                LoggerManager.Debug("cost = {0}", cost);
                return true;
            }
            return false;
        }

        public static bool GetKeysByNumTel(string numTel, out string sIDTLT, out byte[] KEY_MANAGEMENT, out byte[] KEY_GARANTE, out byte[] passw)
        {
            DeviceRegistry[] tmp;
            if (!AnagraficaByNumTel.TryGetValue(numTel, out tmp))                                           //Numero sconosciuto
            {
                sIDTLT = string.Empty;
                KEY_MANAGEMENT = KEY_GARANTE = passw = null;
                LoggerManager.Warn($"Detected unknown device from {numTel}");
                return false;
            }
            if (tmp.Length == 1)                                                                            //Numero univoco
            {
                sIDTLT = tmp[0].IDTLT;
                return GetKeysFrom(tmp[0], out KEY_MANAGEMENT, out KEY_GARANTE, out passw);
            }
            LoggerManager.Warn("Detected ambiguous Phone Number shared between {0} devices", tmp.Length);   //Numero ambiguo
            sIDTLT = "ambiguous";
            KEY_MANAGEMENT = KEY_GARANTE = passw = null;
            return false;
        }
        public static int IdWithNumTel(string numtel)
        {
            DeviceRegistry[] tmp;
            if (AnagraficaByNumTel.TryGetValue(numtel, out tmp))
            {
                return tmp.Length;
            }
            return 0;
        }

        public static DeviceRegistry CopyRegistryByNumTel(string numtel)
        {
            DeviceRegistry[] tmp;
            if (AnagraficaByNumTel.TryGetValue(numtel, out tmp))
            {
                if (tmp.Length == 1)
                    return tmp[0];  //Prima c'era una deep copy con chiavi decifrate ma non serve
                else
                {
                    LoggerManager.Warn("Detected ambiguous Phone Number shared between {0} devices", tmp.Length);   //Numero ambiguo
                    return null;
                }
            }
            return null;
        }

        public static bool GetRegistryByIDTLT(string sIDTLT, out DeviceRegistry anagrafica)
        {
            if (!string.IsNullOrEmpty(sIDTLT))
            {
                if (AnagraficaByIDTLT.TryGetValue(sIDTLT, out anagrafica))
                {
                    return true;
                }
                LoggerManager.Info("ID {0} - IDTLT not present in cache", sIDTLT);
            }
            anagrafica = null;
            return false;
        }

        public static bool GetRegistryBySysT(string SysT, out DeviceRegistry anagrafica)
        {
            if (!string.IsNullOrEmpty(SysT))
            {
                if (AnagraficaBySysT.TryGetValue(SysT, out anagrafica))
                {
                    LoggerManager.Error($"ID {SysT} - SysT got from cache!");
                    return true;
                }
                LoggerManager.Info($"ID {SysT} - SysT not present in cache");
            }
            anagrafica = null;
            return false;
        }


        public static bool ReadFromSACRT(string sIDTLT, out StrategyRegistry anagrafica)
        {
            ICacheReader cacheReader = SacApplication.Current.GetCacheReader();
            anagrafica = cacheReader.ReadAnagraficaFromSACRT(sIDTLT);
            return (anagrafica != null);
        }

        public static void CondizioniInzialiPerStressTest()
        {
            //Nota! gli altri dizionari non sono soggetti a test quindi è inutile aggiornarli
            DateTime Ora = DateTime.Now;
            foreach (DeviceRegistry sr in AnagraficaByIDTLT.Select(t => t.Value))
            {
                sr.DTI = Ora.Date;
            }
        }
    }
}
