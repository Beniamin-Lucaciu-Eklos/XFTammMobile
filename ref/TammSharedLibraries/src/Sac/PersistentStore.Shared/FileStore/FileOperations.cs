using FastIO;
//using ICSharpCode.SharpZipLib.Zip;
using SACObjects.Abstractions;
using SACObjects.Abstractions.IO;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace PersistentStore.FileStore
{
    public static class FileOperations
    {
        #region Constants

        private const char SEPARATORE_TIMESTAMP = '@';
        private const char ZonePDRSeparator = '-';

        public const string SUBFOLDER_INBOX = "InBox";
        public const string SUBFOLDER_RECEIVED = "Received";
        public const string SUBFOLDER_REJECTED = "Rejected";
        public const string SUBFOLDER_MAIN = "Main";
        public const string SUBFOLDER_FIRMWARE = "Firmware";
        public const string SUBFOLDER_RUNNING = "Running";

        public const string FILE_MAIN = "PDRStore";
        public const string FILE_CSV = "Stations.csv";
        public const string FILE_DTM = "DTMStore";
        public const string FILE_TRACE_MEASURES_RANGES = "TraceMeasuresRange.xml";
        public const string FILE_TRACE_MEASURES_LASTTIME = "TraceMeasuresLastTime.xml";

        public const int MAX_BIN_FILENAME_LENGTH = 40;
        public const string INVALID_FILENAME_SUFFIX = "InvalidFileName";


        #endregion

        private static object resultsLocker = new object();

        #region PdrCsv

        /// <summary>
        /// Ritorna l'intero store delle anagrafiche basandosi sul file CSV
        /// Nuovo formato si stations.csv:   Zona;PDR
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, DeviceRegistry> GetPDRCsv()
        {
            Dictionary<string, DeviceRegistry> diz = new Dictionary<string, DeviceRegistry>();
            string filePath = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_MAIN, FILE_CSV);
            LoggerManager.Info("Updating PDR store from file {0}", filePath);
            if (File.Exists(filePath))
            {
                int errorCounter = 0;
                bool processed = false;
                while ((errorCounter < 5) && (!processed))
                {
                    processed = processCsvFile(filePath, diz);
                    if (!processed)
                    {
                        errorCounter++;
                        System.Threading.Thread.Sleep(1000);
                    }
                }
                if (!processed)
                {
                    LoggerManager.Warn("Can not read file Stations.csv");
                }
            }
            else
            {
                LoggerManager.Warn("Missing file Stations.csv");
            }
            return diz;
        }

        private static bool processCsvLine(Dictionary<string, DeviceRegistry> diz, string line)
        {
            try
            {
                //Potrei usare la seguente regular expression che è molto stringente: 
                //reTextBox.Text = "\\bD[0-9]{5}\\-PDR[0-9]{5}\\b", ma preferisco usarne una più permissiva
                //per evitare che qualche piccola modifica al formato del PDR ne impedisca l'inserimento nella lista 
                //La regular expression è abbastanza permissiva:
                //Inizia con una lettera, seguono 5 cifre, un trattino ed 8 valori alfanumerici
                string patternString = "\\b[a-zA-Z]{1}[0-9]{5}\\-[a-zA-Z0-9]{8}\\b";
                Regex r = new Regex(patternString);

                string[] lineValues = line.Split(';');
                foreach (string pdr in lineValues)
                {
                    string tpdr = pdr.Trim();
                    Match m = r.Match(tpdr);
                    if (!string.IsNullOrEmpty(tpdr) && m.Success)
                    {
                        DeviceRegistry anagrafica = new DeviceRegistry
                        {
                            KPDR = tpdr,
                            IDTLT = tpdr,
                            COST = Costruttore.FIORENTINI_SMARTLOGDL,
                            TMZ = 6,
                            Profile = new ProfileEntry()
                        };
                        if (!diz.ContainsKey(anagrafica.IDTLT))
                        {
                            diz.Add(anagrafica.IDTLT, anagrafica);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Error while reading stations.csv file lines: {e.Message}");
                return false;
            }
            return true;
        }

        private static bool processCsvFile(string filePath, Dictionary<string, DeviceRegistry> diz)
        {
            try
            {
                string line;
                using (StreamReader sr = new StreamReader(filePath))
                {
                    try
                    {
                        bool processed = true;
                        while ((!string.IsNullOrEmpty(line = sr.ReadLine())) && processed)
                        {
                            processed = processCsvLine(diz, line);
                        }
                        if (diz.Count == 0)
                        {
                            LoggerManager.Warn($"File {filePath} has no useful lines");
                        }
                    }
                    finally
                    {
                        sr.Close();
                    }
                }
            }
            catch (IOException ex)
            {
                LoggerManager.Warn($"IO Error trying to open file {filePath}: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"Exception trying to open file {filePath}: {ex.Message}");
            }
            return true;
        }

        #endregion

        #region Pdr e Dtm Store

        // PDR -----------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Riscrive interamente lo store
        /// </summary>
        /// <param name="sd">Anagrafiche PDR da salvare</param>
        /// <returns>true se andato a buon fine</returns>
        public static bool RenewPDRStore(Dictionary<string, DeviceRegistry> sd)
        {
            return RenewStore<DeviceRegistry>(sd, FILE_MAIN);
        }

        public static bool RenewPDRStoreXml(Dictionary<string, DeviceRegistry> sd, string NameFile)
        {
            return RenewStoreXml<DeviceRegistry>(sd, NameFile);
        }

        public static Dictionary<string, DeviceRegistry> GetPDRStore()
        {
            return GetStore<DeviceRegistry>(FILE_MAIN);
        }

        // DTM -----------------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Riscrive interamente il DTM
        /// </summary>
        /// <param name="sd">Anagrafiche PDR da salvare</param>
        /// <returns>true se andato a buon fine</returns>
        public static bool RenewDTMStore(Dictionary<string, Parameters> sd)
        {
            return RenewStore<Parameters>(sd, FILE_DTM);
        }

        public static bool RenewDTMStoreXml(Dictionary<string, Parameters> sd, string NameFile)
        {
            return RenewStoreXml<Parameters>(sd, NameFile);
        }

        /// <summary>
        /// Ritorna l'intero store delle anagrafiche
        /// </summary>
        /// <returns></returns>        
        public static Dictionary<string, Parameters> GetDTMStore()
        {
            return GetStore<Parameters>(FILE_DTM);
        }

        // Metodi privati-------------------------------------------------------------------------------------------------------------------

        private static Dictionary<string, T> LoadDiz<T>(string name)
        {
            Dictionary<string, T> result = new Dictionary<string, T>();
            for (int i = 0; i < 99; i++)
            {
                string filename = (i == 0) ? $"{name}.bin" : $"{name}{i:X2}.bin";
                if (!File.Exists(BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_MAIN, filename)))
                    break;
                foreach (var item in Gotcha<Dictionary<string, T>>(filename, false))
                    result.Add(item.Key, item.Value);
            }
            return result;
        }

        private static FileInfo[] Backup(DirectoryInfo d, string name, string extension)
        {
            //Elimino i vecchi backup
            foreach (FileInfo file in d.GetFiles($"{name}*.bk"))
                File.Delete(file.FullName);

            //Rinomino i file in .bk così in caso di fallimento li posso ripristinare
            FileInfo[] OriginalFiles = d.GetFiles($"{name}*.{extension}");
            foreach (FileInfo file in OriginalFiles)
                File.Move(file.FullName, file.FullName + ".bk");
            return OriginalFiles;
        }

        private static void Restore(DirectoryInfo d, string name, FileInfo[] originals, string extension)
        {
            if (originals != null)
            {
                //situazione rischiosa perchè se siamo arrivati qui per la GetFiles rilanciamo l'eccezione ma è giusto così
                FileInfo[] FilesToDelete = d.GetFiles($"{name}*.{extension}"); //Cerco i file parziali creati e li cancello
                foreach (FileInfo file in FilesToDelete)
                    File.Delete(file.FullName);

                //Ripristino i backup
                foreach (FileInfo file in originals)
                    File.Move(file.FullName + ".bk", file.FullName);
                LoggerManager.Info($"Recovered {originals.Length} previous files [.{extension}]");
            }
        }

        private static void SerializeDiz<T>(Dictionary<string, T> sd, int MaxSize, string name)
        {
            var pdrStorePath = SacApplication.Current.FileStorageOptions.PdrStorePath;

            //Serializzazione binaria di Dictionary ------------------------------------------------------------------------------------------
            int counter = 0;
            foreach (var result in sd.GroupBy(x => counter++ / MaxSize))
            {
                string filePath = (result.Key == 0) ?
                    BuildFullPathFileName(pdrStorePath, SUBFOLDER_MAIN, $"{name}.bin") :
                    BuildFullPathFileName(pdrStorePath, SUBFOLDER_MAIN, $"{name}{result.Key:X2}.bin");
                //Anzichè serializzare un Dizionario si potrebbe pensare di serializzare un'array di tuple, si ovvierebbe alla necessità del Serializable Dictionary
                Dictionary<string, T> toFile = result.ToDictionary(h => h.Key, h => h.Value);
                LoggerManager.Info($"Saving {toFile.Count} parameters in {filePath}");
                FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationProtoBuffer());
                if (!fss.SerializeObject(toFile, filePath, true))
                {
                    throw new IOException($"Error creating file '{filePath}', operation cancelled");
                }
            }
        }

        private static void SerializeDizXml<T>(Dictionary<string, T> sd, int MaxSize, string name)
        {
            var pdrStorePath = SacApplication.Current.FileStorageOptions.PdrStorePath;

            //Serializzazione binaria di Dictionary ------------------------------------------------------------------------------------------
            int counter = 0;
            foreach (var result in sd.GroupBy(x => counter++ / MaxSize))
            {
                string filePath = (result.Key == 0) ?
                    BuildFullPathFileName(pdrStorePath, SUBFOLDER_MAIN, $"{name}.xml") :
                    BuildFullPathFileName(pdrStorePath, SUBFOLDER_MAIN, $"{name}{result.Key:X2}.xml");
                //Anzichè serializzare un Dizionario si potrebbe pensare di serializzare un'array di tuple, si ovvierebbe alla necessità del Serializable Dictionary
                Dictionary<string, T> toFile = result.ToDictionary(h => h.Key, h => h.Value);
                LoggerManager.Info($"Saving {toFile.Count} parameters in {filePath}");
                FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML());
                if (!fss.SerializeObject(toFile, filePath, true))
                {
                    throw new IOException($"Error creating file '{filePath}', operation cancelled");
                }
            }
        }

        private static bool RenewStore<T>(Dictionary<string, T> sd, string name)
        {
            //Backup in caso fallimento
            DirectoryInfo d = new DirectoryInfo(BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_MAIN, ""));

            FileInfo[] OriginalFiles = null;

            try
            {
                OriginalFiles = Backup(d, name, "bin");

                //TMBL [SHARING Configuration MaxSerializableItems]
                int? maxItemsPerFile = SacApplication.Current.Options.MaxSerializableItems;
                if (maxItemsPerFile is null)
                    maxItemsPerFile = 1000000;

                SerializeDiz<T>(sd, maxItemsPerFile.Value, name);

                //I nuovi file sono stati creati con successo, cancello i backup                
                foreach (FileInfo file in OriginalFiles)
                    File.Delete(file.FullName + ".bk");
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception: " + ex.Message);
                Restore(d, name, OriginalFiles, "bin");
                return false;
            }
        }


        private static bool RenewStoreXml<T>(Dictionary<string, T> sd, string name)
        {
            //Backup in caso fallimento
            DirectoryInfo d = new DirectoryInfo(BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_MAIN, ""));
            FileInfo[] OriginalFiles = null;

            try
            {
                OriginalFiles = Backup(d, name, "xml");

                //TMBL [SHARING Configuration MaxSerializableItems]
                int? maxItemsPerFile = SacApplication.Current.Options.MaxSerializableItems;
                if (maxItemsPerFile is null)
                    maxItemsPerFile = 1000000;

                SerializeDizXml<T>(sd, maxItemsPerFile.Value, name);

                //I nuovi file sono stati creati con successo, cancello i backup                
                foreach (FileInfo file in OriginalFiles)
                    File.Delete(file.FullName + ".bk");
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception: " + ex.Message);
                Restore(d, name, OriginalFiles, "xml");
                return false;
            }
        }

        private static Dictionary<string, T> GetStore<T>(string name)
        {
            Dictionary<string, T> result = LoadDiz<T>(name);
            if (result.Count > 0)
                return result;
            return Gotcha<Dictionary<string, T>>(name + ".xml");    //Questa chiamata fa fare un tentativo di lettura del file XML
        }

        #endregion

        #region Command            

        private static bool SerializeCommand(string pdr, StrategyCommand[] scArray, string folder, string subFolder)
        {
            if (scArray == null)
                return false;
            if (!scArray.Any())
                return true;
            try
            {
                string filePath = BuildFullPathFileName(folder, subFolder, pdr + ".xml");
                using (FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML()))
                    return fss.SerializeObject(scArray, filePath);
            }
            catch (Exception ex)
            {
                // log error
                LoggerManager.Error("Exception: {0}", ex, ex.Message);
                return false;
            }
        }

        #endregion

        #region Directive

        /// <summary>
        /// Mi dice se esistono direttive pendenti per un certo pdr
        /// </summary>
        /// <param name="pdr">PDR da controllare</param>
        /// <returns>Vero se esiste un file col nome del PDR nella cartella delle direttive</returns>
        public static bool CheckDirectiveExistance(string pdr)
        {
            string filePath = GetDirectiveCompletePath(pdr);
            return File.Exists(filePath);
        }

        public static string GetDirectiveCompletePath(string pdr)
        {
            return BuildFullPathFileName(SacApplication.Current.FileStorageOptions.DirectivesPath, SUBFOLDER_INBOX, pdr + ".xml");
        }

        public static bool SaveDirective(string idtlt, StrategyCommand sc)
        {
            return SerializeCommand(idtlt, new StrategyCommand[] { sc },
                                    SacApplication.Current.FileStorageOptions.DirectivesPath, SUBFOLDER_INBOX);
        }

        #endregion

        #region Binary Network Result -----------------------------------------------------------------------------------------

        public static bool DeleteBinaryResult(NetworkCommunicationsReport result)
        {
            var afterNotifyAction = SacApplication.Current.FileStorageOptions.AfterNotifyAction;
            //TMBL [SHARING Configuration AfterNotifyAction]
            switch (afterNotifyAction)
            {
                case SacFileStorageOptions.VALUE_MOVE_AFTERNOTIFYACTION:
                    {
                        return !string.IsNullOrEmpty(SaveBinaryResult(result, SacApplication.Current.FileStorageOptions.NetworkPath, SUBFOLDER_RECEIVED));
                    }
                case SacFileStorageOptions.VALUE_DELETE_AFTERNOTIFYACTION:
                    {
                        return true;
                    }
                default:
                    {
                        throw new NotSupportedException($"{nameof(SacApplication.Current.FileStorageOptions.AfterNotifyAction)} ({SacApplication.Current.FileStorageOptions.AfterNotifyAction}) può essere solo {SacFileStorageOptions.VALUE_MOVE_AFTERNOTIFYACTION} o {SacFileStorageOptions.VALUE_DELETE_AFTERNOTIFYACTION}");
                    }
            }
        }

        /// <summary>
        /// Adds/Updates a result to the store in binary format
        /// </summary>
        /// <param name="result">Struttura da serializzare</param>
        /// <returns>true if saved correctly</returns>
        public static string AddBinaryResult(NetworkCommunicationsReport result)
        {
            string res = SaveBinaryResult(result, SacApplication.Current.FileStorageOptions.NetworkPath, SUBFOLDER_INBOX);
            if (string.IsNullOrEmpty(res))
            {
                return RejectBinaryResult(result); //Simone//Perché dovrebbe passare di qui?
            }
            return res;
        }
        public static string AddBinaryResult(NetworkCommunicationsReport result, string extension)
        {
            string res = SaveBinaryResult(result, SacApplication.Current.FileStorageOptions.NetworkPath, SUBFOLDER_INBOX, extension);
            if (string.IsNullOrEmpty(res))
            {
                return RejectBinaryResult(result, extension); //Simone//Perché dovrebbe passare di qui?
            }
            return res;
        }

        /// <summary>
        /// Adds/Updates a result to the store in binary format
        /// </summary>
        /// <param name="result">Struttura da serializzare</param>
        /// <param name="fast">Flag per richiedere la serializzazione su cartella FAST</param>
        /// <returns>true if saved correctly</returns>
        public static string RejectBinaryResult(NetworkCommunicationsReport result)
        {
            return SaveBinaryResult(result, SacApplication.Current.FileStorageOptions.NetworkPath, SUBFOLDER_REJECTED);
        }

        public static string RejectBinaryResult(NetworkCommunicationsReport result, string ext)
        {
            return SaveBinaryResult(result, SacApplication.Current.FileStorageOptions.NetworkPath, SUBFOLDER_REJECTED, ext);
        }
        /// <summary>
        /// Serializza il risultato su file
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <param name="enr">Result</param>
        /// <returns>true if saved correctly</returns>
        private static string SaveBinaryResult(NetworkCommunicationsReport enr, string Folder, string subFolder)
        {
            return SaveBinaryResult(enr, Folder, subFolder, "bin");
        }
        private static string SaveBinaryResult(NetworkCommunicationsReport enr, string Folder, string subFolder, string extension)
        {
            //string filename = enr.DiscoService + "." + extension;
            string filename = enr.Id;
            if (filename == "MIXED")
                filename = enr.Sender;
            filename += "." + extension;
            string FileSystemCompletePath = BuildFullPathFileName(Folder, subFolder, filename);
            FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationProtoBuffer());
            fss.SerializeObject(enr, FileSystemCompletePath);
            return fss.Name;
        }

        public static List<FileData> GetBinaryResultsFilesInfo(string ext)
        {
            //TMBL [SHARING Configuration NetworkPath]
            string dirPath = Path.Combine(SacApplication.Current.FileStorageOptions.NetworkPath, SUBFOLDER_INBOX);
            lock (resultsLocker)
            {
                return FastDirectoryEnumerator.EnumerateFiles(dirPath, "*." + ext).ToList();
            }
        }

        public static NetworkCommunicationsReport[] ReloadBinaryResults(string ext, bool delete)
        {
            List<FileData> fileData = GetBinaryResultsFilesInfo(ext);
            if (fileData.Count == 0)
                return new NetworkCommunicationsReport[0];

            //Dal nome dei file viene estratto il disco e per ogni disco il relativo IPEndPoint
            DateTime adesso = DateTime.Now;
            List<NetworkCommunicationsReport> result = new List<NetworkCommunicationsReport>(fileData.Count);

            foreach (FileData singlefile in fileData.OrderBy(t => t.CreationTimeUtc))
            {
                //Fresh limitation
                if (adesso - singlefile.CreationTime < TimeSpan.FromSeconds(10)) //Non processo i file troppo nuovi: inutile perdere tempo e risolvo il problema della corsa alla trasmissione dello stesso file
                {
                    LoggerManager.Debug("Too fresh file skipped: {0}", singlefile.Name);
                    continue;
                }
                LoggerManager.Debug($"[{ext} retry] - Loading data from file {singlefile.Path}");
                FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationProtoBuffer());
                if (!fss.DeserializeObject(singlefile.Path, out NetworkCommunicationsReport ncr))
                {
                    RejectResultFile(singlefile.Path);                     //Causa rifiuto: malformato
                    LoggerManager.Warn($"[{ext} retry] - Rejected file {singlefile.Path}");
                    continue;
                }
                if (ncr == null)
                {
                    RejectResultFile(singlefile.Path);                     //Causa rifiuto: file vuoto
                    LoggerManager.Warn($"[{ext} retry] - Rejected empty file {singlefile.Path}");
                    continue;
                }
                result.Add(ncr);
                if (delete)
                    File.Delete(singlefile.Path);
            }
            return result.ToArray();
        }

        #endregion

        #region Packet data

        public static void PacketReject(string filename, string packet)
        {
            try
            {
                string completefilename = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.CommunicationsPath, SUBFOLDER_REJECTED, filename);
                File.AppendAllText(completefilename, packet);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exeption rejecting packet: " + ex.Message, ex);
            }
        }

        #endregion

        #region Strategy Result
        public static string SaveResult<T>(T result, string filePath)
        {
            using (FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML()))
                return fss.SerializeObject(result, filePath) ? fss.Name : null;
        }

        #endregion

        #region Binary Strategy Result ----------------------------------------------------------------------------------------
        public static int RestoreAllBinaryResults(string extension = "bin")
        {
            return RestoreAll(SacApplication.Current.FileStorageOptions.PushPath, extension);
        }

        public static string GetOldestBackupPush(string extrafolder)
        {
            string template = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_RUNNING, string.Empty, extrafolder);
            return GetOldestFile(template);
        }
        public static string GetOldestPush(string extrafolder)
        {
            string template = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, string.Empty, extrafolder);
            return GetOldestFile(template);
        }

        /// <summary>
        /// Creates and maintains a buffered, ordered list of file paths for a specific folder.
        /// This method is used to optimize file processing by preloading and sorting file paths
        /// based on their last write time, ensuring efficient access to the oldest files.
        /// </summary>
        /// <param name="extrafolder">
        /// The name of the additional folder to be appended to the base directory path.
        /// This allows targeting a specific subfolder within the main push path.
        /// </param>
        /// <remarks>
        /// - The method clears any existing buffered lists to avoid stale data.
        /// - It uses the `FastDirectoryEnumerator` to enumerate all files in the target directory.
        /// - Files are sorted by their last write time in ascending order.
        /// - A queue is created to store the sorted file paths, enabling efficient retrieval.
        /// - The queue is stored in the `BufferedOrderedLists` dictionary, keyed by the directory path.
        /// </remarks>
        public static void CreateBufferedOrderedLists(string extrafolder)
        {
            //string template = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, string.Empty, extrafolder);
            //Queue<string> elenco = new Queue<string>(FastDirectoryEnumerator.EnumerateFiles(template).OrderBy(t => t.LastWriteTime).Select(v => v.Path));
            //BufferedOrderedLists.Clear();
            //BufferedOrderedLists.Add(template, elenco);

            string template = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, string.Empty, extrafolder);
            FileData[] files = FastDirectoryEnumerator.EnumerateFiles(template).ToArray();
            Tuple<string, DateTime>[] tmp = files.Select(t => Tuple.Create(t.Path, t.LastWriteTime)).ToArray();
            Queue<string> elenco = new Queue<string>(tmp.OrderBy(t => t.Item2).Select(v => v.Item1));
            BufferedOrderedLists.Add(template, elenco);              
            
        }

        /// <summary>
        /// Retrieves and removes the oldest file path from the buffered, ordered list of files
        /// for a specific folder. This method ensures efficient access to the oldest file
        /// without repeatedly querying the file system.
        /// </summary>
        /// <param name="extrafolder">
        /// The name of the additional folder to be appended to the base directory path.
        /// This allows targeting a specific subfolder within the main push path.
        /// </param>
        /// <returns>
        /// The full path of the oldest file in the buffered list. If the list is empty or
        /// the folder is not found in the buffer, an empty string is returned.
        /// </returns>
        /// <remarks>
        /// - The method uses the `BufferedOrderedLists` dictionary to retrieve the queue
        ///   of file paths for the specified folder.
        /// - If the queue is empty after retrieving the oldest file, the folder is removed
        ///   from the buffer to free up memory.
        /// - This method is designed to work in conjunction with `CreateBufferedOrderedLists`,
        ///   which initializes and populates the buffered list.
        /// </remarks>
        public static string GetOldestFileFromBufferedOrderedLists(string extrafolder)
        {
            string template = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, string.Empty, extrafolder);
            if (BufferedOrderedLists.TryGetValue(template, out Queue<string> elenco))
            {
                if (elenco.Count == 0)
                    return string.Empty;
                string result = elenco.Dequeue();
                if (elenco.Count == 0)               
                    BufferedOrderedLists.Remove(template);
                return result;
            }
            else
                return string.Empty;
        }

        //Per evitare di cercare sempre i file più vecchio preparo una lista ordinata che rimane valide finché non è esaurita
        static readonly Dictionary<string, Queue<string>> BufferedOrderedLists = new Dictionary<string, Queue<string>>();
        private static string GetOldestFile(string template)
        {
            if (!BufferedOrderedLists.TryGetValue(template, out Queue<string> elenco))
            {
                Tuple<string, DateTime>[] tmp = FastDirectoryEnumerator.EnumerateFiles(template).Select(t => Tuple.Create(t.Path, t.LastWriteTime)).ToArray();
                if (tmp.Length == 0)
                    return string.Empty;
                if (tmp.Length == 1)
                    return Path.Combine(template, tmp[0].Item1);
                else
                {
                    elenco = new Queue<string>(tmp.OrderBy(t => t.Item2).Select(v => v.Item1));
                    BufferedOrderedLists.Add(template, elenco);
                }
            }
            string result = elenco.Dequeue();
            if (elenco.Count == 0)
                BufferedOrderedLists.Remove(template);
            return result;
        }


        public static bool ReInsertFile(string extrafolder, string FileName)
        {
            string template = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_RUNNING, string.Empty, extrafolder);
            return ReInsertOldestFile(template, FileName);
        }

        private static bool ReInsertOldestFile(string template, string FileName)
        {
            try
            {
                if (!BufferedOrderedLists.TryGetValue(template, out Queue<string> elenco))
                {
                    elenco = new Queue<string>(new List<string>() { FileName });
                    BufferedOrderedLists.Add(template, elenco);
                    return true;
                }
                //Inserimento in testa
                List<string> newelenco = elenco.ToList();
                newelenco.Insert(0, FileName);
                BufferedOrderedLists[template] = new Queue<string>(newelenco);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"[ReInsertOldestFile]: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Sposta i file che sono in Inbox (residuo di un crash) nella Running perché siano processati nuovamente
        /// </summary>
        /// <param name="folders"></param>
        public static string[] GetInboxPushFiles(string folder)
        {
            var pushPath = SacApplication.Current.FileStorageOptions.PushPath;

            //Extra work: controlla che le cartelle esistano, altrimenti le crea
            string TargetDirectory = BuildFullPathFileName(pushPath, SUBFOLDER_INBOX, string.Empty, folder);
            if (Directory.Exists(TargetDirectory))
            {
                return Directory.GetFiles(TargetDirectory);
            }
            else
            {
                string tmp = TargetDirectory;
                Directory.CreateDirectory(tmp);
                tmp = BuildFullPathFileName(pushPath, SUBFOLDER_RUNNING, string.Empty, folder);
                Directory.CreateDirectory(tmp);
                tmp = BuildFullPathFileName(pushPath, SUBFOLDER_REJECTED, string.Empty, folder);
                Directory.CreateDirectory(tmp);
                tmp = BuildFullPathFileName(pushPath, SUBFOLDER_RECEIVED, string.Empty, folder);
                Directory.CreateDirectory(tmp);
                return new string[0];
            }
        }

        public static string BackupFile(string Filename)
        {
            return MoveFile(Filename, SUBFOLDER_INBOX, SUBFOLDER_RUNNING);
        }
        public static string RestoreFile(string Filename)
        {
            return MoveFile(Filename, SUBFOLDER_RUNNING, SUBFOLDER_INBOX);
        }

        private static int RestoreAll(string Folder, string extension)
        {
            string[] names = Directory.GetFiles(Path.Combine(Folder, SUBFOLDER_RUNNING), "*." + extension);
            int n = 0;
            foreach (string item in names)
            {
                MoveFile(item, SUBFOLDER_RUNNING, SUBFOLDER_INBOX);
                ++n;
            }
            return n;
        }

        public static T LoadBinaryResult<T>(string filename)
        {
            FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationProtoBuffer());
            fss.DeserializeObject(filename, out T result);
            return result;
        }

        #endregion

        #region File Utilities ------------------------------------------------------------------------------------------------

        public static string GetFileStamp(string filename)
        {
            int p = filename.LastIndexOf(SEPARATORE_TIMESTAMP) + 1;
            return (p > 0) ?
                filename.Substring(p, 8) + filename.Substring(p + 9, 6) :
                string.Empty;
        }

        private static readonly HashSet<char> InvalidChars = new HashSet<char>(Path.GetInvalidFileNameChars());

        /// <summary>
        /// Dati i tre parametri restituisce un path completo
        /// </summary>
        /// <param name="sOperationFolder">Cartella indicante l'operazione (direttiva, comando, etc)</param>
        /// <param name="subFolder">Cartella di esito (inbox, rejected, results, etc)</param>
        /// <param name="sFileName">Nome del file</param>
        /// <returns>Il path completo</returns>
        public static string BuildFullPathFileName(string sOperationFolder, string subFolder, string sFileName, string extraFolder = "")
        {
            string tmp = new String(sFileName.Select(c => InvalidChars.Contains(c) ? '$' : c).ToArray());
            //TMBL [SHARING Configuration BuildFullPathFileName]
            return Path.Combine(sOperationFolder, subFolder, extraFolder, tmp);
        }

        /// <summary>
        /// Dati i tre parametri restituisce un path completo
        /// </summary>
        /// <param name="sOperationFolder">Cartella indicante l'operazione (direttiva, comando, etc)</param>
        /// <param name="subFolder">Cartella di esito (inbox, rejected, results, etc)</param>
        /// <param name="sFileName">Nome del file</param>
        /// <returns>Il path completo</returns>
        public static string BuildFullPathFileName(string sOperationFolder, string subFolder, Type typeFolder, string sFileName)
        {
            string combinedFolder = Path.Combine(subFolder, typeFolder.ToString());
            return BuildFullPathFileName(sOperationFolder, combinedFolder, sFileName);
        }

        /// <summary>
        /// Elimina un file processato cancellandolo o spostandolo nel subfolder predefinito. Funziona con qualunque mainfolder
        /// </summary>
        /// <param name="path">File processato</param>
        public static void DeleteResultFile(string path)
        {
            MoveOrDelete(path, SUBFOLDER_RECEIVED);
        }

        /// <summary>
        /// Elimina un file processato e rifiutato cancellandolo o spostandolo nel folder predefinito. Funziona con qualunque mainfolder
        /// </summary>
        /// <param name="path">File processato</param>
        public static void RejectResultFile(string path)
        {
            MoveOrDelete(path, SUBFOLDER_REJECTED);
        }

        /// <summary>
        /// Elimina un file processato cancellandolo o spostandolo nel folder passato come parametro
        /// </summary>
        /// <param name="path">File processato</param>
        /// <param name="subfolder">Folder di destinazione in caso di Move</param>
        private static void MoveOrDelete(string path, string subfolder)
        {
            if (File.Exists(path))
            {
                //TMBL [SHARING Configuration]
                string afterNotifyAction = SacApplication.Current.FileStorageOptions.AfterNotifyAction;
                //if (afterNotifyAction == VALUE_MOVE_AFTERNOTIFYACTION)
                //{
                //    MoveFile(path, SUBFOLDER_INBOX, subfolder);
                //}
                //else if (afterNotifyAction == VALUE_DELETE_AFTERNOTIFYACTION)
                //{
                //    File.Delete(path);
                //}
                //else
                //{
                //    throw new NotSupportedException("FSSerializables.AfterNotifyAction può essere solo Move o Delete");
                //}
                if (afterNotifyAction == SacFileStorageOptions.VALUE_DELETE_AFTERNOTIFYACTION)
                {
                    File.Delete(path);
                }
                //Considero il VALUE_MOVE_AFTERNOTIFYACTION come valore di default per evitare l'eccezione in caso di assenza del parametro dal config
                else if (path.Contains("\\" + SUBFOLDER_RUNNING + "\\"))
                {
                    MoveFile(path, SUBFOLDER_RUNNING, subfolder);
                }
                else
                {
                    MoveFile(path, SUBFOLDER_INBOX, subfolder);
                }
            }
        }

        //Sposta il file dalla INBOX alla cartella specificata
        public static string MoveFile(string path, string FolderFrom, string FolderTo)
        {
            try
            {
                string newPath = EditNewPath(path, FolderFrom, FolderTo);
                using (UniqueFileName txt = new UniqueFileName(newPath))
                {
                    File.Move(path, txt.FilePath);
                    return txt.FilePath;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception moving file {0}: {1}", ex, path, ex.Message);
                return path;
            }
        }

        private static string EditNewPath(string path, string FolderFrom, string FolderTo)
        {
            string newpath = path.Replace("\\" + FolderFrom + "\\", "\\" + FolderTo + "\\");
            string directory = Path.GetDirectoryName(newpath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);
            return newpath;

            //string Directories = Path.GetDirectoryName(path);
            //if (Directory.Exists(Path.Combine(Directories, "..", FolderFrom)))
            //    return path.Replace("\\" + FolderFrom + "\\", "\\" + FolderTo + "\\");
            //else
            //{
            //    string fileName = Path.GetFileName(path);
            //    string fullpath = Path.Combine(Directories, FolderTo);
            //    if (!Directory.Exists(fullpath))
            //        Directory.CreateDirectory(fullpath);
            //    return Path.Combine(fullpath, fileName);
            //}
        }

        public static string GetIdByFilename(string filename)
        {
            string nome = Path.GetFileNameWithoutExtension(filename);
            int pos = nome.LastIndexOf(SEPARATORE_TIMESTAMP);
            if (pos == -1)
                pos = nome.Length;
            return nome.Substring(0, pos);
        }

        /// <summary>
        /// Check if the file is available to use
        /// </summary>
        /// <param name="filename">The name of file to check.</param>
        /// <returns>
        /// Returns true if the specified file has completed upload and is ready for processing.
        /// </returns>
        public static FileStream ReadFileAvailable(string filename)
        {
            // If the file can be opened for exclusive access it means that the file
            // is no longer locked by another process.
            try
            {
                return File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
            }
            catch (IOException)
            {
                /* Con il codice seguente DOVREBBE essere possibile distinguere l'eccezione di SHARING_VIOLATION
                 * La prima procedura utilizza la chiamata a GetLastWin32Error(), la seconda il valore di HResult dell'Exception
                 * Dovrebbero essee equivalenti na .... NON SONO STATE PROVATE !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                 
                const int ERROR_SHARING_VIOLATION = 32;
                int err = System.Runtime.InteropServices.Marshal.GetLastWin32Error();
                if (err != ERROR_SHARING_VIOLATION)
                    LoggerManager.("FileUploadCompleted -> Error " + ex.Message, ex);
                 
                const int ERROR_SHARING_VIOLATION = (int)0x80070020;
                if (System.Runtime.InteropServices.Marshal.GetHRForException(ex) == ERROR_SHARING_VIOLATION)
                    LoggerManager.("FileUploadCompleted -> Error " + ex.Message, ex);
                 */
                return null;
            }
        }

        private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(100);
        public static bool WaitForFileAvailable(string filename, TimeSpan timeout)
        {
            try
            {
                DateTime fileReceived = DateTime.Now;
                //Se il file non esistesse il metodo FileUploadCompleted mi restituirebbe sempre false, ma 
                //prima di uscire dal metodo si aspetterebbero 10 secondi. Faccio prima il test. Se il file
                //non esiste è inutile tentare di deserializzarlo.
                if (File.Exists(filename))
                {
                    while (true)
                    {
                        //Check if the file has been completed
                        using (FileStream fs = ReadFileAvailable(filename))
                            if (fs != null)
                                return true;
                        if (DateTime.Now - fileReceived > timeout)
                        {
                            LoggerManager.Warn("The file {0} could not be processed", filename);
                            break;
                        }
                        System.Threading.Thread.Sleep(RetryDelay);
                    }
                }
            }
            catch (System.Exception ex)
            {
                LoggerManager.Error(ex);
            }
            return false;
        }


        //Se due richieste di nome unico si susseguono ravvicinate per lo stesso file si potrebbe generare una corsa e i due richiedenti
        //potrebbero ricevere lo stesso nome
        //Infatti se il primo richiedente tarda e non apre il file su FS il secondo richiedente potrebbe ottenere lo stesso nome
        //L'inserimento di un HashSet di prenotazioni risolve il problema a patto di ricordarsi di gestirlo

        //Utilizzare *sempre* la Using per oggetti di questa classe
        public class UniqueFileName : IDisposable
        {
            public string FilePath { get; protected set; }
            public UniqueFileName(string sFileName)
            {
                lock (oUniqueFileNameSync)
                {
                    FilePath = GenerateFrom(sFileName);
                    FilenameReservations.Add(FilePath);
                }
            }
            public void Dispose()
            {
                lock (oUniqueFileNameSync)
                    FilenameReservations.Remove(FilePath);
                FilePath = null;
            }

            private static readonly HashSet<string> FilenameReservations = new HashSet<string>();
            private static readonly object oUniqueFileNameSync = new object();

            public static FileStream GenerateStreamFrom(string sFileName)
            {
                try
                {
                    lock (oUniqueFileNameSync)
                    {
                        string sNewName = GenerateFrom(sFileName);
                        return new FileStream(sNewName, FileMode.Create);
                    }
                }
                catch (DirectoryNotFoundException)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(sFileName));
                    return GenerateStreamFrom(sFileName); //C'è il rischio di Deadlock?
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("Exception: " + ex.Message);
                    throw;          //Questa eccezione nel NMRT si perde nel nulla
                }
            }
            //assicurarsi che sia invocata da una lock che poi riserva il FileName o lo apre subito
            public static string GenerateFrom(string sFileName)
            {
                string sExtension = Path.GetExtension(sFileName);
                string result;
                int SeparatorPosition = sFileName.LastIndexOf('_') - 9;

                if (SeparatorPosition > 0 && sFileName[SeparatorPosition] == SEPARATORE_TIMESTAMP)
                    sFileName = sFileName.Substring(0, SeparatorPosition); // removes @yyyyMMdd_HHmmss.xml
                else
                    sFileName = sFileName.Substring(0, sFileName.Length - sExtension.Length);      // removes .xml
                sFileName += SEPARATORE_TIMESTAMP + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                result = sFileName + sExtension;
                int i = 0;
                while (FilenameReservations.Contains(result) || File.Exists(result))
                {
                    i++;
                    result = sFileName + i.ToString() + sExtension;
                }
                return result;
            }

            public static FileStream GenerateStreamFromName(string sFileName)
            {
                try
                {
                    lock (oUniqueFileNameSync)
                    {
                        return new FileStream(sFileName, FileMode.Create);
                    }
                }
                catch (DirectoryNotFoundException)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(sFileName));
                    return GenerateStreamFromName(sFileName); //C'è il rischio di Deadlock?
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("Exception: " + ex.Message);
                    throw;          //Questa eccezione nel NMRT si perde nel nulla
                }
            }
        }

        #endregion

        #region Push

        //Non più usata ma da tenere per ricordare la procedura di salvataggio su ZIP
        //public static bool AddRejectedPush(StrategyCommunication sc)
        //{
        //    string id = sc.DatiComunicazione.Replace('*', '$');
        //    //id = id.Replace(':', ';');
        //    string zip_entry = id + "@" + sc.DataComunicazione.ToString("yyMMdd_HHmmss_fff") + ".xml";
        //    string zip_name = id + ".zip";
        //    return ZipStore(sc, zip_name, zip_entry, SUBFOLDER_REJECTED, SacApplication.Current.FileStorageOptions.CommunicationsPath);
        //}

        public static string SaveBinaryPush<T>(T data, string id, string extrafolder) where T : class, new()
        {
            id = LimitFileNameLength(id);
            return Setcha(data, id, SUBFOLDER_INBOX, SacApplication.Current.FileStorageOptions.PushPath, false, false, extrafolder); //5/5/23 passato overwrite a false (con il true salva i file senza timestamp e potrebbe causare perdite di files)
        }
        public static string BackupBinaryPush<T>(T data, string id, string extrafolder) where T : class, new()
        {
            id = LimitFileNameLength(id);
            return Setcha(data, id, SUBFOLDER_RUNNING, SacApplication.Current.FileStorageOptions.PushPath, false, false, extrafolder);
        }

        public static T LoadBinaryPush<T>(string id, string extrafolder) where T : class, new()
        {
            return Gotcha<T>(id, SUBFOLDER_INBOX, SacApplication.Current.FileStorageOptions.PushPath, false, extrafolder);
        }
        public static void DeleteBinaryPush(string id, string extrafolder)
        {
            string pathFileName = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, id, extrafolder);
            File.Delete(pathFileName);
        }

        public static Tuple<T, string>[] GetPushes<T>(string extrafolder)
        {
            string filePath = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, extrafolder, string.Empty);
            List<Tuple<T, string>> result = new List<Tuple<T, string>>();
            foreach (string item in Directory.EnumerateFiles(filePath))
            {
                T Result = LoadBinaryResult<T>(item);
                result.Add(Tuple.Create(Result, item));
            }
            return result.ToArray();
        }

        public static void EnsurePushFolderExists(string extrafolder)
        {
            string pathFileName = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, "", extrafolder);
            if (!Directory.Exists(pathFileName))
            {
                Directory.CreateDirectory(pathFileName);
            }
        }

        public static string AddResult<T>(T result, string id)
        {
            string filePath = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PushPath, SUBFOLDER_INBOX, result.GetType(), id + ".xml");
            return SaveResult(result, filePath);
        }

        public static void RemoveResult(string filename, bool ResultSuccess = true)
        {
            //TMBL [SHARING Configuration]
            if (SacApplication.Current.FileStorageOptions.AfterNotifyAction == SacFileStorageOptions.VALUE_MOVE_AFTERNOTIFYACTION)
            {
                string tmp = filename.Replace($"\\{SUBFOLDER_INBOX}\\", $"\\{(ResultSuccess ? SUBFOLDER_RECEIVED : SUBFOLDER_REJECTED)}\\");
                MoveResult(filename, tmp);
            }
            else
                File.Delete(filename);
        }
        private static void MoveResult(string src, string dst)
        {
            try
            {
                File.Move(src, dst);
            }
            catch (IOException ex)
            {
                if (ex.HResult == -2147024713)  //File di destinazione già presente
                {
                    Console.WriteLine($"Exception: {ex.HResult}");
                    //Se il meter esiste già lo scompongo
                    string name;
                    name = GetCounteredName(dst);
                    MoveResult(src, name);
                }
                else if (ex.HResult == -2147024893)  //Cartella di destinazione non trovata
                {
                    string folder = Path.GetDirectoryName(dst);
                    LoggerManager.Error($"Exception: folder not found, try to create a new one [{folder}]");
                    Directory.CreateDirectory(folder);
                    MoveResult(src, dst);
                }
                else
                    LoggerManager.Error($"Exception : {ex.HResult}: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception: {ex.HResult}: {ex.Message}");
            }
        }

        private static string GetCounteredName(string filename)
        {
            uint k = 1;
            string path, name, exte;
            path = Path.GetDirectoryName(filename);
            exte = Path.GetExtension(filename);
            name = Path.GetFileNameWithoutExtension(filename);
            while (File.Exists(Path.Combine(path, $"{name}({k}){exte}")))
                k++;
            return Path.Combine(path, $"{name}({k}){exte}");
        }

        //public static void RejectResult(string filename)
        //{
        //    string tmp = filename.Replace($"\\{SUBFOLDER_INBOX}\\", $"\\{SUBFOLDER_REJECTED}\\");
        //    File.Move(filename, tmp);
        //}

        public static string LimitFileNameLength(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return INVALID_FILENAME_SUFFIX;

            //Tolgo dal nome del fie eventuali caratteri no amissibili
            char[] invalid = Path.GetInvalidFileNameChars();
            fileName = new String(fileName.Where(c => !invalid.Contains(c)).ToArray());

            //Limito la lunghezza e modifico il nome di files troppo lunghi
            if (fileName.Length > MAX_BIN_FILENAME_LENGTH)
                return fileName.Substring(0, MAX_BIN_FILENAME_LENGTH) + "_" + INVALID_FILENAME_SUFFIX;

            return fileName;
        }

        #endregion

        #region SMSServer ed SMS on file from SAC

        public static bool AddRejectedSms(SMSCommunication sc) //Togliendo il prefisso SMS si potrebbe unificare con AddRejectedPush in un unica AddRejectedCommunication
        {
            return !string.IsNullOrEmpty(Setcha(sc, "SMS" + ".xml", SUBFOLDER_REJECTED, SacApplication.Current.FileStorageOptions.CommunicationsPath, false, true));
        }

        public static void DeleteInboxedSms(string fileName)
        {
            string pathFileName = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.CommunicationsPath, SUBFOLDER_INBOX, fileName);
            File.Delete(pathFileName);
        }

        //Usato solo dall'SmsServer per scrivere gli SMS nella Incoming directory del SAC
        public static bool AddIncomingSms(SmsDataToSAC smsData, string incomingSMSDir)
        {
            string filePath = incomingSMSDir;
            string fileName = smsData.smsOrigAddress + ".xml";
            string filePathAndName = Path.Combine(filePath, fileName);
            LoggerManager.Info("filePathAndName = {0}", filePathAndName);

            using (FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML()))
                return fss.SerializeObject(smsData, filePathAndName);
        }

        //Usato solo dal SAC per scrivere gli SMS nella Outgoing directory
        public static bool AddOutgoingSms(SmsDataFromSAC smsData, string outgoingSmsDir)
        {
            string filePath = Path.Combine(outgoingSmsDir, "SMS.xml");
            FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML());
            return fss.SerializeObject(smsData, filePath);
        }

        //Usato solo dall'SmsServer per leggere gli SMS nella Outgoing directory del SAC
        //Il SAC mette gli SMS nella Outgoing directory, e l'SmsServer li legge per inoltrarli
        public static SmsDataFromSAC GetOutgoingSms(string fileName)
        {
            using (FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML()))
            {
                fss.DeserializeObject(fileName, out SmsDataFromSAC result);
                return result;
            }
        }

        //Usato solo dall'SmsServer per cancellare i file degli SMS nella Outgoing directory del SAC 
        //dopo averli letti
        public static void DeleteOutgoingSms(string fileName)
        {
            File.Delete(fileName);
        }

        //Usato solo dall'smsServer all'avvio per leggere la coda di eventuali SMS provenienti dal SAC
        //che non erano stati inoltrati verso la PSTI ed erano stati salvati al precedente spegnimento.
        public static List<SmsDataFromSAC> readSmsFromSacList(string dirName)
        {
            string filePath = Path.Combine(dirName, "SmsFromSacQueue.xml");
            FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML());
            fss.DeserializeObject(filePath, out List<SmsDataFromSAC> result);
            return result;
        }

        //Usato solo dall'smsServer all'avvio per leggere la coda di eventuali SMS destinati al SAC che 
        //non erano stati inoltrati ed erano stati salvati al precedente spegnimento.
        public static List<SmsDataToSAC> readSmsToSacList(string dirName)
        {
            string filePath = Path.Combine(dirName, "SmsToSacQueue.xml");
            FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML());
            fss.DeserializeObject(filePath, out List<SmsDataToSAC> result);
            return result;
        }

        //Usato solo dall'smsServer allo spegnimento per salvare la coda di eventuali SMS ricevuti dal SAC e non inoltrati alla PSTI
        public static void writeSmsFromSacQueue(Queue<SmsDataFromSAC> smsQueue, string dirName)
        {
            //Creo una lista dalla coda
            List<SmsDataFromSAC> serializableList = new List<SmsDataFromSAC>(smsQueue);
            string filePath = Path.Combine(dirName, "SmsFromSacQueue.xml");
            using (FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML()))
                fss.SerializeObject(serializableList, filePath, true);
        }

        //Usato solo dall'smsServer per cancellare il file contenente la coda di eventuali SMS ricevuti dal SAC e non inoltrati alla PSTI
        public static void deleteSmsFromSacQueueFile(string dirName)
        {
            string filePath = Path.Combine(dirName, "SmsFromSacQueue.xml");
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        //Usato solo dall'smsServer allo spegnimento per salvare la coda di eventuali SMS che ancora non sono stati inoltrati verso il SAC
        public static void writeSmsToSacQueue(Queue<SmsDataToSAC> smsQueue, string dirName)
        {
            //Creo una lista dalla coda
            List<SmsDataToSAC> serializableList = new List<SmsDataToSAC>(smsQueue);
            string filePath = Path.Combine(dirName, "SmsToSacQueue.xml");
            using (FileSystemSerializer fss = new FileSystemSerializer(new StreamSerializationXML()))
                fss.SerializeObject(serializableList, filePath);
        }

        //Usato solo dall'smsServer per cancellare il file contenente la coda di eventuali SMS che ancora non sono stati inoltrati verso il SAC
        public static void deleteSmsToSacQueueFile(string dirName)
        {
            string filePath = Path.Combine(dirName, "SmsToSacQueue.xml");
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

        #endregion

        #region Supporto alla serializzazione

        /// <summary>
        /// Metodo generico per la deserializzazione di un file dalla cartella Registries\Main
        /// </summary>
        /// <typeparam name="T">Generico di tipo non primitivo</typeparam>
        /// <param name="filename">Nome del file da deserializzare</param>
        /// <returns>Oggetto deserializzato del tipo richiesto</returns>
        public static T Gotcha<T>(string filename, bool XmlFormat = true) where T : class, new()
        {
            return Gotcha<T>(filename, SUBFOLDER_MAIN, SacApplication.Current.FileStorageOptions.PdrStorePath, XmlFormat);
        }

        /// <summary>
        /// Serializzazione XML o binaria dell'oggetto (non primitivo) nel file indicato nella cartella Registries/Main
        /// </summary>
        /// <typeparam name="T">Tipo dell'oggetto da serializzare, non può essere un tipo primitivo</typeparam>
        /// <param name="sd">Oggetto da serializzare</param>
        /// <param name="filename">Nome del file, se esistente viene sovrascritto</param>
        /// <returns>Esito della serializzazione XML o binaria</returns>
        public static string Setcha<T>(T sd, string filename) where T : class, new()
        {
            return Setcha(sd, filename, SUBFOLDER_MAIN, SacApplication.Current.FileStorageOptions.PdrStorePath, true, true);
        }

        /// <summary>
        /// Metodo generico per la deserializzazione di un file
        /// </summary>
        /// <typeparam name="T">Generico di tipo non primitivo</typeparam>
        /// <param name="filename">Nome del file da deserializzare</param>
        /// <returns>Oggetto deserializzato del tipo richiesto</returns>
        public static T Gotcha<T>(string filename, string subfolder, string mainfolder, bool XmlFormat, string extrafolder = "") where T : class, new()
        {
            T sd = null;
            string filePath = BuildFullPathFileName(mainfolder, subfolder, filename, extrafolder);
            LoggerManager.Debug("Loading data from file {0}", filePath);
            if (File.Exists(filePath))
            {
                StreamSerialization ss;
                if (XmlFormat)
                    ss = new StreamSerializationXML();
                else
                    ss = new StreamSerializationProtoBuffer();

                FileSystemSerializer fss = new FileSystemSerializer(ss);
                fss.DeserializeObject(filePath, out sd);
                LoggerManager.Info("Loaded data from " + Path.GetFileName(filePath));
            }
            else
                LoggerManager.Warn($"File {filePath} not found");
            return sd ?? new T();
        }

        /// <summary>
        /// Serializzazione XML o binaria dell'oggetto (non primitivo) nel file e nella struttura di cartelle indicata
        /// </summary>
        /// <typeparam name="T">Tipo dell'oggetto da serializzare, non può essere un tipo primitivo</typeparam>
        /// <param name="sd">Oggetto da serializzare</param>
        /// <param name="filename">Nome del file (può essere cambiato se il file è già presente e non è possibile sovrascriverlo)</param>
        /// <param name="subfolder">Sottocartella di destinazione (Inbox, Received, Rejected...)</param>
        /// <param name="mainfolder">Cartella di destinazione (Commands, Result, Registries, ...)</param>
        /// <param name="Overwrite">Flag indicante l'azione da intraprendere in caso di file già presente</param>
        /// <returns>nome del file su cui è stato serializzato</returns>
        public static string Setcha<T>(T sd, string filename, string subfolder, string mainfolder, bool Overwrite, bool xml, string extrafolder = "") where T : class, new()
        {
            string filePath = BuildFullPathFileName(mainfolder, subfolder, filename, extrafolder);
            StreamSerialization ss;

            if (xml)
                ss = new StreamSerializationXML();
            else
                ss = new StreamSerializationProtoBuffer();

            FileSystemSerializer fss = new FileSystemSerializer(ss);
            return fss.SerializeObject(sd, filePath, Overwrite) ? fss.Name : null;
        }

        //public class CustomStaticDataSource : IStaticDataSource
        //{
        //    private Stream _stream;

        //    // Implement method from IStaticDataSource
        //    public Stream GetSource() { return _stream; }

        //    // Call this to provide the memorystream
        //    public void SetStream(Stream inputStream)
        //    {
        //        _stream = inputStream;
        //        _stream.Position = 0;
        //    }
        //}

        #endregion

        #region Trace Measures

        public static Dictionary<string, List<string>> GetTraceMeasuresStore()
        {
            return Gotcha<Dictionary<string, List<string>>>(FILE_TRACE_MEASURES_RANGES);
        }

        /// <summary>
        /// Riscrive interamente il dizionario dei dati recuperati
        /// </summary>
        /// <param name="sd">Dizionario dei dati da salvare</param>
        /// <returns>true se andato a buon fine</returns>
        public static bool RenewTraceMeasure(Dictionary<string, List<string>> sd)
        {
            return !string.IsNullOrEmpty(Setcha(sd, FILE_TRACE_MEASURES_RANGES, SUBFOLDER_MAIN, SacApplication.Current.FileStorageOptions.PdrStorePath, true, true));
        }

        /// <summary>
        /// Riscrive interamente il dizionario dei dati recuperati
        /// </summary>
        /// <param name="sd">Dizionario dei dati da salvare</param>
        /// <returns>true se andato a buon fine</returns>
        public static bool RenewTraceMeasureLastTime(Dictionary<string, List<string>> sd)
        {
            return !string.IsNullOrEmpty(Setcha(sd, FILE_TRACE_MEASURES_LASTTIME, SUBFOLDER_MAIN, SacApplication.Current.FileStorageOptions.PdrStorePath, true, true));
        }

        #endregion

        #region Firmware

        public static bool ChangeFirmware(Byte[] fileData, string fileName, bool delete)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                    return true;

                string filePath = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_FIRMWARE, fileName);
                if (delete)
                {
                    File.Delete(filePath);
                }
                else
                {
                    //se il file del firmware non eiste --> creo il file; altrimenti niente 
                    if (!File.Exists(filePath))
                    {
                        FileStream writer = new FileStream(filePath, FileMode.Create);
                        writer.Write(fileData, 0, fileData.Length);
                        writer.Close();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                // log error, file could be corrupted? Need renew?
                LoggerManager.Error("Errore: " + ex.Message, ex);
                return false;
            }
        }

        public static bool CheckFirmwareFileExistance(string fileName)
        {
            string filePath = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_FIRMWARE, fileName);
            return File.Exists(filePath);
        }

        public static string GetFirmwareFileCompletePath(string fileName)
        {
            return BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_FIRMWARE, fileName);
        }

        public static bool DeleteFirmwareFiles()
        {
            //TMBL [SHARING Configuration SUBFOLDER_FIRMWARE]
            var pdrStorePath = SacApplication.Current.FileStorageOptions.PdrStorePath;
            string dirPath = Path.Combine(pdrStorePath, SUBFOLDER_FIRMWARE);
            DirectoryInfo di = new DirectoryInfo(dirPath);
            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            return true;
        }

        #endregion       

        #region DLMS CAT (Client Association Table)

        public static Stream CAT_InputStream(string sDeviceId, string sVersioneFirmware)
        {
            Stream streamResult = null;
            if (!string.IsNullOrEmpty(sVersioneFirmware))   //La vers.FW viene letta da Anagrafica! Attenzione al valore preimpostato di default!
            {
                if ((streamResult = GetEmbeddedCAT(sDeviceId, sVersioneFirmware)) != null)
                    return streamResult;

                if ((streamResult = GetFileCAT(sDeviceId, sVersioneFirmware)) != null)
                    return streamResult;
            }
            return GetFileCAT(sDeviceId, sDeviceId);
        }

        private static Stream GetEmbeddedCAT(string sLogHeader, string sVersioneFirmware)
        {
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            string sResourceName = string.Format("PersistentStore.FileStore.ProtDlmsResources.CAT_{0}.xml", sVersioneFirmware);
            LoggerManager.Debug("ID {0} - Looking for embedded resource {1}", sLogHeader, sResourceName);
            return assembly.GetManifestResourceStream(sResourceName);
        }

        private static Stream GetFileCAT(string sLogHeader, string sName)
        {
            if (sName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)  //Non ci devono essere caratteri speciali nel nome del file (ad es '\' oppure':')
                return null;
            string sResourceName = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_INBOX, string.Format("CAT_{0}.xml", sName));
            LoggerManager.Debug("ID {0} - Looking for external file resource {1}", sLogHeader, sResourceName);
            if (File.Exists(sResourceName))
                return new FileStream(sResourceName, FileMode.Open);
            return null;
        }

        public static bool DeleteFileCATByDeviceId(string deviceId)
        {
            if (deviceId.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)  //Non ci devono essere caratteri speciali nel nome del file (ad es '\' oppure':')
                return false;
            string sResourceName = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_INBOX, string.Format("CAT_{0}.xml", deviceId));
            LoggerManager.Debug("ID {0} - Deleting external file resource {1}", deviceId, sResourceName);
            try
            {
                if (File.Exists(sResourceName))
                    File.Delete(sResourceName);
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("ID {0} - Error Deleting file resource {1}: {2}", deviceId, sResourceName, ex.Message);
                return false;
            }
            return true;
        }

        public static Stream CAT_OutputStream(string sLogHeader, string sResourceName)
        {
            string sFileName = BuildFullPathFileName(SacApplication.Current.FileStorageOptions.PdrStorePath, SUBFOLDER_INBOX, string.Format("CAT_{0}.xml", sResourceName));
            LoggerManager.Debug("ID {0} - Prepare external file resource {1}", sLogHeader, sFileName);
            return UniqueFileName.GenerateStreamFromName(sFileName);
        }

        #endregion        
    }
}
