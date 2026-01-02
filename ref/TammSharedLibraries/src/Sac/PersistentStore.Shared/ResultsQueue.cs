using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PersistentStore
{
    //Multi Thread Blocking Queue
    public class MTBQueue<T>
    {
        protected Queue<T> InternalQueue = new Queue<T>();
        protected Object QueueLock = new Object();
        protected SemaphoreSlim DataAvailable = new SemaphoreSlim(0, int.MaxValue);
        protected uint inputs;    //Numero elementi entrati nella coda

        public uint NInputs { get { return inputs; } }
        public int Count { get { return InternalQueue.Count; } }

        public void Enqueue(T item)
        {
            lock (QueueLock)
            {
                InternalQueue.Enqueue(item);
                DataAvailable.Release();
                ++inputs;
            }
        }

        public void Clear()
        {
            lock(QueueLock)
            {
                InternalQueue = new Queue<T>();
                //if (DataAvailable.CurrentCount!=0)
                //    DataAvailable.Release(DataAvailable.CurrentCount);
            }
        }

        public T[] GetSnapshot()
        {
            return InternalQueue.Where(t => t != null).ToArray();
        }

        protected bool WaitOne(int iTimeOut)
        {
            return DataAvailable.Wait(iTimeOut);
        }
        protected bool WaitOne(int iTimeOut, CancellationToken ct)
        {
            return DataAvailable.Wait(iTimeOut, ct);
        }
        protected bool WaitOne(CancellationToken ct)
        {
            DataAvailable.Wait(ct);
            return true;
        }
        public bool Dequeue(out T item, int iTimeOut)
        {
            CancellationToken unused = new CancellationToken(false);
            return Dequeue(out item, iTimeOut, unused);
        }
        public virtual bool Dequeue(out T item, int iTimeOut, CancellationToken ct)
        {
            if (WaitOne(iTimeOut, ct))
            {
                lock (QueueLock)
                {
                    if (InternalQueue.Count > 0)        //Modifica introdotta per effetto della Clear che potrebbe rimuovere elementi senza occupare il semaforo
                    {
                        item = InternalQueue.Dequeue();
                        return true;
                    }
                }
            }
            item = default(T);
            return false;
        }
        public bool Dequeue(out T item, CancellationToken ct)
        {
            return Dequeue(out item, Timeout.Infinite, ct);
        }

        //Introdurre il CancellationToken per consentire di interrompere l'attesa
        public async Task<T> DequeueAsync(TimeSpan TimeOut)
        {
            return await DequeueAsync((int)TimeOut.TotalMilliseconds);
        }
        public async Task<T> DequeueAsync(int iTimeOut)
        {
            if (await DataAvailable.WaitAsync(iTimeOut))
            {
                //Il semaforo non garantisce l'accesso unico
                //occorre usare una lock per manipolare la Coda che di suo non è ThreadSafe
                lock (QueueLock)
                {
                    return InternalQueue.Dequeue();
                }
            }
            return default(T);
        }

        /// <summary>
        /// Un'array di max elementi preso dalla coda, se la coda è vuota attente per il timeout altrimenti ritorna subito quello che c'è
        /// </summary>
        /// <param name="TimeOut"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public async Task<T[]> DequeueAsync(TimeSpan TimeOut, int max)
        {
            if (await DataAvailable.WaitAsync((int)TimeOut.TotalMilliseconds))
            {
                //Il semaforo non garantisce l'accesso unico
                //occorre usare una lock per manipolare la Coda che di suo non è ThreadSafe
                lock (QueueLock)
                {
                    int limit = Math.Min(max, InternalQueue.Count);
                    T[] result = new T[limit];
                    for (int i = 0; i < limit; i++)
                        result[i] = InternalQueue.Dequeue();
                    for (int i = 1; i < limit; i++)
                        DataAvailable.Wait();
                    return result;
                }
            }
            return null;
        }

    }

    //Multi Thread Blocking Spaced Queue
    public class MTBSQueue<T> : MTBQueue<T>
    {
        protected AutoResetEvent Spacer;
        readonly System.Timers.Timer Reload;

        public MTBSQueue() : this(TimeSpan.FromSeconds(1)) { }

        public MTBSQueue(TimeSpan delay)
        {
            if (delay >= TimeSpan.Zero)
            {
                Spacer = new AutoResetEvent(true);
                Reload = new System.Timers.Timer(delay.TotalMilliseconds);
                Reload.Elapsed += start_enable;
                Reload.AutoReset = false;
                Reload.Enabled = false;
            }
            else
            {
                Spacer = null;
                Reload = null;
            }
        }
        private void start_enable(object sender, EventArgs e)
        {
            Spacer.Set();
        }

        public override bool Dequeue(out T item, int iTimeOut, CancellationToken ct)
        {
            if (base.Dequeue(out item, iTimeOut, ct))
            {
                if (Reload != null)
                {
                    Spacer.WaitOne(iTimeOut);
                    Reload.Start();
                }
                return true;
            }
            else
                return false;
        }
    }
}
