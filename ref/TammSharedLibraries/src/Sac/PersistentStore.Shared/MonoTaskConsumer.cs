using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace PersistentStore
{
    /// <summary>
    /// Classe per task che solitamente vengono eseguiti saltuariamente
    /// Un solo task consumer viene generato per smaltire i dati nella coda (riempita tramite metodo Post).
    /// Se non ci sono dati il task termina.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class MonoTaskConsumer<T>
    {
        protected bool empty; //accedere solo sotto lock!!
        bool enabled;
        readonly protected Queue<T> queue;
        readonly protected object sync;
        CancellationTokenSource cts;

        protected MonoTaskConsumer()
        {
            empty = true;
            enabled = true;
            sync = new object();
            cts = null;
            queue = new Queue<T>();
        }

        public void Post(T item)
        {
            lock(sync)
            {
                queue.Enqueue(item);
                if (empty)
                {
                    empty = false;
                    if (enabled)
                    {
                        cts = new CancellationTokenSource();
                        Task.Run(() => Run(cts.Token), cts.Token);
                    }
                }
            }
        }

        /// <summary>
        /// Abilita la generazione del consumer task (e se possibile lo avvia immediatamente)
        /// </summary>
        /// <remarks> Da provare </remarks>
        public void Start()
        {
            lock (sync)
            {
                enabled = true;
                if (queue.Count > 0)
                {
                    cts = new CancellationTokenSource();
                    Task.Run(() => Run(cts.Token));
                }
            }
        }

        /// <summary>
        /// Disabilita la generazione del Consumer Task (ed interrompe il task eventualmente attivo)
        /// </summary>
        /// <remarks> Da provare </remarks>
        public void Stop()
        {
            lock (sync)
            {
                enabled = false;
                if (cts != null)
                {
                    cts.Cancel();
                    cts.Dispose();
                    cts = null;
                }
            }
        }

        protected abstract void Run(CancellationToken ct);
    }
    
    /// <summary>
    /// La action fornita 'consuma' gli elementi uno alla volta nell'ordine con cui sono stati inseriti
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class MonoTaskSingleConsumer<T> : MonoTaskConsumer<T>
    {
        Action<T> action;

        public MonoTaskSingleConsumer(Action<T> action)
        {
            this.action = action;
        }

        protected override void Run(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                T item;
                lock (sync)
                    item = queue.Dequeue();
                action(item);   //Fuori lock!
                lock (sync)
                    if (queue.Count == 0)
                    {
                        empty = true;
                        break;
                    }
            }
        }
    }

    /// <summary>
    /// La action fornita 'consuma' gli elementi presenti in coda tutti assieme
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class MonoTaskBulkConsumer<T> : MonoTaskConsumer<T>
    {
        readonly Action<IEnumerable<T>> action;

        public MonoTaskBulkConsumer(Action<IEnumerable<T>> action)
        {
            this.action = action;
        }

        protected override void Run(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                List<T> items = new List<T>(queue.Count);
                lock (sync)
                    while (queue.Count > 0)
                        items.Add(queue.Dequeue());
                action(items);   //Fuori lock!
                lock (sync)
                    if (queue.Count == 0)
                    {
                        empty = true;
                        break;
                    }
            }
        }
    }
}
