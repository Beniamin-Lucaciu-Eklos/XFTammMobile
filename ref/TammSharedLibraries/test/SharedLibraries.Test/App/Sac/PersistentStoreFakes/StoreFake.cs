using PersistentStore;
using PersistentStore.FileStore;
using SharedDataStore;
using System.Collections.Generic;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class StoreFake : IRegistryReader, IRegistryWriter, ITraceMeasuresReader, ITraceMeasureWriter, IResultWriter, IResultReader,
        ICommunicationReader, ICommunicationWriter, IDirectiveReader, ISMSReader, ISMSWriter,
        ISmsQueueReader, ISmsQueueWriter
{
    // class as singleton
    static readonly StoreFake instance = new StoreFake();

    // costruttore non invocabile
    private StoreFake()
    {
        changesMonitor = new Watcher();

        //Francesco: se il PersistentStore è usato al di fuori del SAC, come ad esempio nell'SmsServer, queste due istruzioni 
        //possono generare eccezioni.
        //Nella creazione dei Watchers infatti si usavano delle voci di configurazione di AppConfig, ma se siamo fuori dal SAC, 
        //tali voci potrebbero non esserci, e potrebbe non esserci nemmeno la AppConfig, quindi, prima di creare un watcher, bisogna
        //controllare che la stringa in configurazione sia presente.
        //Non solo. Molte delle proprietà di get e set facevano riferimento ai watchers senza controllare che non fossero null, 
        //avendo subordinato la creazione dei watcher alla presenza delle voci di AppConfig poteva accadere che i watchers fossero 
        //null e questo generava una eccezione quando, nei metodi di set e di get, si faceva riferiment ai watchers.
        //Ho inserito i controlli e adesso non si hanno più eccezioni neanche se la AppConfig è assente. 
        //Ricordiamoci però, che quando si aggiunge un watcher è necessario mettere i controlli sulla presenza delle voci di 
        //configurazione usate e nei metodi get e set delle proprietà che accedono al watcher stesso. 
    }

    // macchina a stati del sistema SAC
    // watcher per la notifica di aggiornamenti
    Watcher changesMonitor;

    #region Instance by interface

    public static IRegistryWriter RegistryWriter
    {
        get
        {
            return instance;
        }
    }

    public static IRegistryReader RegistryReader
    {
        get
        {
            return instance;
        }
    }

    public static ITraceMeasuresReader TraceMeasuresReader
    {
        get
        {
            return instance;
        }
    }

    public static ITraceMeasureWriter TraceMeasuresWriter
    {
        get
        {
            return instance;
        }
    }

    public static IResultWriter ResultWriter
    {
        get
        {
            return instance;
        }
    }

    public static IResultReader ResultReader
    {
        get
        {
            return instance;
        }
    }

    public static ICommunicationWriter CommunicationWriter
    {
        get
        {
            return instance;
        }
    }

    public static ICommunicationReader CommunicationReader
    {
        get
        {
            return instance;
        }
    }

    public static IDirectiveReader DirectiveReader
    {
        get
        {
            return instance;
        }
    }

    public static ISMSReader SMSReader
    {
        get
        {
            return instance;
        }
    }

    public static ISMSWriter SMSWriter
    {
        get
        {
            return instance;
        }
    }

    public static ISmsQueueReader SmsQueueReader
    {
        get
        {
            return instance;
        }
    }

    public static ISmsQueueWriter SmsQueueWriter
    {
        get
        {
            return instance;
        }
    }

    #endregion

    #region IRegistryWriter               

    public bool RenewDTMStore(Dictionary<string, Parameters> sd)
    {
        // renew all store, in case we need resync
        return FileOperations.RenewDTMStore(sd);
    }

    public bool RenewPDRStore(Dictionary<string, DeviceRegistry> sd)
    {
        // renew all store, in case we need resync
        return FileOperations.RenewPDRStore(sd);
    }

    #endregion

    #region IRegistryReader

    public bool AddPDRAddedHandler(PDRAddedEventHandler handler)
    {
        bool res = false;

        if (!changesMonitor.PDREventHasListeners())
        {
            changesMonitor.OnPDRAdded += handler;
            changesMonitor.PDRMonitoring = true;
            res = true;
        }

        return res;
    }

    public void RemovePDRAddedHandler(PDRAddedEventHandler handler)
    {
        changesMonitor.PDRMonitoring = false;
        changesMonitor.OnPDRAdded -= handler;
    }

    public bool AddStationsRenewHandler(StationsRenewEventHandler handler)
    {
        bool res = false;
        if (!changesMonitor.StationsEventHasListeners())
        {
            changesMonitor.OnStationsRenewed += handler;
            changesMonitor.StationsMonitoring = true;
            res = true;
        }
        return res;
    }

    public bool AddStoreRenewHandler(PDRStoreRenewEventHandler handler)
    {
        bool res = false;
        if (!changesMonitor.PDRStoreEventHasListeners())
        {
            changesMonitor.OnPDRStoreRenewed += handler;
            changesMonitor.PDRStoreMonitoring = true;
            res = true;
        }
        return res;
    }

    public void RemoveStoreRenewHandler(PDRStoreRenewEventHandler handler)
    {
        changesMonitor.PDRStoreMonitoring = false;
        changesMonitor.OnPDRStoreRenewed -= handler;
    }

    public Dictionary<string, DeviceRegistry> GetPDRStore()
    {
        return FileOperations.GetPDRStore();
    }

    public Dictionary<string, DeviceRegistry> GetPDRCsv()
    {
        return FileOperations.GetPDRCsv();
    }

    public Dictionary<string, Parameters> GetDTMStore()
    {
        return FileOperations.GetDTMStore();
    }

    #endregion

    #region IResultWriter

    public bool DeleteBinaryResult(NetworkCommunicationsReport result)
    {
        return FileOperations.DeleteBinaryResult(result);
    }

    public string AddBinaryResult(NetworkCommunicationsReport result)
    {
        return FileOperations.AddBinaryResult(result);
    }

    public string AddBinaryResult(NetworkCommunicationsReport result, string extension)
    {
        return FileOperations.AddBinaryResult(result, extension);
    }

    public string RejectBinaryResult(NetworkCommunicationsReport result)
    {
        return FileOperations.RejectBinaryResult(result);
    }

    public string RejectBinaryResult(NetworkCommunicationsReport result, string extension)
    {
        return FileOperations.RejectBinaryResult(result, extension);
    }

    public bool AddResult(StrategyResultFake result)
    {
        return StrategyFileOperationsFake.AddStrategyResult(result);
    }

    public bool AddResult(IStrategyResult result)
    {
        return StrategyFileOperationsFake.AddStrategyResult((StrategyResultFake)result);
    }

    #endregion

    #region IResultReader

    public bool AddResultAddedHandler(ResultAddedEventHandler handler)
    {
        bool res = false;

        if (!changesMonitor.ResultEventHasListeners())
        {
            changesMonitor.OnResultAdded += handler;
            changesMonitor.ResultMonitoring = true;
            res = true;
        }

        return res;
    }

    #endregion

    #region ICommunicationWriter

    public bool AddRejectedSms(SMSCommunication sc)
    {
        return FileOperations.AddRejectedSms(sc);
    }

    public void DeleteInboxedSms(string fileName)
    {
        FileOperations.DeleteInboxedSms(fileName);
    }

    //public bool AddRejectedPush(StrategyCommunication sc)
    //{
    //    return FileOperations.AddRejectedPush(sc);
    //}

    #endregion

    #region ICommunicationReader

    public bool AddCommunicationAddedHandler(CommunicationAddedEventHandler handler)
    {
        bool res = false;

        if (!changesMonitor.CommunicationEventHasListeners())
        {
            changesMonitor.OnCommunicationAdded += handler;
            changesMonitor.CommunicationMonitoring = true;
            res = true;
        }

        return res;
    }

    public void RemoveCommunicationAddedHandler(CommunicationAddedEventHandler handler)
    {
        changesMonitor.CommunicationMonitoring = false;
        changesMonitor.OnCommunicationAdded -= handler;
    }

    #endregion

    #region IDirectiveReader

    public bool SetDirectiveAddedHandler(DirectiveAddedEventHandler handler)
    {
        return changesMonitor.DirectiveAddHandler(handler);
    }

    //public void RemoveDirectiveAddedHandler(DirectiveAddedEventHandler handler)
    //{
    //    changesMonitor.OnDirectiveAdded -= handler;
    //}

    #endregion

    #region ITraceMeasuresReader
    public Dictionary<string, List<string>> GetTraceMeasuresStore()
    {
        return FileOperations.GetTraceMeasuresStore();
    }

    public bool AddTraceMeasuresRenewHandler(TraceMeasuresRenewEventHandler handler)
    {
        bool res = false;
        if (!changesMonitor.TraceMeasuresEventHasListeners())
        {
            changesMonitor.OnTraceMeasuresRenew += handler;
            changesMonitor.TraceMeasuresMonitoring = true;
            res = true;
        }
        return res;
    }

    public void RemoveTraceMeasuresRenewHandler(TraceMeasuresRenewEventHandler handler)
    {
        changesMonitor.TraceMeasuresMonitoring = false;
        changesMonitor.OnTraceMeasuresRenew -= handler;
    }

    #endregion

    #region ITraceMeasureWriter

    public bool RenewTraceMeasure(Dictionary<string, List<string>> sd)
    {
        // renew all store, in case we need resync
        return FileOperations.RenewTraceMeasure(sd);
    }

    public bool RenewTraceMeasureLastTime(Dictionary<string, List<string>> sd)
    {
        // renew all store, in case we need resync
        return FileOperations.RenewTraceMeasureLastTime(sd);
    }

    #endregion

    #region ISMSReader

    //Usato solo dall'SmsServer per leggere gli SMS nella Outgoing directory del SAC
    //Il SAC mette gli SMS nella Outgoing directory, e l'SmsServer li legge per inoltrarli
    public SmsDataFromSAC GetOutgoingSms(string fileName)
    {
        return FileOperations.GetOutgoingSms(fileName);
    }

    //Usato solo dall'SmsServer per cancellare i file degli SMS nella Outgoing directory del SAC 
    //dopo averli letti
    public void DeleteOutgoingSms(string fileName)
    {
        FileOperations.DeleteOutgoingSms(fileName);
    }

    #endregion

    #region ISMSWriter

    //Usato solo dal SAC per scrivere gli SMS nella Outgoing directory
    public bool AddOutgoingSms(SmsDataFromSAC smsData, string outgoingSmsDir)
    {
        return FileOperations.AddOutgoingSms(smsData, outgoingSmsDir);
    }

    //Usato solo dall'SmsServer per scrivere gli SMS nella Incoming directory del SAC
    public bool AddIncomingSms(SmsDataToSAC smsData, string incomingSMSDir)
    {
        return FileOperations.AddIncomingSms(smsData, incomingSMSDir);
    }

    #endregion

    #region ISmsQueueReader

    //Usato solo dall'smsServer all'avvio per leggere la coda di eventuali SMS provenienti dal SAC
    //che non erano stati inoltrati verso la PSTI ed erano stati salvati al precedente spegnimento.
    public List<SmsDataFromSAC> readSmsFromSacList(string dirName)
    {
        return FileOperations.readSmsFromSacList(dirName);
    }

    //Usato solo dall'smsServer all'avvio per leggere la coda di eventuali SMS destinati al SAC che 
    //non erano stati inoltrati ed erano stati salvati al precedente spegnimento.
    public List<SmsDataToSAC> readSmsToSacList(string dirName)
    {
        return FileOperations.readSmsToSacList(dirName);
    }

    #endregion

    #region ISmsQueueWriter

    //Usato solo dall'smsServer allo spegnimento per salvare la coda di eventuali SMS ricevuti dal SAC e non inoltrati alla PSTI
    public void writeSmsFromSacQueue(Queue<SmsDataFromSAC> smsQueue, string dirName)
    {
        FileOperations.writeSmsFromSacQueue(smsQueue, dirName);
    }

    //Usato solo dall'smsServer per cancellare il file contenente la coda di eventuali SMS ricevuti dal SAC e non inoltrati alla PSTI
    public void deleteSmsFromSacQueueFile(string dirName)
    {
        FileOperations.deleteSmsFromSacQueueFile(dirName);
    }

    //Usato solo dall'smsServer allo spegnimento per salvare la coda di eventuali SMS che ancora non sono stati inoltrati verso il SAC
    public void writeSmsToSacQueue(Queue<SmsDataToSAC> smsQueue, string dirName)
    {
        FileOperations.writeSmsToSacQueue(smsQueue, dirName);
    }

    //Usato solo dall'smsServer per cancellare il file contenente la coda di eventuali SMS che ancora non sono stati inoltrati verso il SAC
    public void deleteSmsToSacQueueFile(string dirName)
    {
        FileOperations.deleteSmsToSacQueueFile(dirName);
    }

    #endregion
}
