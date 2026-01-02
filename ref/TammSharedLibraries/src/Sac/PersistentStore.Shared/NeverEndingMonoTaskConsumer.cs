using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace PersistentStore
{
    /// <summary>
    /// Classe per task che solitamente sono sempre in esecuzione:
    /// Un solo task consumer viene generato per smaltire i dati nella coda (riempita tramite metodo Post).
    /// Il task viene avviato alla prima necessità e non termina più, ma si ferma su un semaforo in attesa di nuovi dati da consumare.
    /// </summary>
    public class NeverEndingMonoTaskConsumer<T> : Interfacce.IPusher<T>
    {
        readonly Action<T> HandlerAction;
        Task MainTask;

        public NeverEndingMonoTaskConsumer(Action<T> myAction) : this(null, myAction) { }
        public NeverEndingMonoTaskConsumer(MTBQueue<T> buffer, Action<T> myAction)
        {
            if (buffer != null)
                source_buffer = buffer;
            else if (source_buffer == null)
                source_buffer = new MTBQueue<T>();
            HandlerAction = myAction;
        }
        public void Start()
        {
            if (cts == null)
            {
                cts = new CancellationTokenSource();
                LoggerManager.Debug("NeverEndingMonoTaskConsumer - Starting");
                MainTask = Task.Run(RealTimePush, cts.Token);
            }
        }

        public void Stop()
        {           
            LoggerManager.Debug("NeverEndingMonoTaskConsumer - Stopping");
            cts?.Cancel();
            if (MainTask != null)
            {
                LoggerManager.Debug("NeverEndingMonoTaskConsumer - Waiting for task to finish...");
                MainTask.Wait(); 
                LoggerManager.Debug("NeverEndingMonoTaskConsumer - ... finish");
            }
            cts?.Dispose();
        }

        public void CollectData(T t)
        {
            Start();
            source_buffer.Enqueue(t);
            ++Totale;
        }

        ulong Totale;
        public ulong TotalCount { get { return Totale; } }
        public int ActualCount { get { return source_buffer.Count; } }

        CancellationTokenSource cts;
        protected readonly MTBQueue<T> source_buffer;
        async Task RealTimePush()
        {
            CancellationToken Tok = cts.Token;
            while (!Tok.IsCancellationRequested)
            {
                try
                {
                    //Refactory: introdurre il Cancellation Token per interrompere l'attesa senza bisogno del TimeOut
                    T dati = await source_buffer.DequeueAsync(TimeSpan.FromSeconds(15));
                    if (dati != null)
                    {
                        //LoggerManager.Debug("Start executing: ", dati);
                        HandlerAction(dati);
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("[NeverEndingMonoTaskConsumer] Exception: " + ex.Message, ex);
                }
            }
            OnClose();
            LoggerManager.Warn("[NeverEndingMonoTaskConsumer] Task closed");
        }
        protected virtual void OnClose() { }
    }

    public class NeverEndingMonoTaskConsumerCloseSafe<T> : NeverEndingMonoTaskConsumer<T>
    {
        readonly string BackupFileName;
        public NeverEndingMonoTaskConsumerCloseSafe(Action<T> myAction, string backupfilename) : this(null, myAction, backupfilename) { }
        public NeverEndingMonoTaskConsumerCloseSafe(MTBQueue<T> buffer, Action<T> myAction, string backupfilename) : base(buffer, myAction)
        {
            BackupFileName = backupfilename;
            if (System.IO.File.Exists(backupfilename))
                try
                {
                    T[] tmp;
                    using (System.IO.FileStream fs = System.IO.File.OpenRead(BackupFileName))
                    {
                        tmp = ProtoBuf.Serializer.Deserialize<T[]>(fs);
                    }
                    foreach (T item in tmp)
                    {
                        CollectData(item);
                    }
                    System.IO.File.Delete(backupfilename);
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("Exception: " + ex.Message, ex);
                }
        }
        protected override void OnClose()
        {
            try
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
                T[] itemToSave = source_buffer.GetSnapshot();
                if (itemToSave != null && itemToSave.Length > 0)
                {
                    LoggerManager.Info($"Start save {itemToSave.Length} StrategyResult in {BackupFileName}");
                    using (System.IO.FileStream fs = System.IO.File.OpenWrite(BackupFileName))
                    {
                        ProtoBuf.Serializer.Serialize(fs, itemToSave);
                    }
                    LoggerManager.Info($"Saved {itemToSave.Length} StrategyResult in {sw.Elapsed.TotalSeconds} seconds");
                }              
                sw.Stop();
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception: " + ex.Message, ex);
            }
        }
    }
}
