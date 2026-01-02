using SACObjects.Abstractions;
using SharedDataStore;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace PersistentStore.FileStore
{
    public class Watcher
    {
        // watcher per modifiche al file dell'anagrafica PDR (file unico)
        readonly FileSystemWatcher StationsWatcher; //Per il driver GRDF
        readonly FileSystemWatcher pdrStoreWatcher;
        // watcher per modifiche all'anagrafica PDR
        readonly FileSystemWatcher pdrWatcher;
        // watcher per risultati
        readonly FileSystemWatcher resultsWatcher;
        readonly FileSystemWatcher communicationWatcher;
        readonly FileSystemWatcher directiveWatcher;
        readonly FileSystemWatcher traceMeasuresWatcher;


        public event PDRAddedEventHandler OnPDRAdded;
        public event PDRStoreRenewEventHandler OnPDRStoreRenewed;
        public event StationsRenewEventHandler OnStationsRenewed;  //Per il driver GRDF
        public event ResultAddedEventHandler OnResultAdded;
        public event CommunicationAddedEventHandler OnCommunicationAdded;
        DirectiveAddedEventHandler OnDirectiveAdded;
        public event TraceMeasuresRenewEventHandler OnTraceMeasuresRenew;


        //Francesco: Il costruttore Watcher è chiamato nel costruttore del PersistentStore. Se il PersistentStore è usato al di 
        //fuori del SAC, come ad esempio nell'SmsServer, questa chiamata generava eccezioni null pointer.
        //Nella creazione dei Watchers infatti si usavano delle voci di configurazione di AppConfig, ma se siamo fuori dal SAC, 
        //tali voci potrebbero non esserci, e potrebbe non esserci nemmeno la AppConfig, quindi, prima di creare un watcher, bisogna
        //controllare che la stringa in configurazione sia presente.
        //Non solo. Molte delle proprietà di get e set facevano riferimento ai watchers senza controllare che non fossero null, 
        //avendo subordinato la creazione dei watcher alla presenza delle voci di AppConfig poteva accadere che i watchers fossero 
        //null e questo generava una eccezione quando, nei metodi di set e di get, si faceva riferiment ai watchers.
        //Ho inserito i controlli e adesso non si hanno più eccezioni neanche se la AppConfig è assente. 
        //Ricordiamoci però, che quando si aggiunge un watcher è necessario mettere i controlli sulla presenza delle voci di 
        //configurazione usate e nei metodi get e set delle proprietà che accedono al watcher stesso.

        public Watcher()
        {
            #region PdR Store -------------------------------------------------------------------------------
            //TMBL [SHARING Configuration]
            string pdrStorePath = SacApplication.Current.FileStorageOptions.PdrStorePath;

            if (!string.IsNullOrEmpty(pdrStorePath))
            {
                #region Stations.csv (per GRDF)

                /*

                StationsWatcher = new FileSystemWatcher() // attivato dalla sottoscrizione agli eventi
                {
                    Filter = FileOperations.FILE_CSV,
                    //TMBL [SHARING Configuration]
                    Path = Path.Combine(pdrStorePath, FileOperations.SUBFOLDER_MAIN),
                };
                //Anche se on sarebbe necessario uso tre metodi per gestire i tre tipi di evento. 
                //In realtà StationsWatcherCreated_Renew e StationsWatcherChanged_Renew sono uguali, ma uso lo stesso i due metodi
                //per separare la gestione dei due tipi di evento. Per adesso non serve ma magari in futuro si.
                //N.B. Nella procedura di aggiornamento file usata da GRDF viene lanciato solo l'evento di tipo Created
                StationsWatcher.Created += new FileSystemEventHandler(StationsWatcherCreated_Renew);
                StationsWatcher.Changed += new FileSystemEventHandler(StationsWatcherChanged_Renew);
                //Non devo reagire alla cancellazione del file perchè in caso di 
                //cancellazione del file lo stato deve rimanere quello originale.
                //StationsWatcher.Deleted += new FileSystemEventHandler(StationsWatcher_Renew);
                //Se invece il file viene rinominato devo fare una distinzione: 
                //Se viene rinominato ed il nuovo nome è diverso da "Stations.csv" non devo fare niente perchè equivale ad una rimozione
                //Se viene rinominato ed il nuovo nome è proprio "Stations.csv allore devo agire perchè equivale alla aggiunta del file
                StationsWatcher.Renamed += new RenamedEventHandler(StationsWatcherRename_Renew);

                StationsWatcher.EnableRaisingEvents = true;

                */

                #endregion

                #region PDRStore

                pdrStoreWatcher = new FileSystemWatcher() // attivato dalla sottoscrizione agli eventi
                {
                    Filter = FileOperations.FILE_MAIN,
                    Path = Path.Combine(pdrStorePath, FileOperations.SUBFOLDER_MAIN),
                };
                pdrStoreWatcher.Created += new FileSystemEventHandler(pdrStoreWatcher_Renew);
                pdrStoreWatcher.Changed += new FileSystemEventHandler(pdrStoreWatcher_Renew);

                pdrStoreWatcher.EnableRaisingEvents = true;

                #endregion

                #region XML

                pdrWatcher = new FileSystemWatcher() // attivato dalla sottoscrizione agli eventi
                {
                    Filter = "*.xml",
                    Path = Path.Combine(pdrStorePath, FileOperations.SUBFOLDER_INBOX),
                };
                pdrWatcher.Created += new FileSystemEventHandler(pdrWatcher_Created);

                pdrWatcher.EnableRaisingEvents = true;

                #endregion

                #region TraceMeasuresRange.xml

                traceMeasuresWatcher = new FileSystemWatcher()
                {
                    Filter = FileOperations.FILE_TRACE_MEASURES_RANGES,
                    Path = Path.Combine(pdrStorePath, FileOperations.SUBFOLDER_MAIN),
                };
                traceMeasuresWatcher.Created += new FileSystemEventHandler(traceMeasureWatcher_Renew);
                traceMeasuresWatcher.Changed += new FileSystemEventHandler(traceMeasureWatcher_Renew);

                traceMeasuresWatcher.EnableRaisingEvents = true;

                #endregion

            }

            #endregion

            #region Results ---------------------------------------------------------------------------------

            //TMBL [SHARING Configuration]
            string resultsPath = SacApplication.Current.FileStorageOptions.ResultsPath;

            if (!string.IsNullOrEmpty(resultsPath))
            {
                resultsWatcher = new FileSystemWatcher() // attivato dalla sottoscrizione agli eventi
                {
                    Filter = "*.xml",
                    Path = Path.Combine(resultsPath, FileOperations.SUBFOLDER_INBOX),
                };
                resultsWatcher.Created += new FileSystemEventHandler(resultsWatcher_Created);
                //?!? Handler per segnalare il superamento del buffer di memorizzazione e conseguente perdita di informazioni
                resultsWatcher.Error += new ErrorEventHandler(resultsWatcher_Error);

                resultsWatcher.EnableRaisingEvents = true;
            }

            #endregion

            #region Communications --------------------------------------------------------------------------
            //TMBL [SHARING Configuration]
            string communicationPath = SacApplication.Current.FileStorageOptions.CommunicationsPath;

            if (!string.IsNullOrEmpty(communicationPath))
            {
                communicationWatcher = new FileSystemWatcher()
                {
                    Path = Path.Combine(communicationPath, FileOperations.SUBFOLDER_INBOX),
                };
                communicationWatcher.Created += new FileSystemEventHandler(communicationWatcher_Created);

                communicationWatcher.EnableRaisingEvents = true;
            }

            #endregion

            #region Directives ------------------------------------------------------------------------------
            //TMBL [SHARING Configuration]
            string directivesPath = SacApplication.Current.FileStorageOptions.DirectivesPath;

            if (!string.IsNullOrEmpty(directivesPath))
            {
                directiveWatcher = new FileSystemWatcher()
                {
                    Filter = "*.xml",
                    Path = Path.Combine(directivesPath, FileOperations.SUBFOLDER_INBOX),
                };
                directiveWatcher.Created += new FileSystemEventHandler(directiveWatcher_Created);
            }

            #endregion
        }

        #region public

        #region Per il Driver GRDF

        public bool StationsMonitoring
        {
            get
            {
                if (StationsWatcher != null)
                {
                    return StationsWatcher.EnableRaisingEvents;
                }
                else
                {
                    return false;
                }
            }

            set
            {
                if (StationsWatcher != null)
                {
                    StationsWatcher.EnableRaisingEvents = value;
                }
            }
        }

        public bool StationsEventHasListeners()
        {
            return OnStationsRenewed != null;
        }

        #endregion

        public bool PDRStoreMonitoring
        {
            get
            {
                if (pdrStoreWatcher != null)
                {
                    return pdrStoreWatcher.EnableRaisingEvents;
                }
                else
                {
                    return false;
                }
            }

            set
            {
                if (pdrStoreWatcher != null)
                {
                    pdrStoreWatcher.EnableRaisingEvents = value;
                }
            }
        }

        public bool PDRStoreEventHasListeners()
        {
            return OnPDRStoreRenewed != null;
        }



        public bool PDRMonitoring
        {
            get
            {
                if (pdrWatcher != null)
                {
                    return pdrWatcher.EnableRaisingEvents;
                }
                else
                {
                    return false;
                }
            }

            set
            {
                if (pdrWatcher != null)
                {
                    pdrWatcher.EnableRaisingEvents = value;

                    if (value)
                    {
                        DirectoryInfo di = new DirectoryInfo(resultsWatcher.Path);
                        FileInfo[] rgFiles = di.GetFiles("*.xml");
                        foreach (FileInfo fi in rgFiles)
                        {
                            NotifyNewPdr(fi.FullName);
                        }
                    }
                }
            }
        }

        public bool PDREventHasListeners()
        {
            return OnPDRAdded != null;
        }



        public bool ResultMonitoring
        {
            get
            {
                if (resultsWatcher != null)
                {
                    return resultsWatcher.EnableRaisingEvents;
                }
                else
                {
                    return false;
                }
            }

            set
            {
                if (resultsWatcher != null)
                {
                    resultsWatcher.EnableRaisingEvents = value;

                    if (value)
                    {
                        DirectoryInfo di = new DirectoryInfo(resultsWatcher.Path);
                        FileInfo[] rgFiles = di.GetFiles("*.xml");
                        foreach (FileInfo fi in rgFiles)
                        {
                            NotifyNewResult(fi.FullName);
                        }
                    }
                }
            }
        }

        public bool ResultEventHasListeners()
        {
            return OnResultAdded != null;
        }



        public bool CommunicationMonitoring
        {
            get
            {
                if (communicationWatcher != null)
                {
                    return communicationWatcher.EnableRaisingEvents;
                }
                else
                {
                    return false;
                }
            }

            set
            {
                if (communicationWatcher != null)
                {
                    communicationWatcher.EnableRaisingEvents = value;

                    if (value)
                    {
                        //Eventi eseguiti al momento di avvio del wathcher
                        DirectoryInfo di = new DirectoryInfo(communicationWatcher.Path);
                        FileInfo[] rgFiles = di.GetFiles();
                        foreach (FileInfo fi in rgFiles)
                        {
                            if (Path.GetExtension(fi.FullName).ToLower() == ".xml")
                                NotifyNewSms(fi.FullName);
                            if (Path.GetExtension(fi.FullName).ToLower() == ".log")
                                NotifyNewPacket(fi.FullName);
                            else
                                NotifyNewCommunication(fi.FullName);
                        }
                    }
                }
            }
        }

        public bool CommunicationEventHasListeners()
        {
            return OnCommunicationAdded != null;
        }


        //Direttive
        public bool DirectiveAddHandler(DirectiveAddedEventHandler handler)
        {
            if (directiveWatcher is null)
                return false;
            if (handler is null)
            {
                directiveWatcher.EnableRaisingEvents = false;
                OnDirectiveAdded = null;
            }
            else if (OnDirectiveAdded is not null)
                return false;                           //Non voglio rimuovere chi è già registrato
            else
            {
                OnDirectiveAdded = handler;
                directiveWatcher.EnableRaisingEvents = true;
                //Gestione file pre-esistenti
                Task.Run(() =>
                {
                    DirectoryInfo di = new DirectoryInfo(directiveWatcher.Path);
                    FileInfo[] rgFiles = di.GetFiles("*.xml");
                    foreach (FileInfo fi in rgFiles)
                    {
                        NotifyNewDirective(fi.FullName);
                    }
                });
            }
            return true;
        }

        public bool TraceMeasuresMonitoring
        {
            get
            {
                if (traceMeasuresWatcher != null)
                {
                    return traceMeasuresWatcher.EnableRaisingEvents;
                }
                else
                {
                    return false;
                }
            }

            set
            {
                if (traceMeasuresWatcher != null)
                {
                    traceMeasuresWatcher.EnableRaisingEvents = value;
                    if (value && OnTraceMeasuresRenew != null)
                        OnTraceMeasuresRenew();
                }
            }
        }

        public bool TraceMeasuresEventHasListeners()
        {
            return OnTraceMeasuresRenew != null;
        }

        #endregion

        #region private

        //?!? Gestore della segnalazione del superamento del buffer per ora scrive solo nella finestra di debug: nessun avviso sul log
        void resultsWatcher_Error(object sender, ErrorEventArgs e)
        {
            //System.Diagnostics.Debug.Print("-------------> Errore del watcher: buffer degli eventi pieno, alcuni eventi non possono essere segnalati <-------------");
            LoggerManager.Warn("Errore del watcher: buffer degli eventi pieno, alcuni eventi non possono essere segnalati");
        }

        void resultsWatcher_Created(object sender, FileSystemEventArgs e)
        {
            NotifyNewResult(e.FullPath);
        }

        void NotifyNewResult(string path)
        {
            /* L'operazione di deserializzazione è troppo lunga: la capienza del buffer delle comuicazioni dal FileSystem è limitato e se non
             * viene svuotato in fretta si rischia di esaurirlo perdendo comunicazioni. L'operazione di deserializzazione è stata spostate 
             * tra le attività dei singoli thread di analisi.
             */
            if (OnResultAdded != null)
                OnResultAdded(path);
            /*
                //Il FSWatcher è troppo veloce, quindi mi va a deserializzare un file ancora non completamente scritto
                //Mettendo un ritardo miglioro un po'
                //System.Threading.Thread.Sleep(100);

                //Deserializzo
                StrategyResult sr = XMLSerialization.DeserializeObject<StrategyResult>(path);

                // lancio l'evento
                bool delete = false;
                OnResultAdded(sr, ref delete);

                if (delete)
                {
                    DeleteXML(path);
                }
            */
        }

        void pdrWatcher_Created(object sender, FileSystemEventArgs e)
        {
            //Recupero i dati dal file
            NotifyNewPdr(e.FullPath);

        }

        void NotifyNewPdr(string path)
        {
            //Deserializzo
            FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML());
            fss.DeserializeObject(path, out StrategyRegistry sr);

            bool delete = false;
            OnPDRAdded(sr, ref delete);
            if (delete)
            {
                FileOperations.DeleteResultFile(path);
            }
        }

        //PER GRDF: non uso il nome GRDF nella region altrimenti non compila!! Stranissimo.
        #region Per Gas de France 

        void StationsWatcherCreated_Renew(object sender, FileSystemEventArgs e)
        {
            //LoggerManager.Debug("evento e.ChangeType {0}, e.FullPath {1}, e.GetHashCode() {2}, e.GetType() {3},  e.Name {4}", e.ChangeType, e.FullPath, e.GetHashCode(), e.GetType(),  e.Name);
            OnStationsRenewed();
        }

        void StationsWatcherChanged_Renew(object sender, FileSystemEventArgs e)
        {
            //LoggerManager.Debug("evento e.ChangeType {0}, e.FullPath {1}, e.GetHashCode() {2}, e.GetType() {3},  e.Name {4}", e.ChangeType, e.FullPath, e.GetHashCode(), e.GetType(), e.Name);
            OnStationsRenewed();
        }

        void StationsWatcherRename_Renew(object sender, RenamedEventArgs e)
        {
            //Qui vengono gestiti solo i cambiamenti di nome del file "Stations.csv" perchè c'è un filtro nello StationsWatcher
            //Se il nuovo nome non è "Stations.csv" allora non lancio l'evento perchè equivale ad una rimozione del file.
            //Se il nuovo nome è "Stations.csv" allora lancio l'evento perchè equivale ad una aggiunta del file.
            //LoggerManager.Debug("evento e.ChangeType {0}, e.FullPath {1}, e.GetHashCode() {2}, e.GetType() {3},  e.Name {4}", e.ChangeType, e.FullPath, e.GetHashCode(), e.GetType(),  e.Name);
            if (e.Name == FileOperations.FILE_CSV)
                OnStationsRenewed();
        }

        #endregion

        void pdrStoreWatcher_Renew(object sender, FileSystemEventArgs e)
        {
            // lancio solo l'evento sarà il client a decidere se caricare tutto il file anagrafica
            OnPDRStoreRenewed();
        }

        void communicationWatcher_Created(object sender, FileSystemEventArgs e)
        {
            if (Path.GetExtension(e.FullPath).ToLower() == ".xml")
                NotifyNewSms(e.FullPath);
            if (Path.GetExtension(e.FullPath).ToLower() == ".log")
                NotifyNewPacket(e.FullPath);
            else
                NotifyNewCommunication(e.FullPath);
        }

        void NotifyNewSms(string pathFileName)
        {
            FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML());
            fss.DeserializeObject(pathFileName, out SMSCommunication sc);
            OnCommunicationAdded(sc, pathFileName);
        }
        void NotifyNewPacket(string pathFileName)
        {
            //TODO deserializzare per riprocessare le push
            OnCommunicationAdded(new StrategyCommunication(), pathFileName);
        }

        void NotifyNewCommunication(string pathFileName)
        {
            //TODO deserializzare per riprocessare le push
            OnCommunicationAdded(null, pathFileName);
        }

        void directiveWatcher_Created(object sender, FileSystemEventArgs e)
        {
            NotifyNewDirective(e.FullPath);
        }

        void NotifyNewDirective(string path)
        {
            FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML());
            if (fss.DeserializeObject(path, out List<StrategyCommand> sc))
                OnDirectiveAdded(sc, path);
            else
                FileOperations.RejectResultFile(path);
        }

        void traceMeasureWatcher_Renew(object sender, FileSystemEventArgs e)
        {
            if (OnTraceMeasuresRenew != null)
                OnTraceMeasuresRenew();
        }

        #endregion
    }
}
