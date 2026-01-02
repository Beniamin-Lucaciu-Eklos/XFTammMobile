using PersistentStore;
using SACObjects.Abstractions;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public class ModulesCache
    {
        public const string MODULOCURVECONSUMIORARI = "R-GMS19";       //Gestione curve di consumo orarie sugli smart meter domestici 
        //R-GMS20 DOPPIONE DI R-HMS15 ?
        public const string MODULODATISTATISTICI = "R-GMS27";          //Gestione dei dati statistici di misura e sensori
        //R-GMS28 ??    Abilitazione costruttore
        public const string MODULO269 = "R-GMS30";                     //Nome del modulo per la gestione delle letture per la 269
        public const string MODULOTIMELIMITS = "R-GMS31";              //Nome del modulo per impostare i limiti per il set del clock
        //R-GMSN1 ??    NIS Blocco richieste chiusura valvola sospette
        public const string MODULOCURVETOTALIZZATORIORARI = "R-HMS15"; //R-GMS20 Gestione curve di totalizzatori orari sugli smart meter domestici
        public const string MODULOINFORMAZIONIRETE = "R-XDMNP";        //Acquisizione informazioni di rete per NB-IoT (Network monitoring)
        public const string MODULOREVERSEFLOW = "MMO";                 //Gestione Reverse Flow per meter Metersit
        public const string MODULOCF20SKIP = "CF20SKIP";               //Nome del modulo tecnico per la disabilitazione della richiesta di CF(billing)
        public const string MODULOPGVSAGEMCOM = "R-GMS41";             //Gestione PGV con chiusura valvola su flusso inverso per SAGEMCOM NTC NBIOT


        /// <summary>
        /// Recupero dell'ICCID delle SIM per i meter punto-punto
        /// </summary>
        public const string MODULOICCID = "R-GMS42";

        private static Dictionary<string, ModuleEntry> ModulesCacheDictionary;
        private static bool Loaded;

        static ModulesCache()
        {
            Load();
        }

        public static bool IsAvailable
        {
            get
            {
                return Loaded;
            }
        }

        private static bool Load()
        {
            LoggerManager.Debug("[ModulesCache] - Load begin");
            try
            {
                ISacRedis redis = SacApplication.Current.GetRedis();
                ModulesCacheDictionary = redis.GetAllModules();
                LoggerManager.Info($"[ModulesCache] - Loaded {ModulesCacheDictionary.Count} modules");
                foreach (var item in ModulesCacheDictionary)
                {
                    item.Value.Date = item.Value.Date.Date;
                    LoggerManager.Debug($"[ModulesCache] - Date: {item.Value.Date}; Key: '{item.Key}'; Disco: '{item.Value.Disco}'; Val: '{item.Value.Val}'; Des: '{item.Value.Des}'");
                }
                Loaded = true;
            }
            catch (Exception ex)
            {
                ModulesCacheDictionary = new Dictionary<string, ModuleEntry>();
                LoggerManager.Error("[ModulesCache] - Failed for exception: " + ex.Message, ex);
                Loaded = false;
            }
            return Loaded;
        }

        public static ModuleEntry getCacheModules(string Disco, string Par)
        {
            if (Disco == null)
                return null;
            ModuleEntry module = GetModule(Par);
            //Il seguente test potrbbe non funzionare se i DISCO avessero lunghezze diverse ed uno fosse un sottoinsieme di un altro
            if (module != null && (module.Disco.Contains(Disco) || module.Disco.Contains("*")))
                return module;
            return null;
        }

        public static bool IsAuthorized(string Disco, string Par)
        {
            return getCacheModules(Disco, Par) != null;
        }

        public static DateTime Date(string Disco, string Par)
        {
            return getCacheModules(Disco, Par)?.Date ?? DateTime.MinValue;
        }

        public static ModuleEntry GetModule(string ModuleCode)
        {
            ModulesCacheDictionary.TryGetValue(ModuleCode, out ModuleEntry module);
            return module;
        }

        //Funzioni introdotte per i test
        public static void AddEntry(ModuleEntry Mod, string Key)
        {
            ISacRedis redis = SacApplication.Current.GetRedis();
            redis.AddModuleEntry(Mod, Key);
            ModulesCacheDictionary[Key] = Mod;
        }

        public static void RemoveEntry(string Key)
        {
            ISacRedis redis = SacApplication.Current.GetRedis();
            redis.RemoveModuleEntry(Key);
            ModulesCacheDictionary.Remove(Key);
        }
    }
}
