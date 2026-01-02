using PersistentStore;
using PersistentStore.FileStore;
using SharedDataStore;
using System.Collections.Generic;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacStore : IRegistryReader, IRegistryWriter, IResultWriter, IResultReader,
        ICommunicationReader, ICommunicationWriter, IDirectiveReader, ISMSReader, ISMSWriter,
        ISmsQueueReader, ISmsQueueWriter
{
    // class as singleton
    static readonly TMSacStore instance = new TMSacStore();

    // costruttore non invocabile
    private TMSacStore() { }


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

    public bool AddResult(IStrategyResult result)
    {
        return TMSacStrategyFileOperations.AddStrategyResult((TMSacStrategyResult)result);
    }

    #endregion

    #region IResultReader

    public bool AddResultAddedHandler(ResultAddedEventHandler handler)
    {
        return false;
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
        return false;
    }

    public void RemoveCommunicationAddedHandler(CommunicationAddedEventHandler handler)
    {
    }

    #endregion

    #region IDirectiveReader

    public bool SetDirectiveAddedHandler(DirectiveAddedEventHandler handler)
    {
        return false;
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
