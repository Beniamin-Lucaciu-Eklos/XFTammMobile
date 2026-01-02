using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    //Nota: Il FIORENTINI_HM_ICON è un ibrido tra un Fiorentini GPRS e un meter che adotta le CF della UNITS-13.
    //Anche il suo codice è un ibrido: per comodità infatti, la strategia (e l'helper dei comandi) derivano dalla strategia
    //base Samgas. 
    //Il suo DataManager invece, deriva da quello degli ICON, che a sua volta deriva da quello per la UNITS-13

    public class DlmsUniTsPp4FiorentiniHmIconGprsStrategyTnv : DlmsUniTspp4SamgasStrategyTnv
    {
        public DlmsUniTsPp4FiorentiniHmIconGprsStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTs13Pp4HmIconDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);

            BaseDataMan.EventsInfoMapper = EventInfoMapper;

            //Supporta la getRequest con list
            IsGetWithListSupported = true;

            //Per i GPRS UNITS13 le curve sono abilitate di default perchè la CF la chiediamo noi 
            HourlyLoadProfiles.IsImplemented = true;
            HourlyLoadProfiles.IsModuleActive = true;
            HourlyLoadProfiles.ActivationDate = DateTime.MinValue;
            (BaseDataMan as DlmsUniTs13Pp4HmIconDataManagerTnv).HourlyProfileEnabled = true;

            //Gestione della versione FW
            DeviceFirmwareVersion = new SamgasFirmwareVersion(anagrafica.VF);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");

            //FIORENTINI_HM_ICON_GPRS ha una dimensione massima di 504 bytes, senza supporto della risposta a blocchi
            //Al massimo risponde con 45 campioni orari, quindi si deve chiedere un giorno per volta.
            MAX_DAYS_NUMBER_PER_REQUEST_OF_HOUR = 1;
            CreateDlmsBlockRequestHelper(BaseDataMan as DlmsDataManagerTnv);

            //Si limitano anche gli eventi. Sia la dimensione del pacchetto, sia la richieste all'interno della stessa chiamata,
            //per non farla durare troppo.
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 12;
            MAX_NUMBER_OF_EVENTS_REQ_PER_SESSION = 7; //Totale di 7x12=84 eventi a chiamata.

            //Gestione dell'ICCID
            EnableICCID = true; //Il FIORENTINI_HM_ICON_GPRS ha l'ICCID
        }

        //Si abilita il recupero delle informazioni periodiche
        protected override bool DBaseReadRequired { get { return true; } }

        //Si abilita il recupero degli eventi
        protected override bool MetrologicalEventReadRequired { get { return true; } }

        protected override bool DBCustomAcquisition()
        {
            return true;
        }

        protected override void PreSetFirmwareUpdateParameters()
        {
            //450 bytes per il FIORENTINI_HM_ICON_GPRS, come specificato dalla UNITS-12 in poi.
            //Non limitiamo la durata della comunicazione nè il numero di pacchetti perchè è un GPRS e non sappiamo neppure se ha il SuperCap o meno.
            MaxConnectionLengthInSeconds = 7200; //2 ore, per sicurezza, ma non dovrebbe mai arrivare a tanto
            MaxNumberOfMessagesPerDownloadSession = 10000;
            FiorentiniImageBlockSize = 450;
        }

        #region CF to read

        protected override DlmsObjectId GetCFToRead(bool PrepaidMode)
        {
            //Override uguale a quello della UniTs13Strategy, ma le gerarchie di derivazione sono diverse, quindi va copiato qua.
            //All'HM_ICON_GPRS chiediamo la CF63, perchè ha le CF della UNITS 13
            return DlmsObjectId.CompactFrame63;
        }

        protected override DlmsObjectId GetCFToReadSnapshot()
        {
            // Override uguale a quello della UniTs13Strategy, ma le gerarchie di derivazione sono diverse, quindi va copiato qua.
            //All'HM_ICON_GPRS chiediamo la CF65, perchè ha le CF della UNITS 13
            return DlmsObjectId.CompactFrame65;
        }

        #endregion CF to read


        //Si deve fare l'override perchè nel base si esegue sulla base della versione fw 
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
        }


        #region COMANDI FIORENTINI_HM_ICON_GPRS ==============================================================================================================

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get { return new UniTsHmIconGprsCommandsFromMdmTnv(this); }
        }


        public class UniTsHmIconGprsCommandsFromMdmTnv : UniTsSamgasCommandsFromMdmTnv
        {
            public UniTsHmIconGprsCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy)
            {
            }

            //Override necessario perchè l'ICON_GPRS non ha la valvola
            public override List<DlmsRequestData> CommandDisconnectControl(PreProtected_DisconnectControl mcr)
            {
                LoggerManager.Warn($"{currentStrategy.IDTLT} - Cannot send Disconenct Control to HM_ICON_GPRS");
                return new List<DlmsRequestData>();
            }

            //Override necessario perchè il base fa distinzione sulle versioni firmware. Qui non servono
            protected override void BuildParameterForPdrSet(DataParametersBuilder dpb, string sPDRcode)
            {
                dpb.AddVisibleString(sPDRcode);
            }
        }

        #endregion COMANDI FIORENTINI_HM_ICON_GPRS =========================================================================================

    }









    //public class DlmsUniTsPp4FiorentiniHmIconGprsStrategyTnv : DlmsUniTs13StrategyTnv
    //{
    //    public DlmsUniTsPp4FiorentiniHmIconGprsStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
    //    {
    //        BaseDataMan = new DlmsUniTs13Pp4HmIconDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);

    //        //Gestione della versione FW
    //        DeviceFirmwareVersion = new VersionHelperHmIconTnv(anagrafica.VF);
    //        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");

    //        //Inizio della comunicazione
    //        StartCommunication = TimeSpan.FromTicks(DateTime.UtcNow.Ticks).TotalSeconds;

    //        //FIORENTINI_HM_ICON_GPRS ha una dimensione massima di 504 bytes, senza supporto della risposta a blocchi
    //        //Al massimo risponde con 45 campioni orari, quindi si deve chiedere un giorno per volta.
    //        MAX_DAYS_NUMBER_PER_REQUEST_OF_HOUR = 1;
    //        CreateDlmsBlockRequestHelper(BaseDataMan as DlmsDataManagerTnv);

    //        //Si limitano anche gli eventi. Sia la dimensione del pacchetto, sia la richieste all'interno della stessa chiamata,
    //        //per non farla durare troppo.
    //        MAX_NUMBER_OF_EVENTS_PER_REQUEST = 12;
    //        MAX_NUMBER_OF_EVENTS_REQ_PER_SESSION = 7; //Totale di 7x12=84 eventi a chiamata.
    //    }

    //    //Probabilmente questa va lasciata qui. Purtroppo è una copia dell'override esistente nella strategia dei samgas, ma essendo le 
    //    //derivazioni diverse, dubito che s possa fare altrimenti. Siamo costretti ad accettare la duplicazione.
    //    protected override bool ReadClock(IStrategyResult sr, out TimeSpan ClockOffset, out TimeSpan NetLag)
    //    {
    //        //In caso di errore nella lettura della push ipotizzo un errore di FrameCounter e ne tento la rilettura in chiaro
    //        if (base.ReadClock(sr, out ClockOffset, out NetLag))
    //            return true;

    //        //A questo punto possono succedere 2 cose:
    //        // 1) il meter ha risposto con una CF21 oppure con una ExceptionResponse ed abbiamo allineato il FC, abbiamo rifatto la richiesta e tutto è regolare
    //        // 2) il meter non ha risposto perchè aveva già ricevuto 3 frame counter sbagliati oppure ha risposto con ScopeOfAccessViolated
    //        LoggerManager.Info($"ID {anagrafica.IDTLT} - Error reading daily measures. Updating FrameCounter before try again");
    //        RefreshRemoteManagmentFC();
    //        return base.ReadClock(sr, out ClockOffset, out NetLag);
    //    }


    //    protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
    //    {
    //        //[Lorenzo]
    //        //TODO !!!
    //        //DEBUG !!!
    //        //Introdotta per debug: rimuovere intero metodo
    //        EntitiesToRead.Clear();
    //        EntitiesToRead.Add((DlmsObjectId.CompactFrame61, DlmsAttributeId.Attr2));
    //        EntitiesToRead.Add((DlmsObjectId.CompactFrame62, DlmsAttributeId.Attr2));
    //        EntitiesToRead.Add((DlmsObjectId.CompactFrame64, DlmsAttributeId.Attr2));
    //    }

    //    #region Firmware dowload

    //    /// <summary>
    //    /// E' approssimativamente l'inizio della comunicazione, utilizzata per limitare la durata del collegamento
    //    /// Dovrebbe essere utilizzata solo per l'aggiornamento firmware
    //    /// </summary>
    //    protected double StartCommunication;

    //    /// <summary>
    //    /// Massima lunghezza permessa per la comunicazione in secondi. Usata solo per aggiornamento firmware
    //    /// </summary>
    //    protected double MaxConnectionLenghtInSeconds;
    //    protected double MaxDefaultConnectionLenghtInSecondsWithSuperCap { get { return 150; } }

    //    protected int? MaxBlocksThisCommunication = null;

    //    public override StatoComando ImageTransfer(string sIDTLT, List<DlmsDataParameter> lParamList)
    //    {
    //        CreateParametersForSupercap();
    //        return base.ImageTransfer(sIDTLT, lParamList);
    //    }


    //    //Occorre limitare la comunicazione. Qui si impostano i parametri per farlo
    //    protected void CreateParametersForSupercap()
    //    {
    //        MaxConnectionLenghtInSeconds = GetMaxConnectionLenght();
    //        MAX_NUMBER_Of_BLOCKS_PER_DOWNLOAD_SESSION = GetMaxNumberOfBlocks();
    //    }

    //    protected int GetMaxNumberOfBlocks()
    //    {
    //        if (!int.TryParse(ConfigurationManager.AppSettings["MaxBlocksDownloadSession"], out int Max))
    //            Max = 2500;  //Disabilitiamo per default la limitazione del numero di pacchetti, rimane solo quella sulla lunghezza della comunicazione 
    //        return Max;
    //    }

    //    protected double GetMaxConnectionLenght()
    //    {
    //        if (!double.TryParse(ConfigurationManager.AppSettings["MaxConnectionLenghtInSeconds"], out double Max))
    //            Max = MaxDefaultConnectionLenghtInSecondsWithSuperCap; //Diverso per GPRS ed NB-IoT (150 vs 115)
    //        return Max;
    //    }

    //    protected override int MaxNumberOfBlocksPerDownloadSession()
    //    {
    //        //Restituire il valore 0 dovrebbe bastare per interrompere l'invio e terminare la connessione

    //        //Prima controllo di non aver sforato la lunghezza massima della trasmissione
    //        //Molto pesante dal punto di vista delle performance ma l'operazione di aggiornamento firmware dovrebbe essere una tantum
    //        if (TimeSpan.FromTicks(DateTime.UtcNow.Ticks).TotalSeconds - StartCommunication >= MaxConnectionLenghtInSeconds)
    //        {
    //            LoggerManager.Info($"ID {anagrafica.IDTLT} - Firmware update will continue next communication");
    //            return 0;
    //        }

    //        //A questo punto ha senso avere anche un controllo sul numero di pacchetti da spedire? Converrebbe spedirli fino a che non si raggiunge il limite della comunicazione
    //        if (MaxBlocksThisCommunication == null)
    //        {
    //            //Lo valuto solo la prima volta perchè poi MessageSentCounter aumenta ogni volta che spedisco pacchetti
    //            //Non tiene conto di eventuali retry, scatterà il limite della massima lunghezza della sessione
    //            MaxBlocksThisCommunication = MAX_NUMBER_Of_BLOCKS_PER_DOWNLOAD_SESSION - baseProtocol.MessageSentCounter;
    //            return MaxBlocksThisCommunication > 0 ? (int)MaxBlocksThisCommunication : 0;
    //        }
    //        else
    //            return (int)MaxBlocksThisCommunication;
    //    }

    //    #endregion Firmware download



    //    #region Eventi

    //    //Nel FIORENTINI_HM_ICON_GPRS il metrological event logbook è zero-based, perciò anche se il counter ha valore X,
    //    //per accedere all'ultimo evento si deve usare l'indice (X-1).
    //    protected override bool CheckMetrologicalEvents(IStrategyResult sr, ushort cnt)
    //    {
    //        if (cnt == 0)
    //            return false;
    //        return base.CheckMetrologicalEvents(sr, (ushort)(cnt - 1));
    //    }

    //    #endregion Eventi



    //    #region COMANDI FIORENTINI_HM_ICON_GPRS ==============================================================================================================

    //    protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
    //    {
    //        get { return new UniTsHmIconGprsCommandsFromMdmTnv(this, false, false, UNITSType.TCP_GPRS); }
    //    }


    //    public class UniTsHmIconGprsCommandsFromMdmTnv : UniTs13CommandsFromMdmTnv
    //    {
    //        public UniTsHmIconGprsCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy, bool Use_UNITS_Strategy, bool useCF41, UNITSType type) : base(strategy, Use_UNITS_Strategy, useCF41, type)
    //        {
    //        }

    //        #region Override usati nel setting dell'AUTOCONNECT

    //        protected override List<DlmsRequestData> CommandAutoConnect(CallingWindow[] cwArray)
    //        {
    //            //Questo metodo è uguale al virtuale, definito nella DlmsBaseStrategyTnv.
    //            //Necessario fare così perché la DlmsUniTs12Pp4StrategyTnv ne fa un override che va a settare il PushSetup.
    //            //Essendo il FIORENTINI_HM_ICON_GPRS un GPRS, invece, quello che si deve settare è effettivamente l'AUTOCONNECT
    //            DataParametersBuilder listaParametri = composeAutoConnectParametersList(cwArray);
    //            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
    //            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr5, listaParametri.Lista));
    //            return lRequests;
    //        }


    //        protected override DataParametersBuilder composeAutoConnectParametersList(CallingWindow[] cwArray)
    //        {
    //            //Questo metodo è uguale all'override nella DlmsUniTspp4SamgasStrategyTnv. è necessario usare questo perché
    //            //si devono riempire tutte e quattro le finestre, mentre nel base non viene fatto. Non si può usare l'originale perchè le gerarchie
    //            //di derivazioni tra classi sono diverse. Quindi si copia. Peccato per la duplicazione del codice
    //            DataParametersBuilder listaParametri = new DataParametersBuilder();
    //            listaParametri.OpenArray();
    //            int size = cwArray.Length;
    //            if (size > 4)
    //                LoggerManager.Warn("Too many autoconnect windows, keeping only the first 4");
    //            for (int i = 0; i < size && i < 4; i++)
    //                FillCallingWindowParamList(listaParametri, cwArray[i]);
    //            for (int i = size; i < 4; i++)
    //                FillUnusedWindowParamList(listaParametri, i);
    //            listaParametri.CloseArray();
    //            return listaParametri;
    //        }

    //        /// <summary>
    //        /// Preparazione valori per una finestra 'dummy' da inserire in tutti gli slot non specificati dal comando
    //        /// </summary>
    //        /// <param name="n">Indice per diffeenziare le finestre</param>
    //        /// <returns>Struttura riempita come da indicazioni</returns>
    //        private void FillUnusedWindowParamList(DataParametersBuilder listaParametri, int n)
    //        {
    //            //Anche questo metodo è uguale a quello nella DlmsUniTspp4SamgasStrategyTnv. Essendo privato si potrebbe decidere
    //            //di rendere pubblico e statico l'altro per non duplicare codice. Per 7 righe non ne vale la pena: lasciamo ad ognuno il suo
    //            string tmp = (n % 24).ToString("X2");
    //            listaParametri.OpenStructure();
    //            listaParametri.AddOctetString("07DF010104" + tmp + "0000008000FF");
    //            listaParametri.AddOctetString("07DF010104" + tmp + "0500008000FF");
    //            listaParametri.CloseStructure();
    //        }

    //        #endregion Override usati nel setting dell'AUTOCONNECT


    //        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
    //        {
    //            //A differenza di quello che dice la specifica, il FIORENTINI_HM_ICON_GPRS vuole un array di visible string invece
    //            //che di OctetString
    //            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
    //            if (tipo == "GPRS")
    //            {
    //                DlmsValueAndType[] VisibleStringList = currentStrategy.AskForDestinationList();
    //                if (VisibleStringList == null)
    //                    return null;

    //                DataParametersBuilder DataParameter = new DataParametersBuilder();
    //                DataParameter.OpenArray();
    //                //Aggiungo la nuova destinazione come prima, poi ricopio tutte le altre così come erano
    //                DataParameter.AddVisibleString(indirizzo + ":" + porta);
    //                for (int i = 1; i < VisibleStringList.Length; i++)
    //                {
    //                    DataParameter.AddVisibleString((string)VisibleStringList[i].value);
    //                }
    //                DataParameter.CloseArray();
    //                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr6, DataParameter.Lista));
    //                return lRequests;
    //            }
    //            return null;
    //        }

    //    }

    //    #endregion COMANDI FIORENTINI_HM_ICON_GPRS =========================================================================================




    //}
}
