using PersistentStore;
using SACObjects.Abstractions;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{

    public sealed class MultiDrop
    {
        private MultiDrop() { }

        private static readonly Lazy<MultiDropCache> obj = new Lazy<MultiDropCache>(() => new MultiDropCache());

        public static MultiDropCache Instance
        {
            get
            {
                return obj.Value;
            }

        }
    }

    public class MultiDropCache
    {

        CacheProvider<Dictionary<string, string>> Cache;

        public MultiDropCache()
        {
            ISacRedis redis = SacApplication.Current.GetRedis();
            Cache = new CacheProvider<Dictionary<string, string>>(TimeSpan.FromHours(1), redis.GetAllMultiDrop);
        }

        //Usata per i test
        public void Clear()
        {
            Cache.Clear();
        }


        public bool GetPhysicalAddress(string Idtlt, out string Physic)
        {
            return Cache.Instance.TryGetValue(Idtlt, out Physic);
        }

        public bool GetPhysicalAddress(string Idtlt, out ushort PhysicalAddress)
        {
            if (Cache.Instance.TryGetValue(Idtlt, out string Physic))
            {
                LoggerManager.Error($"Valore trovato in cache:{Physic}");
                if (ushort.TryParse(Physic, out PhysicalAddress))
                {
                    LoggerManager.Info($"ID {Idtlt} - Multidrop connection: physical address {PhysicalAddress}");
                    return true;
                }
                else
                {
                    LoggerManager.Error($"ID {Idtlt} - Multidrop connection but error reading physical address, use default");
                    PhysicalAddress = 0;
                    return false;
                }
            }
            else
            {
                LoggerManager.Error($"ID {Idtlt} - Valore non trovato in cache");
                PhysicalAddress = 0;
                return false;
            }
        }
    }
}
