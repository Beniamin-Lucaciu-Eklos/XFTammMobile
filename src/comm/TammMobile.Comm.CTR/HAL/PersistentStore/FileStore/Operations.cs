using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Ctr.HAL.Common;
using System.IO;
using TammMobile.Comm.Ctr.Types;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Ctr.HAL.PersistentStore.FileStore
{
    public static class Operations
    {
        private const char SEPARATORE_TIMESTAMP = '@';

        #region Constants

        public const string KEY_PDRSTOREFOLDER = "FSSerializables.PDRStoreFolder";
        public const string KEY_COMMANDSFOLDER = "FSSerializables.CommandsFolder";
        public const string KEY_RESULTSFOLDER = "FSSerializables.ResultsFolder";
        public const string KEY_FASTFOLDER = "FSSerializables.FastFolder";
        public const string KEY_COMMUNICATIONSFOLDER = "FSSerializables.CommunicationsFolder";
        public const string KEY_DIRECTIVESFOLDER = "FSSerializables.DirectivesFolder";
        public const string KEY_FIRMWAREFOLDER = "FSSerializables.FirmwareFolder";
        public const string KEY_AFTERNOTIFYACTION = "FSSerializables.AfterNotifyAction";
        public const string KEY_FTPFOLDER = "FSSerializables.FtpFolder";
        public const string KEY_NETWORKFOLDER = "FSSerializables.NetworkFolder";

        public const string VALUE_DELETE_AFTERNOTIFYACTION = "Delete";
        public const string VALUE_MOVE_AFTERNOTIFYACTION = "Move";

        public const string SUBFOLDER_INBOX = "InBox";
        public const string SUBFOLDER_RECEIVED = "Received";
        public const string SUBFOLDER_REJECTED = "Rejected";
        public const string SUBFOLDER_MAIN = "Main";
        public const string SUBFOLDER_FIRMWARE = "Firmware";
        public const string SUBFOLDER_RUNNING = "Running";
        public const string SUBFOLDER_FTPDATA = "DATA";
        public const string SUBFOLDER_FTPALARM = "ALARM";

        public const string FILE_MAIN = "PDRStore.xml";
        public const string FILE_MAIN_SDF = "PDRStore.sdf";
        public const string FILE_TODAYOUTBOUND = "TodayOutbounds.xml";
        public const string FILE_WDB = "WDB.xml";
        public const string FILE_SACREF = "SACReferences.xml";
        public const string FILE_TRACE_MEASURES_RANGES = "TraceMeasuresRange.xml";

        public const string FILE_SLA = "SLAStore.xml";

        #endregion

        private static object resultsLocker = new object();

        #region PDR

        /// <summary>
        /// Aggiunge una anagrafica PDR allo store
        /// </summary>
        /// <param name="s">Anagrafica PDR</param>
        /// <returns>true se andato a buon fine</returns>
        public static bool AddPDR(StrategyRegistry s)
        {
            try
            {
                XmlSerializableDictionary<string, StrategyRegistry> diz = GetPDRStore();
                if (diz.ContainsKey(s.CODUTE))
                {
                    //Se il PDR c'è già lo rimpiazzo
                    diz[s.CODUTE] = s;
                }
                else
                {
                    //Altrimenti lo aggiungo
                    diz.Add(s.CODUTE, s);
                }
                if (RenewPDRStore(diz))
                {
                    return SerializeStrategyRegistry(s, true);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.GetInstance().Write("AddPDR -> Errore: " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
            }
            return SerializeStrategyRegistry(s, false);
            //bool res = false;
            //try
            //{
            //    //Recupero lo store intero
            //    //string filePath = Path.Combine(ConfigurationSettings.AppSettings[KEY_PDRSTOREFOLDER], SUBFOLDER_MAIN);
            //    //filePath = Path.Combine(filePath, FILE_MAIN);
            //    string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_MAIN);

            //    //Deserializzo
            //    XmlSerializableDictionary<string, StrategyRegistry> diz = XMLSerialization.DeserializeObject<SerializableDictionary<string, StrategyRegistry>>(filePath);

            //    if (diz == null)
            //        diz = new XmlSerializableDictionary<string, StrategyRegistry>();

            //    // Se il PDR c'è già lo rimpiazzo
            //    if (diz.ContainsKey(s.CODUTE))
            //    {
            //        diz.Remove(s.CODUTE);
            //    }

            //    //Aggiungo l'entry
            //    diz.Add(s.CODUTE, s);

            //    //Serializzo su File
            //    if (XMLSerialization.SerializeObject(diz, filePath))
            //    {
            //        // Serializzo anche nella cartella per le notifiche singole
            //        //filePath = Path.Combine(ConfigurationSettings.AppSettings[KEY_PDRSTOREFOLDER], SUBFOLDER_INBOX);
            //        //filePath = XMLPathFileName(filePath, s.CODUTE, true);
            //        filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_INBOX, s.CODUTE + ".xml");
            //        //filePath = GenerateUniqueFileNameFrom(filePath, true);
            //        FileStream fs = GenerateUniqueFileStreamFrom(filePath);
            //        res = XMLSerialization.SerializeObject(s, fs);
            //    }
            //}
            //catch (System.Exception ex)
            //{
            //    // add log error
            //    LoggerManager.GetInstance().Write("AddPDR -> Errore: " + ex.Message, LoggerLevel.Error, LoggerType.TextFile, ex);
            //    //string filePath = Path.Combine(ConfigurationSettings.AppSettings[KEY_PDRSTOREFOLDER], SUBFOLDER_REJECTED);
            //    //filePath = XMLPathFileName(filePath, s.CODUTE, true);
            //    string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_REJECTED, s.CODUTE + ".xml");
            //    FileStream fs = GenerateUniqueFileStreamFrom(filePath);
            //    XMLSerialization.SerializeObject(s, fs);
            //}
            //return res;
        }
        private static bool SerializeStrategyRegistry(StrategyRegistry sry, bool successFolder)
        {
            //Serializzo la singola strategia nella cartella 'Inbox' o 'Rejected' per segnalare l'evento
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, (successFolder) ? SUBFOLDER_INBOX : SUBFOLDER_REJECTED, sry.CODUTE + ".xml");
            FileStream fs = GenerateUniqueFileStreamFrom(filePath);
            return XMLSerialization.SerializeObject(sry, fs);
        }

        /// <summary>
        /// Riscrive interamente lo store
        /// </summary>
        /// <param name="sd">Anagrafiche PDR da salvare</param>
        /// <returns>true se andato a buon fine</returns>
        public static bool RenewPDRStore(XmlSerializableDictionary<string, StrategyRegistry> sd)
        {
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_MAIN);
            LoggerManager.GetInstance().Write("Saving PDR store in " + filePath, LoggerLevel.Information, LoggerTypes.TextFile);
            //Serializzo su File
            return XMLSerialization.SerializeObject(sd, filePath);
        }

        /// <summary>
        /// Ritorna l'intero store delle anagrafiche
        /// </summary>
        /// <returns></returns>
        public static XmlSerializableDictionary<string, StrategyRegistry> GetPDRStore()
        {
            XmlSerializableDictionary<string, StrategyRegistry> diz = null;
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_MAIN);
            LoggerManager.GetInstance().Write("Updating PDR store from file " + filePath, LoggerLevel.Information, LoggerTypes.TextFile);
            if (File.Exists(filePath))
            {
                //Deserializzo
                diz = XMLSerialization.DeserializeObject<XmlSerializableDictionary<string, StrategyRegistry>>(filePath);
            }

            if (diz == null)
                diz = new XmlSerializableDictionary<string, StrategyRegistry>();

            return diz;
        }

        #endregion

        #region Command

        /// <summary>
        /// Aggiunge/Aggiorna un comando nello store
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <param name="command">Comando</param>
        /// <param name="commandCanceled">Eventuale comando annullato dal comando salvato</param>
        /// <returns>true se andato a buon fine</returns>
        public static bool AddCommand(string pdr, StrategyCommand command, out Guid commandCanceled)
        {
            bool res = false;
            commandCanceled = System.Guid.Empty;

            try
            {
                //Recupero il file dei comandi
                //string filePath = Path.Combine(ConfigurationSettings.AppSettings[KEY_COMMANDSFOLDER], SUBFOLDER_INBOX);
                //filePath = XMLPathFileName(filePath, pdr, true);
                string filePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, SUBFOLDER_INBOX, pdr + ".xml");

                //Deserializzo
                List<StrategyCommand> ls = XMLSerialization.DeserializeObject<List<StrategyCommand>>(filePath);

                if (ls == null)
                    ls = new List<StrategyCommand>();

                // Se il comando c'è già lo rimpiazzo
                StrategyCommand existing = ls.Find(sc => sc.Command == command.Command);
                if (existing != null)
                {
                    commandCanceled = existing.Ticket;
                    ls.Remove(existing);
                }

                ls.Add(command);

                // Serializzo 
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                res = XMLSerialization.SerializeObject(ls, filePath);


            }
            catch (System.Exception ex)
            {
                // add log error
                LoggerManager.GetInstance().Write("AddCommand -> Errore: " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                // save a copy to rejected folder
                SaveCommand(pdr, new StrategyCommand[] { command }, SUBFOLDER_REJECTED);
            }
            return res;

        }

        public static bool RejectCommand(string pdr, StrategyCommand[] scArray, bool RunningCommand)
        {
            try
            {
                return SaveCommand(pdr, scArray, SUBFOLDER_REJECTED);
            }
            finally
            {
                string orgFilePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, RunningCommand ? SUBFOLDER_RUNNING : SUBFOLDER_INBOX, pdr + ".xml");
                File.Delete(orgFilePath);
            }
        }

        public static bool CommitCommand(string pdr, StrategyCommand[] scArray, bool RunningCommand)
        {
            try
            {
                return SaveCommand(pdr, scArray, SUBFOLDER_RECEIVED);
            }
            finally
            {
                string orgFilePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, RunningCommand ? SUBFOLDER_RUNNING : SUBFOLDER_INBOX, pdr + ".xml");
                File.Delete(orgFilePath);
            }
        }

        public static bool KeepCommand(string pdr, StrategyCommand[] scArray)
        {
            try
            {
                //Rimozione eventuali file presenti nella cartella di destinazione (RUNNING)
                //Si potrebbe estendere il funzionamento aggiungendo il nuovo comando a quello preesistente ma al momento solo
                //il download del firmware può essere EUNNING e non ne possiamo fare più di uno alla volta ... magari in futuro ...
                string orgFilePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, SUBFOLDER_RUNNING, pdr + ".xml");
                if (File.Exists(orgFilePath))
                    File.Delete(orgFilePath);
                return SaveCommand(pdr, scArray, SUBFOLDER_RUNNING);
            }
            finally
            {
                string orgFilePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, SUBFOLDER_INBOX, pdr + ".xml");
                File.Delete(orgFilePath);
            }
        }


        private static bool SaveCommand(string pdr, StrategyCommand[] scArray, string subFolder)
        {
            return SerializeCommand(pdr, scArray, KEY_COMMANDSFOLDER, subFolder);
        }

        private static bool SerializeCommand(string pdr, StrategyCommand[] scArray, string folder, string subFolder)
        {
            if (scArray == null)
                return false;
            if (!scArray.Any())
                return true;
            try
            {
                string filePath = BuildCompleteFilePath(folder, subFolder, pdr + ".xml");
                FileStream fs = GenerateUniqueFileStreamFrom(filePath);
                return XMLSerialization.SerializeObject(scArray, fs);
            }
            catch (Exception ex)
            {
                // log error
                LoggerManager.Error("Exception: {0}", ex, ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Aggiunge/Aggiorna una lista di comandi comando nello store
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <param name="command">Comando</param>
        /// <param name="commandCanceled">Eventuali comandi annullati dal comando salvato</param>
        /// <returns>true se andato a buon fine</returns>
        public static bool AddCommandList(string pdr, List<StrategyCommand> commands, out List<Guid> commandCanceled)
        {
            bool res = false, filePresente = false;
            List<StrategyCommand> ls = null;
            commandCanceled = new List<Guid>();

            try
            {
                //Recupero il file dei comandi
                string filePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, SUBFOLDER_INBOX, pdr + ".xml");

                filePresente = File.Exists(filePath);

                if (!filePresente)
                    ls = commands;
                else
                {
                    //Deserializzo
                    ls = XMLSerialization.DeserializeObject<List<StrategyCommand>>(filePath);

                    foreach (StrategyCommand sc in commands)
                    {
                        // Se il comando c'è già lo rimpiazzo                         
                        StrategyCommand existing = ls.Find(sci => sci.Key == sc.Key);
                        if (existing != null)
                        {
                            //Annullo tutti i comandi di quel ticket, perchè potenzialmente collegati
                            commandCanceled.Add(existing.Ticket);
                            ls.RemoveAll(str => str.Ticket == existing.Ticket);
                            //ls.Remove(existing);
                        }
                        ls.Add(sc);
                    }
                }

                // Serializzo 
                if (filePresente)
                {
                    File.Delete(filePath);
                }
                res = XMLSerialization.SerializeObject(ls, filePath);

            }
            catch (System.Exception ex)
            {
                // add log error
                LoggerManager.GetInstance().Write("AddCommandList -> Errore: " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                string filePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, SUBFOLDER_REJECTED, pdr + ".xml");
                FileStream fs = GenerateUniqueFileStreamFrom(filePath);
                res = XMLSerialization.SerializeObject(commands, fs);
            }
            return res;


        }

        /// <summary>
        /// Ritorna i comandi pendenti per un PDR
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <returns>Lista dei comandi pendenti</returns>
        public static List<StrategyCommand> GetCommands(string pdr)
        {
            return GetCommands(pdr, SUBFOLDER_INBOX);

            //bool filePresente;
            //List<StrategyCommand> ls = null;

            ////Recupero il file dei comandi
            ////string filePath = Path.Combine(ConfigurationSettings.AppSettings[KEY_COMMANDSFOLDER], SUBFOLDER_INBOX);
            ////filePath = XMLPathFileName(filePath, pdr, false);
            //string filePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, SUBFOLDER_INBOX, pdr + ".xml");

            //filePresente = File.Exists(filePath);
            //if (filePresente)
            //{
            //    //Deserializzo
            //    ls = XMLSerialization.DeserializeObject<List<StrategyCommand>>(filePath);
            //}

            //if (ls == null)
            //    return new List<StrategyCommand>();

            //return ls;
        }

        /// <summary>
        /// Ritorna i nuovi comandi da inviare ad un PDR
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <returns>Lista dei comandi pendenti</returns>
        public static List<StrategyCommand> GetNewCommands(string pdr)
        {
            return GetCommands(pdr, SUBFOLDER_INBOX);
        }

        /// <summary>
        /// Ritorna i comandi che sono già in corso di esecuzione (tipicamente trasferimenti immagine) su di un PDR
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <returns>Lista dei comandi in esecuzione</returns>
        public static List<StrategyCommand> GetRunningCommands(string pdr)
        {
            return GetCommands(pdr, SUBFOLDER_RUNNING);
        }

        /// <summary>
        /// Mi dice se esistono comandi pendenti per un certo pdr
        /// </summary>
        /// <param name="pdr"></param>
        /// <returns></returns>
        public static bool CheckCommandExistance(string pdr)
        {
            //Recupero il file dei comandi
            //string filePath = Path.Combine(ConfigurationSettings.AppSettings[KEY_COMMANDSFOLDER], SUBFOLDER_INBOX);
            //filePath = XMLPathFileName(filePath, pdr, false);
            string filePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, SUBFOLDER_INBOX, pdr + ".xml");

            return File.Exists(filePath);
        }


        /// <summary>
        /// Lettura dei comandi per il PDR indicato presenti nella cartella specificata
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <returns>Lista dei comandi, null in caso di errore nella deserializzazione da file</returns>
        private static List<StrategyCommand> GetCommands(string pdr, string folder)
        {
            //Recupero il file dei comandi
            string filePath = BuildCompleteFilePath(KEY_COMMANDSFOLDER, folder, pdr + ".xml");

            if (!File.Exists(filePath))
            {
                return new List<StrategyCommand>();
            }
            //Deserializzo
            return XMLSerialization.DeserializeObject<List<StrategyCommand>>(filePath); //In caso di fallimento della deserializzazione ottengo un NULL, non una lista vuota.
        }

        public static HashSet<string> RunningCommandsRecipients
        {
            get
            {
                return CommandsRecipients(SUBFOLDER_RUNNING);
            }
        }
        public static HashSet<string> NewCommandsRecipients
        {
            get
            {
                return CommandsRecipients(SUBFOLDER_INBOX);
            }
        }
        public static HashSet<string> CommandsRecipients(string folderName)
        {
            throw new NotImplementedException();
            //            //Recupero il file dei comandi
            //#pragma warning disable CS0618 // Type or member is obsolete
            //            string filePath = Path.Combine(ConfigurationSettings.AppSettings[KEY_COMMANDSFOLDER], folderName);
            //#pragma warning restore CS0618 // Type or member is obsolete
            //            DirectoryInfo di = new DirectoryInfo(Path.GetFullPath(filePath));
            //            FileInfo[] rgFiles = di.GetFiles("*.xml");
            //            HashSet<string> Results = new HashSet<string>();
            //            foreach (FileInfo fi in rgFiles)
            //            {
            //                Results.Add(Path.GetFileNameWithoutExtension(fi.FullName));
            //            }
            //            return Results;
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
            return BuildCompleteFilePath(KEY_DIRECTIVESFOLDER, SUBFOLDER_INBOX, pdr + ".xml");
        }

        public static bool SaveDirective(string pdr, StrategyCommand sc)
        {
            return SerializeCommand(pdr, new StrategyCommand[] { sc }, KEY_DIRECTIVESFOLDER, SUBFOLDER_INBOX);
        }

        #endregion




        #region SAC Ref

        /// <summary>
        /// Aggiunge/Aggiorna un SACRef nello store
        /// </summary>
        /// <param name="groups"></param>
        /// <returns></returns>
        public static bool RenewSACRefList(XmlSerializableDictionary<string, SACReferenceGroup> groups)
        {
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_SACREF);
            LoggerManager.GetInstance().Write("Saving SAC reference in " + filePath, LoggerLevel.Information, LoggerTypes.TextFile);
            //Serializzo su File
            return XMLSerialization.SerializeObject(groups, filePath);
        }

        public static XmlSerializableDictionary<string, SACReferenceGroup> GetSACReferences()
        {
            XmlSerializableDictionary<string, SACReferenceGroup> diz = null;
            //Recupero il file dei Gruppi di Riferimenti
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_SACREF);
            LoggerManager.GetInstance().Write("Updating SAC reference from file " + filePath, LoggerLevel.Information, LoggerTypes.TextFile);
            if (File.Exists(filePath))
            {
                //Deserializzo
                diz = XMLSerialization.DeserializeObject<XmlSerializableDictionary<string, SACReferenceGroup>>(filePath);
            }

            if (diz == null)
                diz = new XmlSerializableDictionary<string, SACReferenceGroup>();

            return diz;
        }

        #endregion

        public static string GetIdByFilename(string filename)
        {
            string nome = Path.GetFileNameWithoutExtension(filename);
            int pos = nome.LastIndexOf(SEPARATORE_TIMESTAMP);
            if (pos == -1)
                pos = nome.Length;
            return nome.Substring(0, pos);
        }

        #region Binary Network Result ------------------------------------------------------------------------------------------------

        public static bool DeleteBinaryResult(NetworkResult result)
        {
            throw new NotImplementedException();
            //#pragma warning disable CS0618 // Type or member is obsolete
            //            switch (ConfigurationSettings.AppSettings[Operations.KEY_AFTERNOTIFYACTION])
            //#pragma warning restore CS0618 // Type or member is obsolete
            //            {
            //                case VALUE_MOVE_AFTERNOTIFYACTION:
            //                    {
            //                        return SaveBinaryResult(result, KEY_NETWORKFOLDER, SUBFOLDER_RECEIVED);
            //                    }

            //                case VALUE_DELETE_AFTERNOTIFYACTION:
            //                    {
            //                        return true;
            //                    }

            //                default:
            //                    {
            //                        throw new NotSupportedException(Operations.KEY_AFTERNOTIFYACTION + " può essere solo " + VALUE_MOVE_AFTERNOTIFYACTION + " o " + VALUE_DELETE_AFTERNOTIFYACTION);
            //                    }
            //            }
        }

        /// <summary>
        /// Adds/Updates a result to the store in binary format
        /// </summary>
        /// <param name="result">Struttura da serializzare</param>
        /// <param name="fast">Flag per richiedere la serializzazione su cartella FAST</param>
        /// <returns>true if saved correctly</returns>
        public static bool AddBinaryResult(NetworkResult result)
        {
            bool res = SaveBinaryResult(result, KEY_NETWORKFOLDER, SUBFOLDER_INBOX);
            if (!res)
            {
                SaveBinaryResult(result, KEY_NETWORKFOLDER, SUBFOLDER_REJECTED);
            }
            return res;
        }

        /// <summary>
        /// Serializza il risultato su file
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <param name="result">Result</param>
        /// <returns>true if saved correctly</returns>
        private static bool SaveBinaryResult(NetworkResult result, string Folder, string subFolder)
        {
            string filePath = BuildCompleteFilePath(Folder, subFolder, result.CODUTE + ".bin");
            using (FileStream fs = GenerateUniqueFileStreamFrom(filePath))
            {
                return (BinarySerialization.SerializeObject(result, fs) > 0);
            }
            //fs.Close();
            //return esito;
        }

        ///// <summary>
        ///// Carica in memoria il contenuto del file più vecchio, in formato binario (.bin), presente nella crtella inbox
        ///// </summary>
        ///// <returns>Il contenuto del file binario</returns>
        //public static NetworkResult LoadOldestBinaryResult()
        //{
        //    string dirPath = Path.Combine(ConfigurationSettings.AppSettings[KEY_NETWORKFOLDER], SUBFOLDER_INBOX);
        //    string filePath;
        //    lock (resultsLocker)
        //    {
        //        filePath = FastDirectoryEnumerator.EnumerateFiles(dirPath, "*.bin").Aggregate((p, r) => r.LastWriteTimeUtc > p.LastWriteTimeUtc ? p : r).Path;
        //        if (filePath == null)
        //        {
        //            return null;
        //        }
        //    }
        //    return LoadBinaryResult(filePath);
        //}

        ///// <summary>
        ///// Ritorna la struttura memorizzata su disco
        ///// </summary>
        ///// <returns>Riposta</returns>
        //public static NetworkResult LoadBinaryResult(string filename)
        //{
        //    if (WaitForFileAvailable(filename, TimeSpan.FromSeconds(5)))
        //    {
        //        FileStream fs = new FileStream(filename, FileMode.Open);
        //        return BinarySerialization.DeserializeObject<NetworkResult>(fs);
        //    }
        //    return null;
        //}

        public static List<FileData> GetBinaryResultsFilesInfo()
        {
            throw new NotImplementedException();
            //#pragma warning disable CS0618 // Type or member is obsolete
            //            string dirPath = Path.Combine(ConfigurationSettings.AppSettings[KEY_NETWORKFOLDER], SUBFOLDER_INBOX);
            //#pragma warning restore CS0618 // Type or member is obsolete
            //            lock (resultsLocker)
            //            {
            //                return FastDirectoryEnumerator.EnumerateFiles(dirPath, "*.bin").ToList();
            //            }
        }

        #endregion

        #region Strategy Result

        public static bool AddStrategyResult(StrategyResult result, bool fast)
        {
            string Key_Folder = (fast) ? KEY_FASTFOLDER : KEY_RESULTSFOLDER;
            bool res = SaveResult(result, Key_Folder, SUBFOLDER_INBOX);
            if (!res)
            {
                // try to save it as rejected
                SaveResult(result, Key_Folder, SUBFOLDER_REJECTED);
            }
            return res;

            //return AddResult(result, sFolder);
        }

        /// <summary>
        /// Ritorna la risposta più vecchia ricevuta
        /// </summary>
        /// <returns>Riposta</returns>
        public static StrategyResult GetSingleResult()
        {
            throw new NotImplementedException();
            //#pragma warning disable CS0618 // Type or member is obsolete
            //            string dirPath = Path.Combine(ConfigurationSettings.AppSettings[KEY_RESULTSFOLDER], SUBFOLDER_INBOX);
            //#pragma warning restore CS0618 // Type or member is obsolete

            //            StrategyResult s = null;
            //            string filePath = null;
            //            DateTime curr = DateTime.MinValue;

            //            lock (resultsLocker)
            //            {
            //                foreach (FileData f in FastDirectoryEnumerator.EnumerateFiles(dirPath))
            //                {
            //                    if (f.LastWriteTimeUtc > curr)
            //                    {
            //                        curr = f.LastWriteTimeUtc;
            //                        filePath = f.Path;
            //                    }
            //                }

            //                if (filePath != null)
            //                {
            //                    //Deserializzo
            //                    s = XMLSerialization.DeserializeObject<StrategyResult>(filePath);

            //                    DeleteResultFile(filePath);
            //                }
            //            }

            //            return s;
        }

        /// <summary>
        /// Adds/Updates a result to the store
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <param name="result">Result</param>
        /// <returns>true if saved correctly</returns>
        //public static bool AddResult(StrategyResult result, string Key_Folder)
        ////private static bool AddResult<T>(T result, string Key_Folder) where T : ISerializableResult
        //{
        //    bool res = SaveResult(result, result.CODUTE, Key_Folder, SUBFOLDER_INBOX);
        //    if (!res)
        //    {
        //        // try to save it as rejected
        //        SaveResult(result, result.CODUTE, Key_Folder, SUBFOLDER_REJECTED);
        //    }
        //    return res;
        //}

        /// <summary>
        /// Rejects a result and save it to rejected folder
        /// </summary>
        /// <param name="pdr">PDR</param>
        /// <param name="result">Result</param>
        /// <returns>true if saved correctly</returns>
        //public static bool RejectResult(StrategyResult result)
        //{
        //    return SaveResult(result, KEY_RESULTSFOLDER, SUBFOLDER_REJECTED); //NOTA Al momento questo metodo non è usato, non prevedo quindi modifiche per la FAST
        //}

        private static bool SaveResult(StrategyResult result, string Key_Folder, string subFolder)
        //private static bool SaveResult<T>(T result, string Name, string Key_Folder, string subFolder)
        {
            bool res = false;

            try
            {
                string filePath = BuildCompleteFilePath(Key_Folder, subFolder, result.CODUTE + ".xml");
                FileStream fs = GenerateUniqueFileStreamFrom(filePath);
                // Serializzo 
                res = XMLSerialization.SerializeObject(result, fs);

            }
            catch (Exception)
            {
                //LoggerManager.GetInstance().Write("SaveResult -> Errore: " + ex.Message, LoggerLevel.Error, LoggerType.TextFile, ex);
                //Perchè loggare tutto se poi l'eccezione viene propagata? Cosa aggungiamo qui di significativo?
                throw;
            }

            return res;
        }
        #endregion

        #region File Utilities ------------------------------------------------------------------------------------------------

        /// <summary>
        /// Dati i tre parametri restituisce un path completo
        /// </summary>
        /// <param name="sOperationFolder">Cartella indicante l'operazione (direttiva, comando, etc)</param>
        /// <param name="subFolder">Cartella di esito (inbox, rejected, results, etc)</param>
        /// <param name="sFileName">Nome del file</param>
        /// <returns>Il path completo</returns>
        public static string BuildCompleteFilePath(string sOperationFolder, string subFolder, string sFileName)
        {
            throw new NotImplementedException();
            //#pragma warning disable CS0618 // Type or member is obsolete
            //            string filePath = Path.Combine(ConfigurationSettings.AppSettings[sOperationFolder], subFolder);
            //#pragma warning restore CS0618 // Type or member is obsolete
            //            return Path.Combine(filePath, sFileName);
        }

        /// <summary>
        /// Elimina un file processato cancellandolo o spostandolo nel folder predefinito
        /// </summary>
        /// <param name="path">File processato</param>
        public static void DeleteResultFile(string path)
        {
            MoveOrDelete(path, SUBFOLDER_RECEIVED);
        }

        /// <summary>
        /// Elimina un file processato e rifiutato cancellandolo o spostandolo nel folder predefinito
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
            throw new NotImplementedException();
            //            if (File.Exists(path))
            //            {
            //#pragma warning disable CS0618 // Type or member is obsolete
            //                if (ConfigurationSettings.AppSettings[Operations.KEY_AFTERNOTIFYACTION] == VALUE_MOVE_AFTERNOTIFYACTION)
            //#pragma warning restore CS0618 // Type or member is obsolete
            //                {
            //                    string newPath = path.Replace("\\" + SUBFOLDER_INBOX + "\\", "\\" + subfolder + "\\");
            //                    //File.Move(path, XMLPathFileName(string.Empty, newPath, true));
            //                    newPath = GenerateUniqueFileNameFrom(newPath);   //Simone: ATTENZIONE un altro thread potrebbe vedere libero il nome segnalato e nascere una corsa.
            //                    File.Move(path, newPath);                       //Potrebbe essere lockata la coppia i istruzioni si 'oUniqueFileNameSync' ma non credo che ci possano essere grossi rischi
            //                }
            //#pragma warning disable CS0618 // Type or member is obsolete
            //                else if (ConfigurationSettings.AppSettings["FSSerializables.AfterNotify"] == VALUE_DELETE_AFTERNOTIFYACTION)
            //#pragma warning restore CS0618 // Type or member is obsolete
            //                {
            //                    File.Delete(path);
            //                }
            //                else
            //                {
            //                    throw new NotSupportedException("FSSerializables.AfterNotify può essere solo Move o Delete");
            //                }
            //}
        }


        /// <summary>
        /// Check if the file is available to use
        /// </summary>
        /// <param name="filename">The name of file to check.</param>
        /// <returns>
        /// Returns true if the specified file has completed upload and is ready for processing.
        /// </returns>
        public static bool FileAvailable(string filename)
        {
            // If the file can be opened for exclusive access it means that the file
            // is no longer locked by another process.
            try
            {
                using (FileStream inputStream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    return true;
                }
            }
            catch (IOException)
            {
                /* Con il codice seguente DOVREBBE essere possibile distinguere l'eccezione di SHARING_VIOLATION
                 * La prima procedura utilizza la chiamata a GetLastWin32Error(), la seconda il valore di HResult dell'Exception
                 * Dovrebbero essee equivalenti na .... NON SONO STATE PROVATE !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                 
                const int ERROR_SHARING_VIOLATION = 32;
                int err = System.Runtime.InteropServices.Marshal.GetLastWin32Error();
                if (err != ERROR_SHARING_VIOLATION)
                    LoggerManager.GetInstance().Write("FileUploadCompleted -> Error " + ex.Message, LoggerLevel.Error, LoggerType.TextFile, ex);
                 
                const int ERROR_SHARING_VIOLATION = (int)0x80070020;
                if (System.Runtime.InteropServices.Marshal.GetHRForException(ex) == ERROR_SHARING_VIOLATION)
                    LoggerManager.GetInstance().Write("FileUploadCompleted -> Error " + ex.Message, LoggerLevel.Error, LoggerType.TextFile, ex);
                 */
                return false;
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
                        if (FileAvailable(filename))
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



        private static object oUniqueFileNameSync = new object();
        public static FileStream GenerateUniqueFileStreamFrom(string sFileName)
        {
            lock (oUniqueFileNameSync)
            {
                string sNewName = GenerateUniqueFileNameFrom(sFileName);
                return new FileStream(sNewName, FileMode.Create);
            }
        }

        public static string GenerateUniqueFileNameFrom(string sFileName)
        {
            lock (oUniqueFileNameSync)
            {
                if (File.Exists(sFileName))
                {
                    string sExtension = Path.GetExtension(sFileName);

                    sFileName = sFileName.Substring(0, sFileName.Length - sExtension.Length); // removes .xml
                    //Modifica introdotta per rendere più rapidamente estraibile la 'coda' aggiunta per differenziare i files 10/03/2014
                    //sFileName += "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + sExtension;
                    sFileName += SEPARATORE_TIMESTAMP + DateTime.Now.ToString("yyyyMMdd_HHmmss") + sExtension;

                    while (File.Exists(sFileName))
                    {
                        sFileName = sFileName.Substring(0, sFileName.Length - sExtension.Length); // removes .xml
                        //Un lieve miglioramente è l'introduzione di un carattere diverso dallo zero in funzione del ManagedThreadId (una lettera minuscola)
                        //Modifica introdotta per rendere più rapidamente estraibile la 'coda' aggiunta per differenziare i files 10/03/2014
                        //sFileName += "_" + (char)((System.Threading.Thread.CurrentThread.ManagedThreadId % 26) + 97) + sExtension;
                        sFileName += "#" + (char)((System.Threading.Thread.CurrentThread.ManagedThreadId % 26) + 97) + sExtension;
                    }
                }
            }
            return sFileName;
        }

        #endregion




        public static bool AddRejectedSms(StrategyCommunication sc)
        {
            string filePath = BuildCompleteFilePath(KEY_COMMUNICATIONSFOLDER, SUBFOLDER_REJECTED, "SMS" + ".xml");
            FileStream fs = GenerateUniqueFileStreamFrom(filePath);
            return XMLSerialization.SerializeObject(sc, fs);
        }

        public static void DeleteInboxedSms(string fileName)
        {
            string pathFileName = BuildCompleteFilePath(KEY_COMMUNICATIONSFOLDER, SUBFOLDER_INBOX, fileName);
            File.Delete(pathFileName);
        }

        public static bool AddRejectedPush(StrategyCommunication sc)
        {
            string filePath = BuildCompleteFilePath(KEY_COMMUNICATIONSFOLDER, SUBFOLDER_REJECTED, "PUSH_" + sc.DatiComunicazione + ".xml");
            FileStream fs = GenerateUniqueFileStreamFrom(filePath);
            return XMLSerialization.SerializeObject(sc, fs);
        }


        //#region SMSServer ed SMS on file from SAC

        ////Usato solo dall'SmsServer per scrivere gli SMS nella Incoming directory del SAC
        //public static bool AddIncomingSms(SmsDataToSAC smsData, string incomingSMSDir)
        //{
        //    string filePath = incomingSMSDir;
        //    string fileName = smsData.smsOrigAddress + ".xml";
        //    string filePathAndName = Path.Combine(filePath, fileName);
        //    LoggerManager.GetInstance().Write(string.Format("filePathAndName = {0}", filePathAndName), LoggerLevel.Information, LoggerType.TextFile);

        //    FileStream fs = GenerateUniqueFileStreamFrom(filePathAndName);

        //    return XMLSerialization.SerializeObject(smsData.strategyCommunication, fs);
        //}

        ////Usato solo dal SAC per scrivere gli SMS nella Outgoing directory
        //public static bool AddOutgoingSms(SmsDataFromSAC smsData, string outgoingSmsDir)
        //{
        //    string filePath = Path.Combine(outgoingSmsDir, "SMS.xml");
        //    FileStream fs = GenerateUniqueFileStreamFrom(filePath);
        //    return XMLSerialization.SerializeObject(smsData, fs);
        //}

        ////Usato solo dall'SmsServer per leggere gli SMS nella Outgoing directory del SAC
        ////Il SAC mette gli SMS nella Outgoing directory, e l'SmsServer li legge per inoltrarli
        //public static SmsDataFromSAC GetOutgoingSms(string fileName)
        //{
        //    SmsDataFromSAC smsFromSac = XMLSerialization.DeserializeObject<SmsDataFromSAC>(fileName);
        //    return smsFromSac;
        //}

        ////Usato solo dall'SmsServer per cancellare i file degli SMS nella Outgoing directory del SAC 
        ////dopo averli letti
        //public static void DeleteOutgoingSms(string fileName)
        //{
        //    File.Delete(fileName);
        //}

        ////Usato solo dall'smsServer all'avvio per leggere la coda di eventuali SMS provenienti dal SAC
        ////che non erano stati inoltrati verso la PSTI ed erano stati salvati al precedente spegnimento.
        //public static List<SmsDataFromSAC> readSmsFromSacList(string dirName)
        //{
        //    string filePath = Path.Combine(dirName, "SmsFromSacQueue.xml");
        //    List<SmsDataFromSAC> serializableList = XMLSerialization.DeserializeObject<List<SmsDataFromSAC>>(filePath);
        //    return serializableList;
        //}

        ////Usato solo dall'smsServer all'avvio per leggere la coda di eventuali SMS destinati al SAC che 
        ////non erano stati inoltrati ed erano stati salvati al precedente spegnimento.
        //public static List<SmsDataToSAC> readSmsToSacList(string dirName)
        //{
        //    string filePath = Path.Combine(dirName, "SmsToSacQueue.xml");
        //    List<SmsDataToSAC> serializableList = XMLSerialization.DeserializeObject<List<SmsDataToSAC>>(filePath);
        //    return serializableList;
        //}

        ////Usato solo dall'smsServer allo spegnimento per salvare la coda di eventuali SMS ricevuti dal SAC e non inoltrati alla PSTI
        //public static void writeSmsFromSacQueue(Queue<SmsDataFromSAC> smsQueue, string dirName)
        //{
        //    //Creo una lista dalla coda
        //    List<SmsDataFromSAC> serializableList = new List<SmsDataFromSAC>(smsQueue);
        //    string filePath = Path.Combine(dirName, "SmsFromSacQueue.xml");
        //    FileStream fs = new FileStream(filePath, FileMode.Create);
        //    XMLSerialization.SerializeObject(serializableList, fs);
        //}

        ////Usato solo dall'smsServer per cancellare il file contenente la coda di eventuali SMS ricevuti dal SAC e non inoltrati alla PSTI
        //public static void deleteSmsFromSacQueueFile(string dirName)
        //{
        //    string filePath = Path.Combine(dirName, "SmsFromSacQueue.xml");
        //    if (File.Exists(filePath))
        //    {
        //        File.Delete(filePath);
        //    }
        //}

        ////Usato solo dall'smsServer allo spegnimento per salvare la coda di eventuali SMS che ancora non sono stati inoltrati verso il SAC
        //public static void writeSmsToSacQueue(Queue<SmsDataToSAC> smsQueue, string dirName)
        //{
        //    //Creo una lista dalla coda
        //    List<SmsDataToSAC> serializableList = new List<SmsDataToSAC>(smsQueue);
        //    string filePath = Path.Combine(dirName, "SmsToSacQueue.xml");
        //    FileStream fs = new FileStream(filePath, FileMode.Create);
        //    XMLSerialization.SerializeObject(serializableList, fs);
        //}

        ////Usato solo dall'smsServer per cancellare il file contenente la coda di eventuali SMS che ancora non sono stati inoltrati verso il SAC
        //public static void deleteSmsToSacQueueFile(string dirName)
        //{
        //    string filePath = Path.Combine(dirName, "SmsToSacQueue.xml");
        //    if (File.Exists(filePath))
        //    {
        //        File.Delete(filePath);
        //    }
        //}

        //#endregion

        //public static XmlSerializableDictionary<string, T> GettaDiz<T>()
        //{
        //    XmlSerializableDictionary<string, T> sd = null;
        //    string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_TRACE_MEASURES_RANGES);
        //    LoggerManager.GetInstance().Write("Updating trace measures from file" + filePath, LoggerLevel.Debug, LoggerType.TextFile);
        //    if (File.Exists(filePath))
        //        sd = PersistentStore.FileStore.XMLSerialization.DeserializeObject<XmlSerializableDictionary<string,T>>(filePath);
        //    return (sd != null) ? sd : new XmlSerializableDictionary<string, T>();
        //}

        public static T Gotcha<T>(string filename) where T : class, new()
        {
            T sd = null;
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, filename);
            LoggerManager.GetInstance().Write("Loading data from file" + filePath, LoggerLevel.Debug, LoggerTypes.TextFile);
            if (File.Exists(filePath))
                sd = XMLSerialization.DeserializeObject<T>(filePath);
            return (sd != null) ? sd : new T();
        }
        public static bool Setcha<T>(T sd, string filename) where T : class, new()
        {
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, filename);
            LoggerManager.GetInstance().Write("Saving data to file" + filePath, LoggerLevel.Debug, LoggerTypes.TextFile);
            return XMLSerialization.SerializeObject(sd, filePath);
        }


        #region Trace Measures

        public static XmlSerializableDictionary<string, List<string>> GetTraceMeasuresStore()
        {
            return Gotcha<XmlSerializableDictionary<string, List<string>>>(FILE_TRACE_MEASURES_RANGES);

            //XmlSerializableDictionary<string, List<string>> sd = null;
            //string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_TRACE_MEASURES_RANGES);
            //LoggerManager.GetInstance().Write("Updating trace measures from file" + filePath, LoggerLevel.Debug, LoggerType.TextFile);
            //if (File.Exists(filePath))
            //    sd = XMLSerialization.DeserializeObject<XmlSerializableDictionary<string, List<string>>>(filePath);
            //return sd != null ? sd : new XmlSerializableDictionary<string, List<string>>();
        }


        /// <summary>
        /// Riscrive interamente il dizionario dei dati recuperati
        /// </summary>
        /// <param name="sd">Dizionario dei dati da salvare</param>
        /// <returns>true se andato a buon fine</returns>
        public static bool RenewTraceMeasure(XmlSerializableDictionary<string, List<string>> sd)
        {
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_TRACE_MEASURES_RANGES);
            //File.Delete(filePath); Inutile perchè la Serializzazione avviene con 'FileMode.Create'
            LoggerManager.GetInstance().Write("Saving TraceMeasuresRange in " + filePath, LoggerLevel.Information, LoggerTypes.TextFile);
            //Serializzo su File
            return XMLSerialization.SerializeObject(sd, filePath);
        }

        #endregion

        #region Firmware

        public static bool ChangeFirmware(Byte[] fileData, string fileName, bool delete)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                    return true;

                LoggerManager.GetInstance().Write("Inizio metodo", LoggerLevel.Information, LoggerTypes.TextFile);
                //string filePath = Path.Combine(ConfigurationSettings.AppSettings[KEY_PDRSTOREFOLDER], SUBFOLDER_FIRMWARE);
                //filePath = Path.Combine(filePath, fileName);
                string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_FIRMWARE, fileName);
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
                LoggerManager.GetInstance().Write("Fine metodo", LoggerLevel.Information, LoggerTypes.TextFile);
                return true;
            }
            catch (Exception ex)
            {
                // log error, file could be corrupted? Need renew?
                LoggerManager.GetInstance().Write("WriteFirmware -> Errore: " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                return false;
            }
        }

        #endregion

        #region SLA

        /// <summary>
        /// Ritorna l'intero store delle anagrafiche
        /// </summary>
        /// <returns></returns>
        public static XmlSerializableDictionary<string, SlaEntry> GetSLAStore()
        {
            XmlSerializableDictionary<string, SlaEntry> diz = null;
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_SLA);
            LoggerManager.GetInstance().Write("Updating SLA Store from file " + filePath, LoggerLevel.Information, LoggerTypes.TextFile);
            if (File.Exists(filePath))
            {
                //Deserializzo
                diz = XMLSerialization.DeserializeObject<XmlSerializableDictionary<string, SlaEntry>>(filePath);
            }
            if (diz == null)
                diz = new XmlSerializableDictionary<string, SlaEntry>();

            return diz;
        }

        public static bool WriteSLAStore(XmlSerializableDictionary<string, SlaEntry> slaDictionary)
        {
            string filePath = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_MAIN, FILE_SLA);
            //File.Delete(filePath); Inutile perchè la Serializzazione avviene con 'FileMode.Create'
            LoggerManager.GetInstance().Write("Saving SLAStore in " + filePath, LoggerLevel.Information, LoggerTypes.TextFile);
            //Serializzo su File
            return XMLSerialization.SerializeObject(slaDictionary, filePath);
        }

        #endregion

        #region FTP files

        public static void moveFtpFiles(string[] filesList, string destDir)
        {
            throw new NotImplementedException();
            //            if ((filesList != null) && (!string.IsNullOrEmpty(destDir)))
            //            {
            //                //Nella lista devo avere i percorsi interi, altrimenti se mi arriva un file pippo.txt non so da dove devo andarlo a prendere
            //                LoggerManager.GetInstance().Write(string.Format("filesList.Length = {0}", filesList.Length), LoggerLevel.Information, LoggerTypes.TextFile);
            //#pragma warning disable CS0618 // Type or member is obsolete
            //                string destDirPath = Path.Combine(ConfigurationSettings.AppSettings[Operations.KEY_COMMUNICATIONSFOLDER], destDir);
            //#pragma warning restore CS0618 // Type or member is obsolete
            //                LoggerManager.GetInstance().Write(string.Format("destDirPath = {0}", destDirPath), LoggerLevel.Information, LoggerTypes.TextFile);

            //                if (Directory.Exists(destDirPath))
            //                {
            //                    string fileName = string.Empty;
            //                    string destFileName = string.Empty;
            //                    string destFileExtension = string.Empty;
            //                    foreach (string pathFileName in filesList)
            //                    {
            //                        LoggerManager.GetInstance().Write(string.Format("pathFileName = {0}", pathFileName), LoggerLevel.Information, LoggerTypes.TextFile);

            //                        //estraggo il fileName dal nome completo
            //                        fileName = Path.GetFileName(pathFileName);

            //                        //costruisco il nome del file di destinazione
            //                        destFileName = destDirPath + "\\" + fileName;
            //                        LoggerManager.GetInstance().Write(string.Format("file di destinazione: {0}", destFileName), LoggerLevel.Information, LoggerTypes.TextFile);

            //                        //Se il nome del file di destinazione esiste lo cambio.
            //                        if (File.Exists(destFileName))
            //                        {
            //                            //Estraggo l'estensione che puo' essere doppia
            //                            destFileExtension = fileName.Substring(fileName.IndexOf('.'));
            //                            LoggerManager.GetInstance().Write(string.Format("destFileExtension: {0}", destFileExtension), LoggerLevel.Information, LoggerTypes.TextFile);

            //                            //tolgo l'estensione
            //                            destFileName = destFileName.Substring(0, destFileName.Length - destFileExtension.Length);

            //                            //mettoil timestamp prima della estensione
            //                            //destFileName = destFileName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + destFileExtension;
            //                            destFileName = destFileName + SEPARATORE_TIMESTAMP + DateTime.Now.ToString("yyyyMMdd_HHmmss") + destFileExtension;

            //                            //Se il file continua ad esistere aggiungo un _0
            //                            while (File.Exists(destFileName))
            //                            {
            //                                destFileName = destFileName.Substring(0, destFileName.Length - destFileExtension.Length);
            //                                destFileName = destFileName + "_0" + destFileExtension;
            //                            }
            //                        }

            //                        //Una volta che eventualmente ho cambiato il nome sposto il file.
            //                        if (File.Exists(pathFileName))
            //                        {
            //                            bool canMove = false;
            //                            try
            //                            {
            //                                using (FileStream inputStream = File.Open(pathFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
            //                                {
            //                                    canMove = true;
            //                                }
            //                            }
            //                            catch (IOException)
            //                            {
            //                                //LoggerManager.GetInstance().Write("FileUploadCompleted -> Error " + ex.Message, LoggerLevel.Error, LoggerType.TextFile, ex);
            //                                canMove = false;
            //                            }
            //                            if (canMove)
            //                            {
            //                                LoggerManager.GetInstance().Write(string.Format("posso spostare il file {0}", pathFileName), LoggerLevel.Information, LoggerTypes.TextFile);
            //                                File.Move(pathFileName, destFileName);
            //                            }
            //                            else
            //                            {
            //                                LoggerManager.GetInstance().Write(string.Format("non posso spostare il file {0} perchè è in uso ", pathFileName), LoggerLevel.Information, LoggerTypes.TextFile);
            //                            }
            //                        }
            //                        else
            //                        {
            //                            LoggerManager.GetInstance().Write(string.Format("volevo spostare il file {0} ma non c'è più", pathFileName), LoggerLevel.Information, LoggerTypes.TextFile);
            //                        }
            //                    }
            //                }
            //            }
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

            //string sResourceName;
            ////Ricerca tabella corrispondente alla versione firmware: funziona se non ci sono più dispositivi con firmware differenti ma con lo stesso nome!!!!
            //if (!string.IsNullOrEmpty(sVersioneFirmware))   //Non devo cercare tabelle di cui non conosco il nome
            //{
            //    //Ricerca come risorsa interna
            //    System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            //    //string sResourceName = string.Format("SACObjects.Communications.Protocols.CAT_{0}.xml", sVersioneFirmware);
            //    sResourceName = string.Format("PersistentStore.FileStore.ProtDlmsResources.CAT_{0}.xml", sVersioneFirmware);
            //    LoggerManager.GetInstance().Write(string.Format("ID {0} - Looking for embedded resource {1}", sLogHeader, sResourceName), LoggerLevel.Debug, LoggerType.TextFile);
            //    Stream fonte = assembly.GetManifestResourceStream(sResourceName);
            //    if (fonte != null)
            //        return fonte;
            //    //Ricerca come file esterno 
            //    if (sVersioneFirmware.IndexOfAny(Path.GetInvalidFileNameChars()) < 0)  //Non ci devono essere caratteri speciali nel nome del file (ad es '\' oppure':')
            //    {
            //        //1° tentativo di file esterno con nome firmware
            //        sResourceName = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_INBOX, string.Format("CAT_{0}.xml", sVersioneFirmware));
            //        LoggerManager.GetInstance().Write(string.Format("ID {0} - Looking for external file resource {1}", sLogHeader, sResourceName), LoggerLevel.Debug, LoggerType.TextFile);
            //        if (File.Exists(sResourceName))
            //            return new FileStream(sResourceName, FileMode.Open);
            //    }
            //}
            ////Ricerca tabella corrispondente all'ID del dispositivo
            ////2° tentativo di file esterno con nome ID //Introdotto questo secondo tentativo perchè a volte il file viene salvato col nome del PDR
            //sResourceName = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_INBOX, string.Format("CAT_{0}.xml", sLogHeader));
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - Looking for external file resource {1}", sLogHeader, sResourceName), LoggerLevel.Debug, LoggerType.TextFile);
            //if (File.Exists(sResourceName))
            //    return new FileStream(sResourceName, FileMode.Open);
            //LoggerManager.GetInstance().Write(string.Format("ID {0} - No CAT available", sLogHeader), LoggerLevel.Debug, LoggerType.TextFile);
            //return null;
        }
        private static Stream GetEmbeddedCAT(string sLogHeader, string sVersioneFirmware)
        {
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            string sResourceName = string.Format("PersistentStore.FileStore.ProtDlmsResources.CAT_{0}.xml", sVersioneFirmware);
            LoggerManager.GetInstance().Write(string.Format("ID {0} - Looking for embedded resource {1}", sLogHeader, sResourceName), LoggerLevel.Debug, LoggerTypes.TextFile);
            return assembly.GetManifestResourceStream(sResourceName);
        }
        private static Stream GetFileCAT(string sLogHeader, string sName)
        {
            if (sName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)  //Non ci devono essere caratteri speciali nel nome del file (ad es '\' oppure':')
                return null;
            string sResourceName = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_INBOX, string.Format("CAT_{0}.xml", sName));
            LoggerManager.GetInstance().Write(string.Format("ID {0} - Looking for external file resource {1}", sLogHeader, sResourceName), LoggerLevel.Debug, LoggerTypes.TextFile);
            if (File.Exists(sResourceName))
                return new FileStream(sResourceName, FileMode.Open);
            return null;
        }

        public static Stream CAT_OutputStream(string sLogHeader, string sResourceName)
        {
            string sFileName = BuildCompleteFilePath(KEY_PDRSTOREFOLDER, SUBFOLDER_INBOX, string.Format("CAT_{0}.xml", sResourceName));
            LoggerManager.GetInstance().Write(string.Format("ID {0} - Prepare external file resource {1}", sLogHeader, sFileName), LoggerLevel.Debug, LoggerTypes.TextFile);
            return GenerateUniqueFileStreamFrom(sFileName);
        }

        #endregion
    }
}
