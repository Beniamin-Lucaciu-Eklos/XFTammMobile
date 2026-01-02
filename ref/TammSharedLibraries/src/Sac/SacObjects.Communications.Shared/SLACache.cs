using PersistentStore;
using SACObjects.Abstractions;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public class SLACache
    {
        private static System.Collections.Generic.Dictionary<string, SlaEntry> slaCacheDictionary;

        // Costruttore statico eseguito alla prima invocazione di un metodo
        // statico della classe
        static SLACache()
        {
        }

        //Action di comodo
        public static void Load()
        {
            Rinnova();
        }

        //Func(bool) per Schedulatore con retry in caso di fallimento
        public static bool Rinnova()
        {
            LoggerManager.Info("[SLACache refresh] - Begin");
            try
            {
                //Qui devo leggere da Redis e metterli nel dizionario
                ISacRedis redis = SacApplication.Current.GetRedis();
                slaCacheDictionary = redis.GetAllSlaEntry();
                if (LoggerManager.GetInstance().GetLogger(LoggerType.TextFile).MinLoggerLevel <= LoggerLevel.Debug)
                {
                    foreach (var item in slaCacheDictionary)
                    {
                        LoggerManager.Debug("[SLACache refresh] - Key = " + item.Key);
                        for (int i = 0; i < item.Value.Dati.Length; i++)
                        {
                            LoggerManager.Debug($"[SLACache refresh] - currSlaEntry.dati[{i}] = {item.Value.Dati[i]}");
                        }
                    }
                }
                LoggerManager.Info($"[SLACache refresh] - End: loaded {slaCacheDictionary.Count} keys with a total of {slaCacheDictionary.Sum(t => t.Value.Dati.Length)} entries");
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("[SLACache update] - Failed for exception: " + ex.Message, ex);
                return false;
            }
        }

        public static SlaEntry GetSlaCacheArray(string key)
        {
            SlaEntry slaEntry = new SlaEntry();
            bool getResult = false;
            getResult = slaCacheDictionary.TryGetValue(key, out slaEntry);
            return getResult ? slaEntry : null;
        }
    }
}
