using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Tsm.TShield;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Strategies
{
    public class EnigmaDkSocketRxStrategy : EnigmaSocketRxStrategy
    {

        public EnigmaDkSocketRxStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            deviceZoneCode = TimeZoneHelper.Zone.UTC; //Solo per il Drone
            BaseDataMan = null;
            enigmaDataManager = new EnigmaDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            deviceType = EnigmaDeviceType.DK;
        }

        protected override ClockHandler CreateClockHandler()
        {
            return new ClockHandlerEnigmaDk(this);
        }

        protected override CommandsFromMDM<EnigmaCmdData> CreateCommandDecoder()
        {
            return new DKCommandsFromMDM(this);
        }

        #region Richiesta missioni

        public override bool ReadMissionsOnCmd(IStrategyResult sr, DateTime dtStart, DateTime dtEnd, MissionType missionType)
        {
            if (!ReadMissionsStatus(sr, missionType))
                return false;

            return (AskForMissionsLogs(sr, dtStart, dtEnd, missionType));
        }

        /// <summary>
        /// Legge lo stato delle missioni
        /// </summary>
        /// <returns></returns>
        private bool ReadMissionsStatus(IStrategyResult sr, MissionType missionType)
        {
            List<EnigmaStructID> structures = StructureToAsk(sr, missionType);
            foreach (EnigmaStructID structId in structures)
            {
                LoggerManager.Info("ID {0} - Searching active missions: asking for structure: {1} -- 0x{2:x2}", anagrafica.IDTLT, structId, (byte)structId);
                if (!AskForEnigmaStruct(structId, sr))
                {
                    return false;
                }
            }
            return true;
        }


        /// <summary>
        ///  Genera una lista di StructureID da chiedere per conoscere tutte le missioni in corso o terminate
        /// </summary>
        /// <param name="sr"></param>
        /// <returns></returns>
        private List<EnigmaStructID> ConfigStructsToAsk(IStrategyResult sr)
        {
            List<EnigmaStructID> structures = StructureToAsk(sr, MissionType.Continuous); //Basta uno dei due tra statistico o continuo
            structures.AddRange(StructureToAsk(sr, MissionType.ExternalOff));
            return structures;
        }

        /// <summary>
        ///  Genera una lista di StructureID da chiedere per conoscere tutte le missioni in corso o terminate
        /// </summary>
        /// <param name="sr"></param>
        /// <returns></returns>
        private List<EnigmaStructID> StructureToAsk(IStrategyResult sr, MissionType missionType)
        {
            List<EnigmaStructID> structures = new List<EnigmaStructID>();
            if (missionType == MissionType.Statistic)
                structures = new List<EnigmaStructID>() { EnigmaStructID.MissionsLogEStatGroup1, EnigmaStructID.MissionsLogEStatGroup2, EnigmaStructID.MissionsLogEStatGroup3, EnigmaStructID.MissionsLogEContGroup1, EnigmaStructID.MissionsLogEContGroup2, EnigmaStructID.MissionsLogEContGroup3 };

            if (missionType == MissionType.Continuous)
                structures = new List<EnigmaStructID>() { EnigmaStructID.MissionsLogEStatGroup1, EnigmaStructID.MissionsLogEStatGroup2, EnigmaStructID.MissionsLogEStatGroup3, EnigmaStructID.MissionsLogEContGroup1, EnigmaStructID.MissionsLogEContGroup2, EnigmaStructID.MissionsLogEContGroup3 };

            if (missionType == MissionType.ExternalOff)
                structures = new List<EnigmaStructID>() { EnigmaStructID.MissionOffParameters };
            return structures;
        }


        /// <summary>
        /// Richiede i log continui o statistici. Valido solo per il Drone.
        /// </summary>
        /// <param name="requestMode"> Modalità di richiesta dei log: unico valore accettabile è '0' che indica la richiesta per data</param>
        /// <param name="channel"> Numero di canale di cui si stanno richiedendo i log</param>
        /// <param name="startDate"> Data di inizio della finestra temporale di richiesta dei log</param>
        /// <param name="endDate"> Data di fine della finestra temporale di richiesta dei log</param>
        /// <param name="sr"> StrategyResult da cui leggere la configurazione delle missioni e su cui salvare i risultati</param>
        /// <returns></returns>
        private bool AskForExtendedLogs(byte requestMode, byte channel, DateTime startDate, DateTime endDate, IStrategyResult sr)
        {
            return protocol.AskForExtendedLog(requestMode, channel, startDate, endDate, sr);
        }


        ///// <summary>
        ///// Richiede i log continui o statistici. Valido solo per il Drone.
        ///// </summary>
        ///// <param name="requestMode"> Modalità di richiesta dei log: unico valore accetabile è '0' che indica la richiesta per data</param>
        ///// <param name="channel"> Numero di canale di cui si stanno richiedendo i log</param>
        ///// <param name="startDate"> Data di inizio della finestra temporale di richiesta dei log</param>
        ///// <param name="endDate"> Data di fine della finestra temporale di richiesta dei log</param>
        ///// <param name="sr"> StrategyResult da cui leggere la configurazione delle missioni e su cui salvare i risultati</param>
        ///// <param name="missionStart"> Data di inizio della missione di cui si stanno richiedendo i log. Serve per popolare la CTC</param>
        ///// <param name="missionEnd"> Data di fine della missione di cui si stanno richiedendo i log. Serve per popolare la CTC</param>
        ///// <returns></returns>
        //private bool askForExtendedLogs(byte requestMode, byte channel, DateTime startDate, DateTime endDate, StrategyResult sr, DateTime missionStart, DateTime missionEnd)
        //{
        //    return protocol.askForExtendedLog(requestMode, channel, startDate, endDate, sr, missionStart, missionEnd);
        //}


        //Usato per la richiesta su comando
        public override bool AskForMissionsLogs(IStrategyResult sr, DateTime dtStart, DateTime dtEnd, MissionType missionType)
        {
            //Lettura log continui
            if ((missionType == MissionType.Continuous) || (missionType == MissionType.Statistic))
            {
                foreach (MissionConfiguration mc in (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).Missions)
                {
                    if (mc.Enable == MissionEnable.Enabled)
                    {
                        if (mc.MissionType == missionType)
                        {
                            //Qui potrei verificare il risultato della chiamata e restituire false, ma bloccherei la lettura dei canali successivi
                            if (!AskForExtendedLogs(0, mc.channelNumber, dtStart, dtEnd, sr))
                            {
                                //return false;
                            }
                        }
                    }
                }
            }

            //Lettura log della missione di off
            if (missionType == MissionType.ExternalOff)
            {
                MissionOffConfiguration moc = (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionOFFConfig;
                if (moc.Enable == MissionEnable.Enabled)
                {
                    //Qui potrei verificare il risultato della chiamata e restituire false, ma bloccherei la lettura dei canali successivi
                    if (!AskForExtendedLogs(0, 11, dtStart, dtEnd, sr))
                    {
                        //return false;
                    }
                }
            }
            return true;
        }

        #endregion

        #region Aggiornamento firmware

        /*
        int segmLength = 1024;

        private void FirmwareDownloadProcedure(FirmwareCmdDataStruct fdd, StrategyResult sr)
        {
            //Richiedo lo stato del download per vedere se ci sono eventuali altri download in corso.
            EnigmaStructure es = EnigmaStructure.createEnigmaStructure(EnigmaStructID.FirmwareUploadStatus, deviceType);
            if (!execUploadFirmwareAction(es, sr)) //Nella documentazione (pag 37) si dice che le procedure di upload devono essere fatte usando la  funzione 0x50
            {
                fdd.Esito = StatoComando.Ko;
                return;
            }

            //Calcolo il numero totale della pagine.
            int fileSize = (int)FirmwareCache.GetSize(fdd.firmwareFileName);
            if (fileSize <= 0)
            {
                LoggerManager.Warn("ID - Firmware file not found {0}", anagrafica.IDTLT, fdd.firmwareFileName);
                fdd.Esito = StatoComando.Ko;
                return;
            }

            int numberOfSegments = fileSize / segmLength;
            if (fileSize % segmLength > 0)
                numberOfSegments++;
            LoggerManager.Debug("ID {0} - fileSize = {1}, segmLength = {2}, numberOfSegments = {3}", anagrafica.IDTLT, fileSize, segmLength, numberOfSegments);


            if ((((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.DownloadRunning) &&
                (((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage == numberOfSegments + 1) &&
                (((EnigmaExtraInfo)sr.InternalInfo).newFirmwareVersion == fdd.firmwareVersion)) //Questo confronto non dovrebbe essere fatto sulle stringhe
            {
                //sto tentando di fare l'aggiornamento firmware con un firmware in cui il download è già arrivato in fondo in una precedente sessione.
            }



            fdd.Esito = StatoComando.InProgress;
            //Verifico di essere in condizione di poter iniziare un nuovo download
            if (canStartNewDownload(sr))
            {
                //Inizializzo il nuovo download
                //Calcolo e raccolgo tutti i parametri necessari al nuovo download

                //Creo la struttura e ne valorizzo i campi.
                FirmwareUploadStartStructDK fus = (FirmwareUploadStartStructDK)EnigmaStructure.createEnigmaStructure(EnigmaStructID.FirmwareUploadStart, deviceType);
                fus.newFirmwareVersion = fdd.firmwareVersion;
                fus.activationDate = fdd.activationDate;
                fus.numbOfPages = (ushort)numberOfSegments;
                fus.firmwareMAC = fdd.firmwareMac;
                if (!execUploadFirmwareAction(fus, sr))
                {
                    fdd.Esito = StatoComando.Ko;
                    return;
                }
            }


            //Sulla base dello stato del download vedere se posso inviare i segmenti o se devo dichiarare che il comando 
            // è fallito o già eseguito.
            //if ((((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage == numberOfSegments + 1) && (((EnigmaExtraInfo)sr.InternalInfo).newFirmwareVersion == fdd.firmwareVersion))
            //{
            //}



            //Inizio ad inviare i segmenti
            if (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.DownloadRunning)
            {
                if (!firstMissingPageCheck(((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage, numberOfSegments))
                {
                    fdd.Esito = StatoComando.Ko;
                    return;
                }

                byte[] readChunk;
                //Il download è inizializzato o c'era già un download in corso leggo quale è il primo segmento mancante.
                //Nel caso di di nuovo download dovrebbe essere 1. Continuo da lì.
                if ((((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage == 0) || (((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage > numberOfSegments))
                {
                    ((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage = 1;
                }

                ushort currentPage = (ushort)(((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage - 1);   
                while (currentPage < numberOfSegments) //Metto anche una condizione sullo stato del dowload?
                {
                    long position = currentPage * segmLength;
                    int segmRead = FirmwareCache.Read(fdd.firmwareFileName, (uint)position, (uint)segmLength, out readChunk);
                    if (segmRead != 0)
                    {
                        LoggerManager.Warn("ID {0} - Failure in reading firmware file", anagrafica.IDTLT);
                        //break;
                        fdd.Esito = StatoComando.Ko;
                        return;
                    }

                    //Invio il segmento
                    FirmwareUploadPageStructDK fup = (FirmwareUploadPageStructDK)EnigmaStructure.createEnigmaStructure(EnigmaStructID.FirmwareUploadPage, deviceType);
                    fup.pageNumber = (ushort)(currentPage + 1);
                    Array.Copy(readChunk, fup.page, readChunk.Length);
                    if (!execUploadFirmwareAction(fup, sr))
                    {
                        fdd.Esito = StatoComando.Ko;
                        return;
                    }


                    //Aggiorno currentPage
                    //currentPage = (ushort)(((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage - 1);
                    currentPage++;
                    LoggerManager.Debug("ID {0} - currentPage = {1}, firtMissingPage = {2}", anagrafica.IDTLT, currentPage, (((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage));
                    if(currentPage != (ushort)(((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage - 1))
                    {
                        LoggerManager.Debug("ID {0} - page mismatch currentPage = {1}, firtMissingPage = {2}", anagrafica.IDTLT, currentPage, (((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage - 1));
                        fdd.Esito = StatoComando.Ko;
                        return;
                    }
                }
                fdd.Esito = StatoComando.Ok;
            }
        }


        private bool firstMissingPageCheck(ushort firtMissingPage, int numberOfSegments)
        {
            if ((firtMissingPage == 0) || (firtMissingPage > numberOfSegments))
            {
                LoggerManager.Warn("ID {0} - invalid value {1} for first missing page", anagrafica.IDTLT, firtMissingPage);
                return false;
            }
            return true;
        }

        private bool canStartNewDownload(StrategyResult sr)
        {
            //if ((((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.DownloadRunning) &&
            //    (((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage == numberOfSegments + 1) &&
            //    (((EnigmaExtraInfo)sr.InternalInfo).newFirmwareVersion == firmwareVersion)) //Questo confronto non dovrebbe essere fatto sulle stringhe
            //{
            //    //sto tentando di fare l'aggiornamento firmware con un firmware in cui il download è già arrivato in fondo in una precedente sessione.
            //    return false;
            //}

            return (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.NoDownload) ||
                (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationEnded) ||
                (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationFailed) ||
                (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.MacCheckFailed) ||
                (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.MacCheckOk) ||
                (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.OldFirmwareRestore);

            //return !((((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.DownloadEnded) ||
            //    (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.DownloadRunning) ||
            //    (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationStarted) ||
            //    (((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.MacCheckRunning));
        }
        */
        #endregion


        protected override StatoComando ExecuteProcedureCommand(EnigmaCmdData commandData, IStrategyResult sr)
        {
            if (!commandData.ProcedureCommand)
            {
                LoggerManager.Error("Invalid procedure command");
                return StatoComando.Ko;
            }

            StatoComando esito = StatoComando.Ok;
            switch (commandData.MdmCommand)
            {
                case MdmCommand.Firmware:
                    FirmwareCmdDataStruct fdd = (FirmwareCmdDataStruct)commandData.ProcedureData;
                    EnigmaDKFirmwareDownloader fd = new EnigmaDKFirmwareDownloader(this, sr, fdd, availableCommands.FirmwareCache);
                    fd.FirmwareDownloadProcedure();
                    esito = fdd.Esito;
                    break;

                default:
                    return base.ExecuteProcedureCommand(commandData, sr);
            }

            return esito;
        }

        public bool AesCmacCalculate(string firmwareFileName, out byte[] MAC)
        {
            int fileSize = (int)availableCommands.FirmwareCache.GetSize(firmwareFileName);

            int readResult = availableCommands.FirmwareCache.Read(firmwareFileName, 0, (uint)fileSize, out byte[] fileBytes);
            if (readResult != 0)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareFileName} [error code {readResult}] Transfer aborted");
                MAC = new byte[16];
                return false;
            }

            //Attenzione!!! Quando l'anagrafica conterrà le giuste chiavi per il Drone dovrò usare la 
            //chiave di anagrafica e non quella di default
            byte[] key = Encoding.ASCII.GetBytes("TECNOSYSTEMGROUP");
            //if (!string.IsNullOrEmpty(anagrafica.Profiles[0].KEY_MANAGEMENT))
            //{
            //    key = StringByteHelper.StringToByteArray(anagrafica.Profiles[0].KEY_MANAGEMENT);
            //}

            if (fileBytes.Length % 1024 == 0)
            {
                MAC = AES_CMAC.Calcola(key, fileBytes);
                return true;
            }
            else
            {
                int newLen = ((fileBytes.Length / 1024) + 1) * 1024;
                byte[] message = new byte[newLen];
                Array.Copy(fileBytes, message, fileBytes.Length);
                MAC = AES_CMAC.Calcola(key, message);
                return true;
            }
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                            C O M M A N D S    D R O N E                                            ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    //public class DKCommandsFromMDM : CommandsFromMDM<EnigmaCmdData>
    public class DKCommandsFromMDM : NXTCommandsFromMDM
    {
        //public DKCommandsFromMDM()
        //{
        //    deviceType = EnigmaDeviceType.DK;
        //}

        //private Enigma_Socket_Rx_Strategy activeStrategy;
        public DKCommandsFromMDM(EnigmaSocketRxStrategy activeStrategy) : base(activeStrategy)
        {
            deviceType = EnigmaDeviceType.DK;
        }

        protected override List<EnigmaCmdData> Encode(MdmCommand CommandCode, string value)
        {
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.PC_OFF:
                        //Il comando permette di configurare le impostazioni parametri missione OFF su tubo
                        return CommandMissionOff(sValues);

                    case MdmCommand.FRMW:
                    case MdmCommand.Firmware:
                    case MdmCommand.Download:
                        return CommandFirmware(sValues);

                    case MdmCommand.DownloadReset:
                        return CommandFirmwareReset(sValues);

                    default:
                        return base.Encode(CommandCode, value);
                }
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = $"Exception parsing command '{CommandCode}': {ex}";
                return null;
            }
        }


        //Numero di telefono della SIM 0  (+391122334455)

        //PIN 1  (1234)

        //4 codici di ROAMING di 5 bytes ciascuno 2-3-4-5    (12345;56789;23456;67890)

        //numero massimo di accensioni del mondem in una giornata 6  (100)
        //Numero massimo di minuti di accensione modem 7             (300)

        //strategia di aggancio (da 1 a 5) 8                          (3)  

        //strategia di accensione (da 0 a 31) 9                       (1)
        //Minuti di ritardo: (Max 1439) 10                         (1200) 
        //Numero tentativi GPRS primario (max 15) 11                  (3)
        //Numero tentativi GPRS backup  (max 15)  12                  (3)
        //Numero tentativi GSM dati  (max 15)     13                  (2)
        //Numero tentativi GSM backup  (max 15)   14                  (2)
        //Numero tentativi SMS principale  (max 15) 15                (4)

        //Da qui in poi vengono ignorati

        //Weekly windows 1 byte  16                                 (127) 
        //Ora acensione modem                                        (12) 
        //Minuto acensione modem                                     (30) 
        //Numero tentativi GPRS primario (max 15) 11                  (4)
        //Numero tentativi GPRS backup  (max 15)  12                  (5)
        //Numero tentativi GSM dati  (max 15)     13                  (6)
        //Numero tentativi GSM backup  (max 15)   14                  (7)
        //Numero tentativi SMS principale  (max 15) 15                (8)

        //Esempio: 
        //"+391122334455;1234;12345;56789;23456;67890;100;300;3;1;1200;3;3;2;2;4;127;12;30;4;5;6;7;8"        
        public override List<EnigmaCmdData> CommandModemConfig(string[] values)
        {
            bool emptyCommand = true;
            if (!ConfigParamsCheck(values, 24))
                return null;

            //Mi piacerebbe fare prima tutte le verifiche di validità e poi riempire la struttura, ma 
            //nel caso dei numeri la verifica della validità equivale al parsing della stringa, perciò 
            //Mano a mano che verifico la validità riempio anche i campi della struttura.

            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.ConfigModemStart;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

            int index = 0;
            //Numero di telefono della SIM (index = 0)
            //Se è vuoto lo salto, ma se non è vuoto prima di inserirlo devo verificare la validità.
            //Se non è valido blocco tutto il comando
            if (!string.IsNullOrEmpty(values[index]))
            {
                if ((SimDataHelper.IsAValidTelNumber(values[index])))
                {
                    ((ModemConfigurationStructureDk)cmdData.StructToSend).QSimPhoneNumber.Value = Encoding.ASCII.GetBytes(values[index]);
                    ((ModemConfigurationStructureDk)cmdData.StructToSend).QSimPhoneNumber.Q = TShieldFieldQualifier.Update;
                    emptyCommand = false;
                }
                else
                {
                    ErrorMessage = $"Invalid telephone number {values[index]}";
                    return null;
                }
            }
            index++;


            //PIN SIM (index = 1)
            //Se è vuoto lo salto, ma se non è vuoto prima di inserirlo devo verificare la validità.
            //Se non è valido blocco tutto il comando
            if (!string.IsNullOrEmpty(values[index]))
            {
                if (SimDataHelper.IsAValidPIN(values[index]))
                {
                    ((ModemConfigurationStructureDk)cmdData.StructToSend).QSimPin.Value = Encoding.ASCII.GetBytes(values[index]);
                    ((ModemConfigurationStructureDk)cmdData.StructToSend).QSimPin.Q = TShieldFieldQualifier.Update;
                    emptyCommand = false;
                }
                else
                {
                    ErrorMessage = $"Invalid PIN {values[index]}";
                    return null;
                }
            }
            index++;

            //I codici di roaming non sono utilizzati dal Drone, non metto niente ed incremento l'indice
            index = index + 4;
            ////Codici di roaming: non utilizzati nel Drone (indici 2, 3, 4, 5)
            ////Ammetto che uno o più codici di roming non ci siano. Possono mancare anche tutti.
            //string[] roamingCodesValues = new string[4];
            //Array.Copy(values, index, roamingCodesValues, 0, roamingCodesValues.Length);
            //index = index + roamingCodesValues.Length;
            //byte[] tmpBa;
            ////Se non è presente nemmeno un codice di roaming non aggiorno il blocco
            //if (!roamingCodesValues.All(par => string.IsNullOrEmpty(par)))
            //{
            //    tmpBa = roamingCodesToByteArray(values, ref index);
            //    if (tmpBa == null)
            //        return null;

            //    ((ModemConfigurationStructureDK)cmdData.structToSend).QTelephoneOperatorsRoamingCodes.Value = tmpBa;
            //    ((ModemConfigurationStructureDK)cmdData.structToSend).QTelephoneOperatorsRoamingCodes.Q = .FieldQualifier.Update;
            //}

            //Codici di blocco del modem
            string[] blockCodesValues = new string[2];
            Array.Copy(values, index, blockCodesValues, 0, blockCodesValues.Length);
            index = index + blockCodesValues.Length;
            byte[] tmpBa;
            if (!blockCodesValues.All(par => string.IsNullOrEmpty(par)))
            {
                tmpBa = BlockCodesToByteArray(blockCodesValues);
                if (tmpBa == null)
                    return null;

                ((ModemConfigurationStructureDk)cmdData.StructToSend).QBlockCodes.Value = tmpBa;
                ((ModemConfigurationStructureDk)cmdData.StructToSend).QBlockCodes.Q = TShieldFieldQualifier.Update;
                emptyCommand = false;
            }

            //La strategia di aggancio non è usata dal Drone. Quindi non metto niente Devo solo aumentare l'index
            index++;
            //if (!string.IsNullOrEmpty(values[index]))
            //{
            //    Func<byte, bool> errorCondition = b => b > 5;
            //    byte? tmpByte = stringToByteWithCheck(values, ref index, "Invalid value {0} for hung up strategy", errorCondition);
            //    if (tmpByte == null)
            //        return null;

            //    ((ModemConfigurationStructureNXT)cmdData.structToSend).QGsmNetworkCouplingStrategy.Value = (byte)tmpByte;
            //    ((ModemConfigurationStructureNXT)cmdData.structToSend).QGsmNetworkCouplingStrategy.Q = .FieldQualifier.Update;
            //}
            //else
            //{
            //    index++;
            //}

            //Strategia di accensione (index 9)
            string[] powerOnStrategyValues = new string[7];
            Array.Copy(values, index, powerOnStrategyValues, 0, powerOnStrategyValues.Length);
            index = index + powerOnStrategyValues.Length;
            if (!powerOnStrategyValues.All(par => string.IsNullOrEmpty(par)))
            {
                tmpBa = PowerOnStrategyToByteArray(powerOnStrategyValues);
                if (tmpBa == null)
                    return null;

                ((ModemConfigurationStructureDk)cmdData.StructToSend).QPowerOnStrategyAtEndOfMetrologicalDay.Value = tmpBa;
                ((ModemConfigurationStructureDk)cmdData.StructToSend).QPowerOnStrategyAtEndOfMetrologicalDay.Q = TShieldFieldQualifier.Update;
                emptyCommand = false;
            }

            if (emptyCommand)
            {
                ErrorMessage = string.Format("No parameters to configure");
                return null;
            }

            retVal.Add(cmdData);
            return retVal;
        }


        public virtual List<EnigmaCmdData> CommandMissionOff(string[] values)
        {
            // Esempio di stringa:
            //"1;201709081230;201711081230;100;3;2;10"

            // 1                Abilitazione   1 = missione abilitata
            // 201709081230     Data attivazione missione in formato yyyyMMddhhmm
            // 201711081230     Data fine missione in formato yyyyMMddhhmm
            // 100              Ritardo prima lettura (da 1 a 1000)  (T_Delay)
            // 3                Enumerativo che esprime il tempo tra un campione ed il successivo  (da 0 a 8 compresi) (T_Mem)
            // 2                Periodo di acquisizione espresso in decimi di secondo valori ammessi da 1 a 10.  (OFF_PERID)
            // 10               Numero di campioni da leggere nel tempo di acquisizione, massimo 120 con il seguente vincolo: (N_Campioni – 1) * T_Mem + T_Delay < OFF_PERIOD * 100. 


            if (values.Length != 7)
            {
                ErrorMessage = $"Wrong number of parameters: {values.Length} instead of 7";
                return null;
            }

            for (int i = 0; i < 7; i++)
            {
                if (values[i] == "")
                {
                    ErrorMessage = $"Parameter {i} is empty";
                    return null;
                }
            }


            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData();
            cmdData.StructType = EnigmaStructID.MissionOffParameters;
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

            byte MissionEnable;
            if (!CheckMissionEnable(values[0], out MissionEnable))
                return null;
            ((ConfigMissionOffStruct)cmdData.StructToSend).SetValue(EnigmaObject.MissionOFFEnabling, 0, MissionEnable);

            DateTime dt;
            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            uint? tmpUi = StringToNumbOfSecondsRemoteToDevice(values[1], out dt, string.Empty, false);
            if (tmpUi == null)
                return null;
            uint MissionOFFActivationDateTime = (uint)tmpUi;
            //uint MissionOFFActivationDateTime;
            //if (!CheckDateTime(values[1], out MissionOFFActivationDateTime))
            //    return null;
            ((ConfigMissionOffStruct)cmdData.StructToSend).SetValue(EnigmaObject.MissionOFFActivationDateTime, 0, MissionOFFActivationDateTime);

            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            tmpUi = StringToNumbOfSecondsRemoteToDevice(values[2], out dt, string.Empty, false);
            if (tmpUi == null)
                return null;
            uint MissionOFFEndDateTime = (uint)tmpUi;
            //uint MissionOFFEndDateTime;
            //if (!CheckDateTime(values[2], out MissionOFFEndDateTime))
            //    return null;
            ((ConfigMissionOffStruct)cmdData.StructToSend).SetValue(EnigmaObject.MissionOFFEndDateTime, 0, MissionOFFEndDateTime);

            ushort MissionOFFReadingDelay; //T_Delay
            if (!CheckDelay(values[3], out MissionOFFReadingDelay))
                return null;
            ((ConfigMissionOffStruct)cmdData.StructToSend).SetValue(EnigmaObject.MissionOFFReadingDelay, 0, MissionOFFReadingDelay);

            ushort MissionOFFSamplingTime; //T_Mem
            if (!CheckSamplingTime(values[4], out MissionOFFSamplingTime))
                return null;
            ((ConfigMissionOffStruct)cmdData.StructToSend).SetValue(EnigmaObject.MissionOFFSamplingTime, 0, MissionOFFSamplingTime);

            byte MissionOFFPeriod; //OFF_PERIOD
            if (!CheckSOFFPeriod(values[5], out MissionOFFPeriod))
                return null;
            ((ConfigMissionOffStruct)cmdData.StructToSend).SetValue(EnigmaObject.MissionOFFPeriod, 0, MissionOFFPeriod);

            byte MissionOFFNumberOfSamples; // Da ricontrollare
            if (!CheckSOFFNumberOfSamples(values[6], out MissionOFFNumberOfSamples, MissionOFFReadingDelay, MissionOFFSamplingTime, MissionOFFPeriod))
                return null;
            ((ConfigMissionOffStruct)cmdData.StructToSend).SetValue(EnigmaObject.MissionOFFNumberOfSamples, 0, MissionOFFNumberOfSamples);

            retVal.Add(cmdData);
            return retVal;
        }

        public virtual List<EnigmaCmdData> CommandFirmware(string[] values)
        {
            if (values.Length != 5)
            {
                ErrorMessage = "Wrong number of parameters: {values.Length} instead of 5";
                return null;
            }

            if (string.IsNullOrEmpty(values[0]))
            {
                ErrorMessage = "Missing file name";
                return null;
            }

            if (string.IsNullOrEmpty(values[2]))
            {
                ErrorMessage = "Missing firmware version";
                return null;
            }

            //Preparo la struttura contenente i dati del comando
            FirmwareCmdDataStruct fds = new FirmwareCmdDataStruct();
            fds.FirmwareFileName = values[0];
            fds.FirmwareVersion = values[2];

            //Il booleano acceptMACInCommand serve per passare velocemente da una gestione del campo Identify del comando in cui mi 
            //aspetto di ricevere il MAC del firmware, ad una gestione in cui ignoro qualunque valore venga messo nel comando ed il 
            //MAC me lo calcolo da solo.
            //Non definisco acceptMACInCommand ed ignoro il valore che mi arriva nel comando.
            //Di sicuro non contiene il MAC perchè l'operatore non lo conosce.
#if acceptMACInCommand
                if ((!string.IsNullOrEmpty(values[3])) && (values[3].Length != 32))
                {
                    ErrorMessage = string.Format("Invalid firmware MAC");
                    return null;
                }

                if (string.IsNullOrEmpty(values[3]))
                {
                    fds.firmwareMac = null;
                }
                else
                {
                    //Il MAC è presente nel comando del firmware
                    fds.firmwareMac = EnigmaHelper.StringToByteArray(values[3]);
                }
#else
            fds.FirmwareMac = null;
#endif

            if (string.IsNullOrEmpty(values[4]))
            {
                fds.ActivationDate = null;
            }
            else
            {
                try
                {
                    fds.ActivationDate = DateTime.ParseExact(values[4], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                catch
                {
                    ErrorMessage = "Invalid value for activation date";
                    return null;
                }
            }


            //Preparo la lista da restituire
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData
            {
                ProcedureCommand = true,
                MdmCommand = MdmCommand.Firmware,
                ProcedureData = fds
            };
            retVal.Add(cmdData);
            return retVal;
        }

        public virtual List<EnigmaCmdData> CommandFirmwareReset(string[] values)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData = new EnigmaCmdData
            {
                ProcedureCommand = false,
                MdmCommand = MdmCommand.DownloadReset,
                StructType = EnigmaStructID.FirmwareUploadReset
            };
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);
            retVal.Add(cmdData);
            return retVal;
        }

        #region Utilità per la gestione dei comandi

        #region Configurazione MISSIONOFF

        private bool CheckMissionEnable(string ME, out byte MissionEnable)
        {

            if (!byte.TryParse(ME, out MissionEnable))
            {
                ErrorMessage = $"Invalid Mission Enable: {ME}";
                return false;
            }
            if ((MissionEnable != 0) && (MissionEnable != 1))
            {
                ErrorMessage = $"Invalid Mission Enable: {ME}";
                return false;
            }

            return true;
        }

        private bool CheckDateTime(string DT, out uint DataTime)
        {

            if (!uint.TryParse(DT, out DataTime))
            {
                ErrorMessage = $"Invalid Date: {DT}";
                return false;
            }
            return true;
        }

        private bool CheckDelay(string Delay, out ushort Del)
        {
            if (!ushort.TryParse(Delay, out Del))
            {
                ErrorMessage = $"Invalid MissionOFFReadingDelay: {Delay}";
                return false;
            }
            if (Del > 1000)
            {
                ErrorMessage = $"Invalid MissionOffReadingDelay: {Del}";
                return false;
            }

            return true;
        }

        private bool CheckSamplingTime(string Sample, out ushort Sam)
        {
            if (!ushort.TryParse(Sample, out Sam))
            {
                ErrorMessage = $"Invalid SamplingTime: {Sample}";
                return false;
            }
            if (Sam > 9)
            {
                ErrorMessage = $"Invalid SamplingTime: {Sample}";
                return false;
            }

            return true;
        }

        private bool CheckSOFFPeriod(string Period, out byte Per)
        {
            if (!byte.TryParse(Period, out Per))
            {
                ErrorMessage = $"Invalid OFFPeriod: {Period}";
                return false;
            }
            if ((Per == 0) || (Per > 11))
            {
                ErrorMessage = $"Invalid OFFPeriod: {Period}";
                return false;
            }

            return true;
        }

        private bool CheckSOFFNumberOfSamples(string NumberSample, out byte N_Campioni, ushort T_Delay, ushort T_Mem, byte OFF_PERIOD)
        {
            if (!byte.TryParse(NumberSample, out N_Campioni))
            {
                ErrorMessage = $"Invalid OFF Number Of Samples: {NumberSample}";
                return false;
            }

            double T_M = 1;
            switch (T_Mem)
            {
                case 0:
                    T_M = 200; //1000 / 5;
                    break;
                case 1:
                    T_M = 100; //1000 / 10;
                    break;
                case 2:
                    T_M = 50;  //1000 / 20;
                    break;
                case 3:
                    T_M = 25; //1000 / 40;
                    break;
                case 4:
                    T_M = 12.5; //1000 / 80;
                    break;
                case 5:
                    T_M = 6.25; //1000 / 160;
                    break;
                case 6:
                    T_M = 3.125; //1000 / 320;
                    break;
                case 7:
                    T_M = 1.5625; //1000 / 640;
                    break;
                case 8:
                    T_M = 1;
                    break;

            }
            if ((N_Campioni - 1) * T_M + T_Delay >= OFF_PERIOD * 100)
            {
                ErrorMessage = $"Invalid OFF Number Of Samples: {NumberSample}";
                return false;
            }

            return true;
        }


        #endregion

        #region Configurazione canali

        protected override bool GetChannelConfStruct(string[] values, out ChannelConfigStruct channelConfiguration)
        {
            int index = 0;
            channelConfiguration = new ChannelConfigStruct();
            channelConfiguration.deviceType = deviceType;

            //Il canale deve essere totalmente configurato quindi non può mancare nessun argomento.
            if (values.Any(s => string.IsNullOrEmpty(s)))
            {
                ErrorMessage = "Missing parameter";
                return false;
            }

            //00 - Valore di attivazione: 1 byte > 0 se attivo.
            if (!byte.TryParse(values[index], out channelConfiguration.activation))
            {
                ErrorMessage = $"Invalid value {values[index]} for activation";
                return false;
            }
            index++;


            //01 - Intervallo di campionamento: 2 bytes 
            ushort tmpUs;
            if (!ushort.TryParse(values[index], out tmpUs))
            {
                ErrorMessage = $"Invalid value {values[index]} for sampling rate";
                return false;
            }
            index++;
            channelConfiguration.samplingInterval = tmpUs;


            //02 - Millisecondi di attesa: 2 bytes
            Func<ushort, bool> usErrorCondition = us => ((us > 500) && (us != 0xFFFF));
            ushort? tmpUsN = StringToUshortWithCheck(values, ref index, "Invalid value {0} for milliseconds to wait", usErrorCondition);
            if (tmpUsN == null)
                return false;
            channelConfiguration.millisBeforeSampling = (ushort)tmpUsN;


            //03 - Enumerativo con frequenza di campionamento: 2 bytes (compreso tra 0 e 8)
            usErrorCondition = us => us > 8;
            tmpUsN = StringToUshortWithCheck(values, ref index, "Invalid value {0} for sampling rate", usErrorCondition);
            if (tmpUsN == null)
                return false;

            if (!(((ushort[])(Enum.GetValues(typeof(DkSamplingRate)))).ToList().Contains((ushort)tmpUsN)))
            {
                ErrorMessage = "Invalid value for sampling rate";
                return false;
            }
            channelConfiguration.dkSamplingRate = (DkSamplingRate)tmpUsN;


            //04 - Numero di campioni da mediare: 2 bytes (compreso tra 1 e 120) e 0xFFFF
            usErrorCondition = us => ((us < 1) || ((us > 120) && (us != 0xFFFF)));
            tmpUsN = StringToUshortWithCheck(values, ref index, "Invalid value {0} for number of samples to use in average value", usErrorCondition);
            if (tmpUsN == null)
                return false;
            channelConfiguration.samplesForAverage = (ushort)tmpUsN;


            //05 - Attivazione allarmi: 1 byte (valori 0,1,2)
            byte? tmpByteNull;
            Func<byte, bool> byteErrorCondition = b => b > 2;
            tmpByteNull = StringToByteWithCheck(values, ref index, "Invalid value {0} for alarm activation", byteErrorCondition);
            if (tmpByteNull == null)
                return false;

            if (!(((byte[])(Enum.GetValues(typeof(AlarmActivation)))).ToList().Contains((byte)tmpByteNull)))
            {
                ErrorMessage = "Invalid value for alarm activation";
                return false;
            }
            channelConfiguration.alarmActivation = (AlarmActivation)tmpByteNull;


            //06 - Numero di secondi fuori range: 2 bytes
            if (!ushort.TryParse(values[index], out tmpUs))
            {
                ErrorMessage = $"Invalid value {values[index]} number of seconds out of range";
                return false;
            }
            index++;
            channelConfiguration.alarmDelay = tmpUs;

            /*
            float tmpf;
            //07 - Soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.minThresholdValue = 0;
            channelConfiguration.minThresholdActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                if (!float.TryParse(values[index], out tmpf))
                {
                    ErrorMessage = string.Format("Invalid value {0} for minimum threshold", values[index]);
                    return false;
                }
                channelConfiguration.minThresholdValue = tmpf;
                channelConfiguration.minThresholdActivation = true;
            }
            index++;



            //08 - Isteresi soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.minThresholdHisteresys = 0;
            channelConfiguration.minThresholdHistActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                if (!float.TryParse(values[index], out tmpf))
                {
                    ErrorMessage = string.Format("Invalid value {0} for minimum threshold histeresys", values[index]);
                    return false;
                }
                channelConfiguration.minThresholdHisteresys = tmpf;
                channelConfiguration.minThresholdHistActivation = true;
            }
            index++;


            //09 - Portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.maxThresholdValue = 0;
            channelConfiguration.maxThresholdActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                if (!float.TryParse(values[index], out tmpf))
                {
                    ErrorMessage = string.Format("Invalid value {0} for maximum threshold", values[index]);
                    return false;
                }
                channelConfiguration.maxThresholdValue = tmpf;
                channelConfiguration.maxThresholdActivation = true;
            }
            index++;


            //10 - Isteresi portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.maxThresholdHisteresys = 0;
            channelConfiguration.maxThresholdHistActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                if (!float.TryParse(values[index], out tmpf))
                {
                    ErrorMessage = string.Format("Invalid value {0} for maximum threshold histeresys", values[index]);
                    return false;
                }
                channelConfiguration.maxThresholdHisteresys = tmpf;
                channelConfiguration.maxThresholdHistActivation = true;
            }
            index++;
            */

            float? tmpf;
            Func<float, bool> floatErrorCondition = f => ((f < -65504) || (f > 65504)); //range di applicabilità dei minifloat
            //07 - Soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.minThresholdValue = 0;
            channelConfiguration.minThresholdActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                tmpf = StringToFloatWithCheck(values, index, string.Format("Invalid value {0} for minimum threshold", values[index]), floatErrorCondition);
                if (tmpf == null)
                    return false;
                channelConfiguration.minThresholdValue = (float)tmpf;
                channelConfiguration.minThresholdActivation = true;
            }
            index++;

            //08 - Isteresi soglia minima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.minThresholdHisteresys = 0;
            channelConfiguration.minThresholdHistActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                tmpf = StringToFloatWithCheck(values, index, string.Format("Invalid value {0} for minimum threshold histeresys", values[index]), floatErrorCondition);
                if (tmpf == null)
                    return false;
                channelConfiguration.minThresholdHisteresys = (float)tmpf;
                channelConfiguration.minThresholdHistActivation = true;
            }
            index++;

            //09 - Portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.maxThresholdValue = 0;
            channelConfiguration.maxThresholdActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                tmpf = StringToFloatWithCheck(values, index, string.Format("Invalid value {0} for maximum threshold", values[index]), floatErrorCondition);
                if (tmpf == null)
                    return false;
                channelConfiguration.maxThresholdValue = (float)tmpf;
                channelConfiguration.maxThresholdActivation = true;
            }
            index++;

            //10 - Isteresi portata massima di attivazione: 2 bytes MINIFLOAT 0xFFFF disattivata 
            //Se è 0xFFFF immmetto questo valore, altrimento estraggo il valore in half precision 
            tmpUs = 0;
            ushort.TryParse(values[index], out tmpUs);
            channelConfiguration.maxThresholdHisteresys = 0;
            channelConfiguration.maxThresholdHistActivation = false;
            if (tmpUs != 0xFFFF)
            {
                values[index] = values[index].Replace('.', ',');
                tmpf = StringToFloatWithCheck(values, index, string.Format("Invalid value {0} for maximum threshold histeresys", values[index]), floatErrorCondition);
                if (tmpf == null)
                    return false;
                channelConfiguration.maxThresholdHisteresys = (float)tmpf;
                channelConfiguration.maxThresholdHistActivation = true;
            }
            index++;

            //11 - Numero di secondi di attesa allarme: 1 byte (compreso tra 1 e 240)
            byteErrorCondition = b => (b == 0) && (b > 240);
            tmpByteNull = StringToByteWithCheck(values, ref index, "Invalid value {0} for alarm delay", byteErrorCondition);
            if (tmpByteNull == null)
                return false;
            channelConfiguration.alarmDeletionDelay = (byte)tmpByteNull;

            return true;
        }


        protected override List<EnigmaCmdData> GetChanConfCmdDataList(byte[] channels, ChannelConfigStruct channelConfig)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData;
            for (int i = 0; i < channels.Length; i++)
            {
                cmdData = new EnigmaCmdData();
                cmdData.StructType = (EnigmaStructID)((byte)EnigmaStructID.ConfigChannel1 + channels[i] - 1);
                cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(cmdData.StructType, deviceType);

                ((ChannelsConfigurationStructureDk)cmdData.StructToSend).ChannelConfiguration = channelConfig;
                ((ChannelsConfigurationStructureDk)cmdData.StructToSend).ChannelConfiguration.qualifier = TShieldFieldQualifier.Update;

                retVal.Add(cmdData);
            }
            return retVal;
        }

        protected override ChannelConfigStruct GetChannelDisactiveStruct()
        {
            ChannelConfigStruct retVal = base.GetChannelDisactiveStruct();

            //retValqualifier;
            retVal.nxtSamplingRate = 0;
            retVal.dkSamplingRate = DkSamplingRate.SPS_5;

            return retVal;
        }

        protected override List<EnigmaCmdData> SingleFrameCmdDataList(List<EnigmaCmdData> cmdList)
        {
            List<EnigmaCmdData> retVal = new List<EnigmaCmdData>();
            EnigmaCmdData cmdData;
            cmdData = new EnigmaCmdData();
            cmdData.StructToSend = EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.ConfigReadingChannels, deviceType);
            int index = 0;
            foreach (EnigmaCmdData currCmdData in cmdList)
            {
                index = currCmdData.StructType - EnigmaStructID.ConfigChannel1;
                ((AllChannelsConfigurationStructureDk)cmdData.StructToSend).Channels[index].ChannelConfiguration = ((ChannelsConfigurationStructureDk)currCmdData.StructToSend).ChannelConfiguration;
            }
            retVal.Add(cmdData);
            return retVal;
        }

        #endregion

        #region Configurazione missioni


        protected override MissionsLogEStatConfChannel ParseValuesToStatConf(string[] values)
        {
            int index = 1; //il primo è già stato letto
            MissionsLogEStatConfChannel channelConf = new MissionsLogEStatConfChannel(deviceType);
            channelConf.qualifier = (byte)TShieldFieldQualifier.Update;

            //Attivazione canale
            Func<byte, bool> errorCondition = b => (b != 0) && (b != 1);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} channel enabling", errorCondition, false);
            if (tmpByte == null)
                return null;
            channelConf.logEnabled = (byte)tmpByte;

            //Time stamp di attivazione: (4 bytes) aaaaMMgghhmm oppure 999999999999
            string dateTimeString = values[index++];
            DateTime tmpDT;
            //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            uint? tmpUi = StringToNumbOfSecondsRemoteToDevice(dateTimeString, out tmpDT, "Invalid value {0} for Unix time", false);
            if (tmpUi == null)
                return null;
            channelConf.activationDateTime = (uint)tmpUi;

            //Ore per la riattivazione
            if (string.IsNullOrEmpty(values[index]))
            {
                tmpUi = 0xFFFFFFFF;
                index++;
            }
            else
            {
                tmpUi = StringToUint(values, ref index, "Invalid value {0} for reactivation hours", false);
            }
            if (tmpUi == null)
                return null;
            channelConf.reActivationHours = (uint)tmpUi;

            //Sampling minutes
            ushort? tmpUs = StringToUshort(values, ref index, "Invalid value {0} for sampling minutes", false);
            if (tmpUs == null)
                return null;
            channelConf.samplingMinutes = (ushort)tmpUs;

            //Time stamp di fine missione: (4 bytes) aaaaMMgghhmm oppure 999999999999
            dateTimeString = values[index++];
            tmpDT = DateTime.MinValue;
            //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            tmpUi = StringToNumbOfSecondsRemoteToDevice(dateTimeString, out tmpDT, "Invalid value {0} for Unix time", false);
            if (tmpUi == null)
                return null;
            channelConf.endRegistration = (uint)tmpUi;

            return channelConf;
        }

        protected override MissionsLogEContConfChannel ParseValuesToContConf(string[] values)
        {
            int index = 1; //il primo è già stato letto
            MissionsLogEContConfChannel channelConf = new MissionsLogEContConfChannel(deviceType);
            channelConf.qualifier = (byte)TShieldFieldQualifier.Update;

            //Attivazione canale
            Func<byte, bool> errorCondition = b => (b != 0) && (b != 1);
            byte? tmpByte = StringToByteWithCheck(values, ref index, "Invalid value {0} channel enabling", errorCondition, false);
            if (tmpByte == null)
                return null;
            channelConf.logEnabled = (byte)tmpByte;

            //Time stamp di attivazione: (4 bytes) aaaaMMgghhmm oppure 999999999999
            string dateTimeString = values[index++];
            DateTime tmpDT;
            //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            uint? tmpUi = StringToNumbOfSecondsRemoteToDevice(dateTimeString, out tmpDT, "Invalid value {0} for Unix time", false);
            if (tmpUi == null)
                return null;
            channelConf.activationDateTime = (uint)tmpUi;

            //Number of samples per page non arriva dalla interfaccia grafica e nel Drone non è usato. Lo metto a 0xFF
            channelConf.numberOfSamples = 0xFF;

            //Ora per la riattivazione
            if (string.IsNullOrEmpty(values[index]))
            {
                tmpUi = 0xFFFFFF;
                index++;
            }
            else
            {
                Func<uint, bool> uiErrorCondition = ui => (ui > 0xFFFFFF);
                tmpUi = StringToUintWithCheck(values, ref index, "Invalid value {0} for reactivation hours", uiErrorCondition, false);
            }
            if (tmpUi == null)
                return null;
            channelConf.reActivationHours = (uint)tmpUi;

            //Sampling minutes
            ushort? tmpUs = StringToUshort(values, ref index, "Invalid value {0} for sampling minutes", false);
            if (tmpUs == null)
                return null;
            channelConf.samplingSeconds = (ushort)tmpUs;

            //Time stamp di fine missione: (4 bytes) aaaaMMgghhmm oppure 999999999999
            dateTimeString = values[index++];
            tmpDT = DateTime.MinValue;
            //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
            //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
            //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
            //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
            //l'orario in ZipTime che è in orario remoto. 
            tmpUi = StringToNumbOfSecondsRemoteToDevice(dateTimeString, out tmpDT, "Invalid value {0} for Unix time", false);
            if (tmpUi == null)
                return null;
            channelConf.endRegistration = (uint)tmpUi;

            return channelConf;
        }

        #endregion

        #region metodi generici

        protected override uint? StringToNumbOfSecondsRemoteToDevice(string dtString, out DateTime dt, string errorMsg, bool emptyStringAccepted)
        {
            uint uiValue = 0;
            dt = DateTime.MinValue;

            if (!string.IsNullOrEmpty(dtString))
            {
                if (dtString.StartsWith("9999"))
                {
                    return 0xFFFFFFFF;
                }

                //Questo metodo viene chiamato solo nell'ambito della decodifica di una stringa di comando.
                //Il comando esprime la data in orario "Remoto" ossia nell'orario del luogo in cui si trova il dispositivo.
                //Quindi prima di inviare l'orario all'apparato devo fare la conversione da orario "remoto" a orario "device". 
                //Approfitto per ricordare che il Drone si aspetta l'orario in UnixTime, che è in UTC, mentre il NEXT si aspetta
                //l'orario in ZipTime che è in orario remoto.
                DateTime? tmpDt = StringToDateTimeRemoteToDevice(dtString);
                if (tmpDt.HasValue)
                {
                    dt = tmpDt.Value;
                }
                else
                {
                    ErrorMessage = string.Format(errorMsg, dtString);
                    return null;
                }

                //ATTENZIONE!! Nel NEXT non è uno UnixTime ma è uno ZipTime 
                return EpochLibrary.Unix.FromDateTime(dt);
            }
            else
            {
                if (!emptyStringAccepted)
                {
                    ErrorMessage = string.Format(errorMsg, dtString);
                    return null;
                }
            }
            return uiValue;
        }
        #endregion

        #endregion
    }


    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                              C L O C K    H A N D L E R S                                          ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class ClockHandlerEnigmaDk : ClockHandlerEnigma
    {
        public ClockHandlerEnigmaDk(EnigmaSocketRxStrategy ActiveStrategy) : base(ActiveStrategy) { }

        public override bool ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out ClockValue cv)
        {
            cv = null;
            IStrategyResult sr = currentStrategyResult == null ? SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.Drone) : currentStrategyResult;
            DateTime UtcTimeOfSend = DateTime.UtcNow;
            //Richiedo l'orario richiedendo la struttura 
            if (!(ActiveStrategy as EnigmaSocketRxStrategy).AskForEnigmaObject(EnigmaObject.DateTime, 0, sr))
            {
                TimeDifference = NetLag = TimeSpan.Zero;
                return false;
            }
            DateTime UtcTimeOfReceive = DateTime.UtcNow;
            //L'ora riportata nella struttura "Stato del dispositivo" (0x62) è in UTC per il drone e locale per NEXT

            LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} Received UTC clock: {sr.InternalInfo.clockValue.When}");
            TimeDifference = sr.InternalInfo.clockValue.When - UtcTimeOfReceive;

            NetLag = TimeSpan.FromTicks(Math.Min((UtcTimeOfReceive - UtcTimeOfSend).Ticks / 2, MAX_TICKS_FOR_LAG)); //Limito al massimo a 5 secondi la latenza introdotta dalla rete (non vorrei cattiva influenza dai retry)
            return true;
        }

        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} Try to set time...");

            ActionSincroClockStruct ascs = (ActionSincroClockStruct)EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.ActionSincroClock, ((EnigmaSocketRxStrategy)ActiveStrategy).deviceType);
            // Attenzione che l'orario deve essere UTC per DK e locale per NEXT

            DateTime SyncroDateTime = DateTime.UtcNow + NetLag;
            ascs.SetValue(EnigmaObject.CorrectYear, 0, (ushort)SyncroDateTime.Year);
            ascs.SetValue(EnigmaObject.CorrectMonth, 0, (byte)SyncroDateTime.Month);
            ascs.SetValue(EnigmaObject.CorrectDay, 0, (byte)SyncroDateTime.Day);
            ascs.SetValue(EnigmaObject.CorrectHour, 0, (byte)SyncroDateTime.Hour);
            ascs.SetValue(EnigmaObject.CorrectMinute, 0, (byte)SyncroDateTime.Minute);
            ascs.SetValue(EnigmaObject.CorrectSecond, 0, (byte)SyncroDateTime.Second);

            if ((ActiveStrategy as EnigmaSocketRxStrategy).ExecEnigmaAction(ascs))
            {
                LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} ... success! Clock: {SyncroDateTime}");
                return true;
            }

            return false;
        }
    }



    public class EnigmaDKFirmwareDownloader
    {
        private EnigmaDkSocketRxStrategy Strategy;
        private IStrategyResult sr;
        private FirmwareCmdDataStruct fdd;
        private const int SEGMENT_LENGTH = 1024;
        private int numberOfSegments;
        private IFirmwareCache FirmwareCache;

        public EnigmaDKFirmwareDownloader(EnigmaDkSocketRxStrategy strategy, IStrategyResult sr, FirmwareCmdDataStruct fdd, IFirmwareCache firmwareCache)
        {
            FirmwareCache = firmwareCache;
            Strategy = strategy;
            this.sr = sr;
            this.fdd = fdd;
        }

        public bool ExecUploadFirmwareAction(EnigmaStructure es, IStrategyResult sr)
        {
            return Strategy.ExecUploadFirmwareAction(es, sr);
        }

        FirmwareMachineStatus currentStatus = FirmwareMachineStatus.Idle;
        public void FirmwareDownloadProcedure()
        {
            currentStatus = FirmwareMachineStatus.Start;
            while (currentStatus != FirmwareMachineStatus.Exit)
                GoToNewStatus();
        }

        private void GoToNewStatus()
        {
            LoggerManager.Warn($"ID {sr.IDTLT} begin executing status {currentStatus}");
            switch (currentStatus)
            {
                case FirmwareMachineStatus.Start:
                    PerformStatus_Start();
                    break;

                case FirmwareMachineStatus.StatusRequested:
                    PerformStatus_StatusRequested();
                    break;

                case FirmwareMachineStatus.DownloadInitialized:
                    PerformStatus_DownloadInitialized();
                    break;

                case FirmwareMachineStatus.AllPagesDownloaded:
                    PerformStatus_AllPagesDownloaded();
                    break;

                case FirmwareMachineStatus.MackCheckOk:
                    PerformStatus_MackCheckOk();
                    break;

            }
        }

        private void PerformStatus_Start()
        {
            //Richiedo lo stato del download per vedere se ci sono eventuali altri download in corso.
            EnigmaStructure es = EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.FirmwareUploadStatus, Strategy.deviceType);
            if (!ExecUploadFirmwareAction(es, sr)) //Nella documentazione (pag 37) si dice che le procedure di upload devono essere fatte usando la  funzione 0x50
            {
                fdd.Esito = StatoComando.Ko;
                currentStatus = FirmwareMachineStatus.Exit;
                return;
            }
            LoggerManager.Debug(((EnigmaExtraInfo)sr.InternalInfo).FirmwareDataDump());

            //Calcolo il numero totale della pagine.
            int fileSize = (int)FirmwareCache.GetSize(fdd.FirmwareFileName);
            if (fileSize <= 0)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Firmware file not found {fdd.FirmwareFileName}");
                fdd.Esito = StatoComando.Ko;
                currentStatus = FirmwareMachineStatus.Exit;
                return;
            }

            numberOfSegments = fileSize / SEGMENT_LENGTH;
            if (fileSize % SEGMENT_LENGTH > 0)
                numberOfSegments++;
            LoggerManager.Debug($"ID {sr.IDTLT} fileSize: {fileSize}, segmLength: {SEGMENT_LENGTH}, numberOfSegments: {numberOfSegments}");

            currentStatus = FirmwareMachineStatus.StatusRequested;
        }

        private void PerformStatus_StatusRequested()
        {
            fdd.Esito = StatoComando.InProgress;

            //Se il download è running ma il primo pacchetto atteso è maggiore del max numero di pacchetti del file ho già scaricato tutti i pacchetti 
            if ((((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.DownloadRunning) &&
                (((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage == numberOfSegments + 1) &&
                (((EnigmaExtraInfo)sr.InternalInfo).NewFirmwareVersion == fdd.FirmwareVersion)) //Questo confronto non dovrebbe essere fatto sulle stringhe
            {
                currentStatus = FirmwareMachineStatus.AllPagesDownloaded;
                return;
            }

            //Commento questa parte perchè se dò un comando di scaricamento firmware con data di attivazione nel futuro 
            //voglio poterlo sovrascrivere con un altro comando di scaricamento firmware con una data di attivazione diversa. 
            //Magari immediata.
            ////Se il download è finito e la versione firmware è la stessa ho già scaricato tutti i pacchetti 
            //if ((((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.DownloadEnded) &&
            //    (((EnigmaExtraInfo)sr.InternalInfo).newFirmwareVersion == fdd.firmwareVersion)) //Questo confronto non dovrebbe essere fatto sulle stringhe
            //{
            //    currentStatus = FirmwareMachineStatus.AllPagesDownloaded;
            //    return;
            //}


            //Se si sta attivando o verificando il firmware o si sta verificando il CMAC e la versione firmware è la stessa non devo fare altro.
            //A causa di un bug presente almeno fino alla 0.1.19, dopo un aggiornamento firmware il drone rimanne nello stato FirmwareActivationStarted e non ne esce più.
            //Perciò devo considerare lo stato FirmwareActivationStarted come se fosse un NoDownloading ed in tal caso devo far partire il download
            if ((/*(((EnigmaExtraInfo)sr.InternalInfo).firmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationStarted) || */
                (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.MacCheckRunning)) &&
                (((EnigmaExtraInfo)sr.InternalInfo).NewFirmwareVersion == fdd.FirmwareVersion)) //Questo confronto non dovrebbe essere fatto sulle stringhe
            {

                fdd.Esito = StatoComando.Ok;
                currentStatus = FirmwareMachineStatus.Exit;
                return;
            }

            //Se il download è running ma il primo pacchetto atteso è minore o uguale al max numero di segmenti allora devo continuare il download 
            if ((((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.DownloadRunning) &&
                (((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage <= numberOfSegments) && //qui dovrebbe essere <= ma spesso il Drone non aggiorna quando ha finito il download
                (((EnigmaExtraInfo)sr.InternalInfo).NewFirmwareVersion == fdd.FirmwareVersion)) //Questo confronto non dovrebbe essere fatto sulle stringhe
            {
                currentStatus = FirmwareMachineStatus.DownloadInitialized;
                return;
            }

            //In tutti gli altri casi devo inizializzare il download
            //Creo la struttura e ne valorizzo i campi.
            FirmwareUploadStartStructDk fus = (FirmwareUploadStartStructDk)EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.FirmwareUploadStart, Strategy.deviceType);
            fus.NewFirmwareVersion = fdd.FirmwareVersion;
            fus.activationDate = fdd.ActivationDate ?? DateTime.Today.AddDays(-1);
            fus.numbOfPages = (ushort)numberOfSegments;
            if (fdd.FirmwareMac == null)
            {
                byte[] MAC;
                LoggerManager.Debug($"ID {sr.IDTLT} MAC not present in command. Proceed to MAC calculation.");
                if (!Strategy.AesCmacCalculate(fdd.FirmwareFileName, out MAC))
                {
                    LoggerManager.Error($"ID {sr.IDTLT} Error in MAC calculation.");
                    fdd.Esito = StatoComando.Ko;
                    currentStatus = FirmwareMachineStatus.Exit;
                    return;
                }
                fdd.FirmwareMac = MAC;
            }
            fus.firmwareMAC = fdd.FirmwareMac;
            if (!ExecUploadFirmwareAction(fus, sr))
            {
                //Nel caso in cui fallisca il pacchetto di inizializzazione cosa faccio? 
                //Se fallisce a causa del device allora sarebbe meglio far fallire il comando. Vuol dire che c'è qualcosa che non va.
                //Se invece fallisce a causa della rete allora potrei lasciare il comando in running in modo da poterlo riprendere.
                //Però, se lascio il comando in running e davvero c'è qualcosa che non va ad ogni chiamata il comando parte, incontra l'errore e resta in running.
                //Per evitare questo, se ho un fallimento nel comando doi inizializzazione del download dichiaro fallito il comando.
                fdd.Esito = StatoComando.Ko;
                currentStatus = FirmwareMachineStatus.Exit;
                return;
            }
            LoggerManager.Debug(((EnigmaExtraInfo)sr.InternalInfo).FirmwareDataDump());

            currentStatus = FirmwareMachineStatus.DownloadInitialized;
            return;
        }


        private void PerformStatus_DownloadInitialized()
        {
            //Inizio ad inviare i segmenti
            if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus != FirmwareUploadStatus.DownloadRunning)
            {
                fdd.Esito = StatoComando.Ko;
                currentStatus = FirmwareMachineStatus.Exit;
            }

            if ((((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage == 0) || ((((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage > numberOfSegments)))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} invalid value {((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage} for first missing page");
                fdd.Esito = StatoComando.Ko;
                currentStatus = FirmwareMachineStatus.Exit;
                return;
            }

            ushort lastReceivedPage = (ushort)(((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage - 1);
            ushort sendingPage;
            long position;
            while (lastReceivedPage < numberOfSegments)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} firtMissingPage {((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage}");
                position = (((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage - 1) * SEGMENT_LENGTH;
                int readResult = FirmwareCache.Read(fdd.FirmwareFileName, (uint)position, (uint)SEGMENT_LENGTH, out byte[] readChunk);
                if (readResult != 0)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Segment reading error {fdd.FirmwareFileName} [error code {readResult}] Transfer aborted reading block n. {position}");
                    fdd.Esito = StatoComando.Ko;
                    currentStatus = FirmwareMachineStatus.Exit;
                    return;
                }

                //Invio il segmento
                FirmwareUploadPageStructDk fup = (FirmwareUploadPageStructDk)EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.FirmwareUploadPage, Strategy.deviceType);
                fup.pageNumber = ((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage;
                sendingPage = ((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage;
                Array.Copy(readChunk, fup.page, readChunk.Length);
                LoggerManager.Debug($"ID {sr.IDTLT} Sending page number {fup.pageNumber}");
                if (!ExecUploadFirmwareAction(fup, sr))
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} Error while sending page number {fup.pageNumber}");
                    //fdd.Esito = StatoComando.Ko;  //Non metto il comando in KO così resta in progress e riprende la volta successiva.
                    currentStatus = FirmwareMachineStatus.Exit;
                    return;
                }
                LoggerManager.Debug(((EnigmaExtraInfo)sr.InternalInfo).FirmwareDataDump());

                lastReceivedPage = sendingPage;
                //Attenzione: la risposta ad ogni pacchetto aggiorna firtMissingPage. Per questo ha senso fare la verifica sottostante
                //anche se nella riga precedente ho messo lastReceivedPage = sendingPage e poche righe sopra avevo messo 
                //sendingPage = ((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage. 
                //Nel frattempo ((EnigmaExtraInfo)sr.InternalInfo).firtMissingPage è stato aggiornato.
                if (lastReceivedPage == ((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage)
                {
                    //Caso di ripetizione
                }
            }
            fdd.Esito = StatoComando.Ok;
            currentStatus = FirmwareMachineStatus.AllPagesDownloaded;
        }

        private void PerformStatus_AllPagesDownloaded()
        {
            DateTime dtNow = DateTime.Now;
            //Nella documentazione c'è scritto che il check del mac viene fatto immediatamente prima della attivazione
            //quindi, se la data di attivazione è nel futuro non devo aspettare i check ma posso terminare qui il download.
            //Se invece la data di attivazione non c'è o è nel passato vado avanti.
            if ((((EnigmaExtraInfo)sr.InternalInfo).ActivationDateTime == null) || (((EnigmaExtraInfo)sr.InternalInfo).ActivationDateTime < dtNow))
            {
                //Non c'è la data di attivazione o è già passata: vado avanti

                //Dopo aver scaricato tutti pacchetti devo attendere che il Check vada a buon fine
                //Massimo 10 tentativi. 
                //dietro consiglio di Fiorentini (Igor) faccio 6 tentativi con 3 secondi di intervallo per lasciare 
                //tempo alla macchina di fare il check. Ho visto però che cos' salto lo stato MacCheckOk e passo 
                //direttamente allo stato FirmwareApplicationStarted.
                for (int i = 0; i < 6; i++)
                {
                    Thread.Sleep(3000);
                    EnigmaStructure es = EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.FirmwareUploadStatus, Strategy.deviceType);
                    if (!ExecUploadFirmwareAction(es, sr))
                    {
                        //fdd.Esito = StatoComando.Ko;  //Non metto il comando in KO così resta in progress e riprende la volta successiva.
                        currentStatus = FirmwareMachineStatus.Exit;
                        return;
                    }
                    LoggerManager.Debug(((EnigmaExtraInfo)sr.InternalInfo).FirmwareDataDump());

                    if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.MacCheckOk)
                    {
                        fdd.Esito = StatoComando.Ok;
                        currentStatus = FirmwareMachineStatus.MackCheckOk;
                        return;
                    }
                    if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.MacCheckFailed)
                    {
                        fdd.Esito = StatoComando.Ko;
                        currentStatus = FirmwareMachineStatus.Exit;
                        return;
                    }


                    //I tempi di check sono parecchio variabili ed il campionamento è un po' rado dietro richiesta di Fiorentini (Igor)
                    //Perciò potrei saltare lo stato di MacCheckOk e passare direttamente allo stato FirmwareActivationStarted o FirmwareActivationEnded
                    //In tal caso il comando è terminato correttamente.
                    if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationEnded)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} Firmware activated. Command Ok.");
                        fdd.Esito = StatoComando.Ok;
                        currentStatus = FirmwareMachineStatus.Exit;
                        return;
                    }
                    if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationFailed)
                    {
                        fdd.Esito = StatoComando.Ko;
                        currentStatus = FirmwareMachineStatus.Exit;
                        return;
                    }
                    if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationStarted)
                    {
                        //Attenzione, il Drone passa nello stato FirmwareActivationStarted dopo lo spegnimento del modem
                        //pertanto non viene mai raggiunto. Perciò, quando raggiungo lo stato FirmwareActivationStarted
                        //dichiaro che il comando è eseguito.
                        LoggerManager.Debug($"ID {sr.IDTLT} Firmware activation started: nothing else to do. Command Ok.");
                        fdd.Esito = StatoComando.Ok;
                        currentStatus = FirmwareMachineStatus.Exit;
                        return;
                    }
                }
                if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.MacCheckRunning)
                {
                    fdd.Esito = StatoComando.InProgress;
                    currentStatus = FirmwareMachineStatus.Exit;
                    return;
                }


                fdd.Esito = StatoComando.Ko;
                currentStatus = FirmwareMachineStatus.Exit;
            }
            else
            {
                //La data di attivazione è nel futuro. Ho finito.
                LoggerManager.Debug($"ID {sr.IDTLT} Activation date {((EnigmaExtraInfo)sr.InternalInfo).ActivationDateTime} in the future: nothing else to do. Command Ok.");
                fdd.Esito = StatoComando.Ok;
                currentStatus = FirmwareMachineStatus.Exit;
                return;
            }
        }


        private void PerformStatus_MackCheckOk()
        {
            DateTime dtNow = DateTime.Now;
            if (((EnigmaExtraInfo)sr.InternalInfo).ActivationDateTime == null)
            {
                //Non c'è la data di attivazione: attivo immediatamente
                FirmwareNewForceApplicationStructDk fForce = (FirmwareNewForceApplicationStructDk)EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.FirmwareNewForceApplication, Strategy.deviceType);
                if (!ExecUploadFirmwareAction(fForce, sr))
                {
                    //Se ho un fallimento in questo pacchetto non ha senso lasciare il comando in running perchè deve essere attivato adesso.
                    fdd.Esito = StatoComando.Ko;
                    currentStatus = FirmwareMachineStatus.Exit;
                    return;
                }
            }

            //Se la data di attivazione è nel futuro la procedura si ferma quando arriva allo stato "AllPagesDownloaded"
            //Quando arrivo qui i casi sono due: o la data di attivazione è nel passato o ho appenda dato il comandi o di attivazione
            //Arrivo qui quando ho forzato l'attivazione o quando la data di attivazione è nel passato.
            //Devo attendere l'attivazione del software. Massimo 10 tentativi
            //In realtà lo stato firmware activated non arriverà mai. Salto la richiesta e termino il comando im modo OK.
            for (int i = 0; i < 10; i++)
            {
                Thread.Sleep(1000);
                EnigmaStructure es = EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.FirmwareUploadStatus, Strategy.deviceType);
                if (!ExecUploadFirmwareAction(es, sr))
                {
                    //fdd.Esito = StatoComando.Ko;  //Non metto il comando in KO così resta in progress e riprende la volta successiva.
                    currentStatus = FirmwareMachineStatus.Exit;
                    return;
                }
                LoggerManager.Debug(((EnigmaExtraInfo)sr.InternalInfo).FirmwareDataDump());

                if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationEnded)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} Firmware activated. Command Ok.");
                    fdd.Esito = StatoComando.Ok;
                    currentStatus = FirmwareMachineStatus.Exit;
                    return;
                }
                if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationFailed)
                {
                    fdd.Esito = StatoComando.Ko;
                    currentStatus = FirmwareMachineStatus.Exit;
                    return;
                }

                if (((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus == FirmwareUploadStatus.FirmwareActivationStarted)
                {
                    //Attenzione, lo stato FirmwareActivationStarted viene raggiunto dopo la ine della comunicazione
                    //pertanto non viene mai raggiunto. Perciò, quando raggiungo lo stato FirmwareActivationStarted
                    //dichiaro che il comando è eseguito .
                    LoggerManager.Debug($"ID {sr.IDTLT} Firmware activation started: nothing else to do. Command Ok.");
                    fdd.Esito = StatoComando.Ok;
                    currentStatus = FirmwareMachineStatus.Exit;
                    return;
                }
            }


            fdd.Esito = StatoComando.Ko;
            currentStatus = FirmwareMachineStatus.Exit;
        }


        private void PerformStatus_FirmwareApplication()
        {

            LoggerManager.Debug(((EnigmaExtraInfo)sr.InternalInfo).FirmwareDataDump());

            fdd.Esito = StatoComando.Ok;
            currentStatus = FirmwareMachineStatus.Exit;
        }


        enum FirmwareMachineStatus
        {
            Idle,
            Start,
            StatusRequested,
            DownloadInitialized,
            AllPagesDownloaded,
            MackCheckOk,
            Exit
        }
    }

    public class EnigmaDumperDk : EnigmaDumper
    {
        public EnigmaDumperDk(EnigmaDeviceType deviceType) : base(deviceType)
        {
        }

        public override void PrintMissionsConf(IStrategyResult sr)
        {
            base.PrintMissionsConf(sr);
            PrintMissionOffConf((sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionOFFConfig);
        }

        public void PrintMissionOffConf(MissionOffConfiguration moff)
        {
            string missionOffConfString = GetMissionOffConfString(moff);
            LoggerManager.Debug(missionOffConfString);
        }


        private string GetMissionOffConfString(MissionOffConfiguration moff)
        {
            if ((moff == null) || (!moff.missionActivationDateTime.HasValue))
                return string.Empty;

            string[] strings = new string[] { "Stato", "Tipo", "Start", "End", "Ritardo di lettura", "Sampling", "Periodo di OFF", "Numero Campioni" };

            int[] lengths = new int[strings.Length];
            for (int i = 0; i < strings.Length; i++)
            {
                lengths[i] = Math.Max(lengths[i], strings[i].Length);
            }

            lengths[0] = Math.Max(lengths[0], moff.Enable.ToString().Length);
            lengths[1] = Math.Max(lengths[1], "OFF".Length);
            lengths[2] = Math.Max(lengths[2], moff.missionActivationDateTime.HasValue ? (ConvertDateTimeToString(moff.missionActivationDateTime.Value, deviceType) + " (UTC)").Length : "0xFFFFFFFF".Length);
            lengths[3] = Math.Max(lengths[3], moff.missionEndDateTime.HasValue ? (ConvertDateTimeToString(moff.missionEndDateTime.Value, deviceType) + " (UTC)").Length : "0x00000000".Length);
            lengths[4] = Math.Max(lengths[4], moff.readingDelay.ToString().Length);
            lengths[5] = Math.Max(lengths[5], moff.samplingTime.ToString().Length);
            lengths[6] = Math.Max(lengths[6], moff.offPeriod.ToString().Length);
            lengths[7] = Math.Max(lengths[7], moff.numberOfSamples.ToString().Length);

            for (int i = 0; i < strings.Length; i++)
            {
                lengths[i] = lengths[i] + 3;
            }

            StringBuilder statoMissione = new StringBuilder();

            string header = Environment.NewLine;
            for (int i = 0; i < strings.Length; i++)
            {
                header += strings[i].PadRight(lengths[i]);
            }

            statoMissione.Append(header + Environment.NewLine);

            string line = moff.Enable.ToString().PadRight(lengths[0]) + "OFF".PadRight(lengths[1]) +
                (moff.missionActivationDateTime.HasValue ? (ConvertDateTimeToString(moff.missionActivationDateTime.Value, deviceType) + " (UTC)").PadRight(lengths[2]) : "0xFFFFFFFF".PadRight(lengths[2])) +
                (moff.missionEndDateTime.HasValue ? (ConvertDateTimeToString(moff.missionEndDateTime.Value, deviceType) + " (UTC)").PadRight(lengths[3]) : "0x00000000".PadRight(lengths[3])) +
                moff.readingDelay.ToString().PadRight(lengths[4]) + moff.samplingTime.ToString().PadRight(lengths[5]) + moff.offPeriod.ToString().PadRight(lengths[6]) +
                moff.numberOfSamples.ToString().PadRight(lengths[7]) +
                Environment.NewLine;

            statoMissione.Append(line);
            return statoMissione.ToString();
        }

        public override string GetMissionLogsString(IStrategyResult sr)
        {
            string line;
            byte[] data;
            StringBuilder sb = new StringBuilder();
            foreach (CTC currCtc in sr.CTCList)
            {
                uint i = 0;
                sb.AppendLine(System.Environment.NewLine);
                sb.AppendLine("Inizio CTC");
                sb.AppendLine($"CTC.DTIC: {currCtc.DTIC}");
                sb.AppendLine($"CTC.DTFC: {currCtc.DTFC}");

                if (currCtc.TYPS == LogMode.Statistic)
                {
                    data = new byte[19];
                    while (i < currCtc.DAT.Length)
                    {
                        Array.Copy(currCtc.DAT, i, data, 0, 19);
                        line = $"Data: {LogHelper.HexFormat(data)} ";
                        sb.AppendLine(line);
                        i += 19;
                    }
                }
                else
                {
                    uint len = 0;
                    while (i < currCtc.DAT.Length)
                    {
                        len = (uint)Math.Min(currCtc.DAT.Length - i, 252);
                        data = new byte[len];
                        Array.Copy(currCtc.DAT, i, data, 0, len);
                        line = $"Data: {LogHelper.HexFormat(data)} ";
                        sb.AppendLine(line);
                        i += len;
                    }
                }
                sb.AppendLine(string.Empty);
            }
            return sb.ToString();
        }
    }
}
