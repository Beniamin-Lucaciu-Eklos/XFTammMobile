using System;
using System.Collections.Generic;
using System.Timers;

namespace PersistentStore
{
    /// <summary>
    /// Esecuzione ritardata di un metodo sugli elementi di una Lista
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class CacheExecutor<T>
    {
        List<T> Cache;
        TimeSpan Delay;
        Timer Clock;
        readonly Func<List<T>, bool> HandlerAction;
        readonly object Sync;
        public bool RetriggerOnFail { get; set; }
        public bool RestartOnAdd { get; set; }

        public CacheExecutor(TimeSpan Delay, Func<List<T>, bool> HandlerAction)
        {
            Cache = new List<T>();
            Sync = new object();
            this.HandlerAction = HandlerAction;
            this.Delay = Delay;
            Clock = null;
            RestartOnAdd = true;
            RetriggerOnFail = true;
        }

        private void OnTimedEvent(Object source, ElapsedEventArgs e)
        {
            List<T> tmp;
            lock (Sync)
            {
                tmp = Cache;
                Cache = new List<T>();
            }
            if (!HandlerAction(tmp))
            {
                lock (Sync)
                {
                    Cache.AddRange(tmp);
                }
                if (RetriggerOnFail)
                {
                    Clock.Stop();
                    Clock.Interval = Delay.TotalMilliseconds;
                    Clock.Start();
                }
            }
        }
        public void Add(T item)
        {
            lock (Sync)
            {
                Cache.Add(item);
                if (Clock == null)
                {
                    Clock = new Timer();
                    Clock.AutoReset = false;
                    Clock.Elapsed += OnTimedEvent;
                    Clock.Interval = Delay.TotalMilliseconds;
                }
                else if (RestartOnAdd)
                {
                    Clock.Stop();
                    Clock.Interval = Delay.TotalMilliseconds;
                }
                Clock.Start();
            }
        }
        public void Remove(T item)
        {
            lock (Sync)
            {
                Cache.Remove(item);
                if (Cache.Count == 0)
                {
                    Clock.Stop();
                    Clock = null;
                }
            }
        }
        public int Count { get { lock (Sync) return Cache.Count; } }
    }
}
