using System;

namespace PersistentStore
{
    /// <summary>
    /// Dizionario che mantiene in memoria i dati assegnati solo per un periodo specificato
    /// dopodiché provvede a rimuoverli. In caso di mancanza del dato utilizza il metodo
    /// specificato per provare a recuperarne uno nuovo
    /// </summary>
    /// <typeparam name="T">Tipo dell'oggetto Chiave</typeparam>
    /// <typeparam name="V">Tipo dell'oggetto Valore</typeparam>
    public class CacheProviderDiz<T, V>
    {
        #region Private zone

        readonly CacheDiz<T, V> cache;
        readonly LoadActionDelegate<T, V> LoadAction;
        readonly object sync;
        private bool Load(T key, out V value)
        {
            if (!LoadAction(key, out value))
            {
                return false;
            }
            cache.Add(key, value);
            return true;
        }

        #endregion

        public delegate bool LoadActionDelegate<in W, Z>(W key, out Z value);
        public CacheProviderDiz(TimeSpan Duration, LoadActionDelegate<T, V> LoadAction)
        {
            cache = new CacheDiz<T, V>(Duration);
            this.LoadAction = LoadAction;
            sync = new object();
        }
        public int Count { get { return cache.Count; } }
        public bool RefreshOnUse { get { return cache.RefreshOnUse; } set { cache.RefreshOnUse = value; } }
        public bool TryGet(T key, out V value)
        {
            lock (sync)
            {
                if (cache.TryGet(key, out value))
                {
                    return true;
                }
                return Load(key, out value);
            }
        }
        public bool TryGetFresh(T key, out V value)
        {
            lock (sync)
            {
                return Load(key, out value);
            }
        }
    }
}
