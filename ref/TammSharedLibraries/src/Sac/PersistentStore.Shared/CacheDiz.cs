using System;
using System.Collections.Generic;
using System.Linq;

namespace PersistentStore
{
    /// <summary>
    /// Dizionario che mantiene in memoria i dati assegnati solo per un periodo specificato
    /// dopodiché provvede a rimuoverli
    /// </summary>
    /// <typeparam name="T">Tipo dell'oggetto Chiave</typeparam>
    /// <typeparam name="V">Tipo dell'oggetto Valore</typeparam>
    public class CacheDiz<T, V>
    {
        class CachedElement
        {
            public V valore;            //valore memorizzato
            public DateTime expiry;     //orario di scadenza
            public TimeSpan duration;   //periodo di validità (oggetti diversi nello stesso contenitore potrebbero avere durate diverse)
        }

        readonly Dictionary<T, CachedElement> cache;
        TimeSpan default_starvation_time;
        readonly object sync;
        readonly System.Timers.Timer cleaner;
        DateTime scheduled_remove_timestamp;

        public CacheDiz(TimeSpan Duration)
        {
            this.sync = new object();
            cache = new Dictionary<T, CachedElement>();
            this.default_starvation_time = Duration;
            cleaner = new System.Timers.Timer();
            cleaner.Elapsed += UnloadExecute;
            cleaner.AutoReset = false;
            cleaner.Enabled = false;
            RefreshOnUse = false;
        }

        public int Count { get { return cache.Count; } }

        public bool RefreshOnUse {get; set;}

        public bool TryGet(T key, out V value)
        {
            return TryGet(key, RefreshOnUse, out value);
        }
        public bool TryGet(T key, bool refresh, out V value)
        {
            CachedElement tmp;
            DateTime adesso = DateTime.UtcNow;
            lock (sync)
            {
                if (cache.TryGetValue(key, out tmp) && tmp.expiry > adesso)
                {
                    value = tmp.valore;
                    if (refresh)
                    {
                        DateTime previous_timestamp = tmp.expiry;
                        tmp.expiry = adesso + tmp.duration;
                        if (previous_timestamp == scheduled_remove_timestamp)
                        {
                            cleaner.Stop();
                            UnloadRequest(adesso);
                        }
                    }
                    return true;
                }
                value = default(V);
                return false;
            }
        }
        public void Add(T key, V value)
        {
            Add(key, value, default_starvation_time);
        }
        public void Add(T key, V value, TimeSpan validity_time)
        {
            if (validity_time > TimeSpan.Zero)
            {
                lock (sync)
                {
                    DateTime adesso = DateTime.UtcNow;
                    cache[key] = new CachedElement() { valore = value, expiry = adesso + validity_time, duration = validity_time };
                    if (!cleaner.Enabled)
                        UnloadRequest(adesso);
                }
            }
        }

        public bool Remove(T key)
        {
            lock (sync)
            {
                if (cache.Remove(key))
                {
                    UnloadRequest(DateTime.Now);
                    return true;
                }
                return false;
            }
        }
        public bool Contains(T key, bool refresh)
        {
            V value;
            return TryGet(key, refresh, out value);
        }

        public T[] KeyCollection()
        {
            return cache.Keys.ToArray();
        }

        private void UnloadRequest(DateTime adesso)
        {
            cleaner.Stop();
            if (cache.Count > 0)
            {
                scheduled_remove_timestamp = cache.Min(t => t.Value.expiry);
                //Il ms seguente ha funzioni di sicurezza anti eccezione ma potrebbe provocare starvation dei dati se ne arrivano tanti a distanza minore 1 ms
                cleaner.Interval = Math.Max((scheduled_remove_timestamp - adesso).TotalMilliseconds, 1);
                cleaner.Start();
            }
        }
        private void UnloadExecute(object sender, EventArgs e)
        {
            lock (sync)
            {
                cleaner.Stop();
                DateTime adesso = DateTime.UtcNow;
                T[] expired = cache.Where(t => t.Value.expiry <= adesso).Select(t => t.Key).ToArray();
                foreach (T item in expired)
                {
                    cache.Remove(item);
                }
                if (cache.Count > 0)
                {
                    UnloadRequest(adesso);
                }
            }
        }
    }
}
