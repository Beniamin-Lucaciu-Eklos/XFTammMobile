using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace PersistentStore
{
    /// <summary>
    /// Magazzino per un oggetto che viene rinfrescato tramite apposito metodo solo se troppo vecchio
    /// </summary>
    /// <typeparam name="T">Tipo dell'oggetto immagazzinato</typeparam>
    /// </summary>
    /// <remarks>
    /// Il dato rimane in memoria anche quando non serve più! Provvedere al rilascio quando opportuno
    /// </remarks>
    public class CacheProvider<T> where T : new()   //Deve avere un ctor senza parametri per consentire il valore di default non nullo
    {
        T Cache;
        DateTime ExpiryTimestamp;
        TimeSpan StarvationTime;
        readonly object Sync;
        readonly Func<T> LoadAction;

        /// <summary>
        /// Predispone la cache a rinfrescarsi con l'azione indicata quando è trascorso il tempo previsto
        /// </summary>
        /// <param name="Duration">Tempo di validità dell'ultima azione di rinfresco</param>
        /// <param name="LoadAction">Azione di rinfresco che, se in eccezione, mantiene il valore precedente per un ottavo del tempo previsto</param>
        public CacheProvider(TimeSpan Duration, Func<T> LoadAction)
        {
            this.Sync = new object();
            this.LoadAction = LoadAction;
            this.StarvationTime = Duration;
            ExpiryTimestamp = DateTime.MinValue;
            Cache = new T();            //Questo valore di default viene mantenuto in caso di eccezione nella prima Load Action
        }

        public T Instance
        {
            get
            {
                lock (Sync)
                {
                    DateTime adessoUtc = DateTime.UtcNow;
                    if (adessoUtc >= ExpiryTimestamp)
                    {
                        Load(adessoUtc);
                    }
                }
                return Cache;
            }
        }

        public T FreshInstance
        {
            get
            {
                Load(DateTime.UtcNow);
                return Cache;
            }
        }

        public void Clear()
        {
            Cache = new T();
            ExpiryTimestamp = DateTime.MinValue;
        }

        private void Load(DateTime adessoUtc)
        {
            lock (Sync)
            {
                try
                {
                    Cache = LoadAction();
                    ExpiryTimestamp = adessoUtc + StarvationTime;
                }
                catch (Exception ex)
                {
                    LoggerManager.Warn($"Unable to update CacheProvider keep old value. {ex.Message} / {ex.InnerException.Message}");
                    ExpiryTimestamp = adessoUtc + TimeSpan.FromTicks(StarvationTime.Ticks >> 3);
                }
            }
        }
    }
}
