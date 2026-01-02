using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.CtzInfo;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Strategies
{
    public class ContazNbiotFirmwareDownloadStrategy : ContazNbiotStrategy
    {
        private FirmwareCommandStateMachine firmwareCommandStateMachine;

        public ContazNbiotFirmwareDownloadStrategy(ContazNBIoTProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandsContainer)
            : base(protocol, anagrafica, commandsContainer)
        {
            allowedPacketsForFirmwareUpgrade();
            executeStrategyStep = ExecuteStepForFirmwareUpgrade;
            exitPhase = UDPStrategyPhase.CommandResults;
        }

        #region presenza del comando firmware

        private FirmwareCommandStateMachine getFirmwareDownloader(CommandsContainer commandsContainer, StrategyRegistryEnhanced anagrafica, FwDownloadStartMode fwDownloadStartMode, out StrategyCommand fwCommand)
        {
            bool newCommand = false;
            fwCommand = null;

            FirmwareCommandStateMachine retVal = null;
            string[] frmwCmds = new string[] { MdmCommand.Firmware.ToString(), MdmCommand.Download.ToString(), MdmCommand.FRMW.ToString() };

            //Se ci sono due comandi di aggiornamento fw uno in running ed uno in new eseguo prima quello in running
            fwCommand = commandsContainer.Runnings.Find(sc => new string[] { sc.Key }.Intersect(frmwCmds).Count() == 1);
            if (fwCommand == null)
            {
                fwCommand = commandsContainer.News.Find(sc => new string[] { sc.Key }.Intersect(frmwCmds).Count() == 1);
                newCommand = true;
            }
            if (fwCommand == null)
                return null;

            try
            {
                retVal = new FirmwareCommandStateMachine(fwCommand, (ContazNBIoTProtocol)baseProtocol, ctzDataManager.BaseTime, anagrafica.IDTLT, fwDownloadStartMode, newCommand, anagrafica.DLWFST, availableCommands.FirmwareCache);
            }
            catch (Exception)
            {
                return null;
            }
            return retVal;
        }

        #endregion presenza del comando firmware

        private void allowedPacketsForFirmwareUpgrade()
        {
            allowedPackets = new Dictionary<UDPStrategyPhase, CtzPacketType[]>();

            allowedPackets.Add(UDPStrategyPhase.BeforeConnection,
                new CtzPacketType[] { CtzPacketType.Connection });

            allowedPackets.Add(UDPStrategyPhase.Connected,
                new CtzPacketType[] { CtzPacketType.Null, });

            allowedPackets.Add(UDPStrategyPhase.Commands,
                new CtzPacketType[] { CtzPacketType.FirmwarePageOk, CtzPacketType.FirmwarePageFail, CtzPacketType.Write });

            allowedPackets.Add(UDPStrategyPhase.CommandResults,
                new CtzPacketType[] { CtzPacketType.Null });

            allowedPackets.Add(UDPStrategyPhase.EndSession,
                new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Read, CtzPacketType.Write });
        }

        private PacketsContainer ExecuteStepForFirmwareUpgrade(byte[] receivedPacket, CtzPacketType receivedPacketType, IStrategyResult sr)
        {
            switch (phase)
            {
                case UDPStrategyPhase.BeforeConnection:
                    return ExecuteConnection(receivedPacket, sr);

                case UDPStrategyPhase.Connected:
                    //Qui devo inizializzare il download del firmware
                    return ExecuteFirmwareInitialization(receivedPacketType, receivedPacket, sr);

                case UDPStrategyPhase.Commands:
                    return ExecuteFirmwareDownload(receivedPacketType, receivedPacket, sr);

                case UDPStrategyPhase.CommandResults:
                    return ExecuteCommandResults(sr);

                case UDPStrategyPhase.EndSession:
                    return ExecuteEndSession(sr);
            }
            return null;
        }


        public override PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr)
        {
            CtzPacketType receivedPacketType = CtzObjectInfo.getPacketType(receivedPacket);

            if (!CheckPacket(receivedPacketType, phase))
            {
                //Termino la sessione
                phase = exitPhase;
                return ExecuteStep(null, sr);
            }

            if (phase == UDPStrategyPhase.BeforeConnection)
            {
                //Popolo il CNCID con l'IDTLT della stessa strategyResult per fare in modo che il campo CNCID venga 
                //popolato nella tabella LET. Questo servirà poi all'MDM per stabilire il legame tra meter ed hub.
                //Per prudenza popolo il CNCID solo dopo che il meter ha inviato la risposta alla richiesta di connessione.
                sr.CNCID = sr.IDTLT;
            }

            if (executeStrategyStep != null)
                return executeStrategyStep(receivedPacket, receivedPacketType, sr);

            return null;
        }


        private PacketsContainer ExecuteFirmwareInitialization(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Se arrivo qui allora vuol dire che c'è un comando di firmware.
            //se il firmware downloader è null significa che c'è stato un errore nella creazione del firmware downloader
            //Non sono in grado di eseguire il comando e lo dichiaro KO. In fin dei conti se non riesco a costruire il 
            //FirmwareDownloader vuol dire che c'è qualcosa che non va nel comando
            StrategyCommand fwCommand = null;
            //Solo dopo aver fatto lo StrategySetup posso dare al firmwareDownloader il giusto protocollo e datamanager.
            firmwareCommandStateMachine = getFirmwareDownloader(availableCommands, anagrafica, fwDownloadStartMode, out fwCommand);
            if ((firmwareCommandStateMachine == null) || (firmwareCommandStateMachine.malformedCommand))
            {
                //C'è stato un errore nella creazione del firmwareDownloader
                //Questo significa che il comando è sbagliato. 
                //Devo dichiarare il comando KO ed uscire.
                MeterCommandResult mcr = new MeterCommandResult();
                mcr.Ticket = fwCommand.Ticket;
                sr.CommandResults.Add(mcr);
                mcr.Esito = StatoComando.Ko;
                mcr.DataExe = ctzDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);

                phase = UDPStrategyPhase.CommandResults;
                return ExecuteStep(null, sr);
            }

            PacketsContainer retVal = firmwareCommandStateMachine.executeFirstStep(receivedPacketType, packet, sr);
            phase = UDPStrategyPhase.Commands;
            return retVal;
        }

        private PacketsContainer ExecuteFirmwareDownload(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            PacketsContainer tmpRetVal = firmwareCommandStateMachine.ExecuteStep(receivedPacketType, packet, sr);
            //Se la execute della macchina a stati del comando restituisce null c'è stato un errore, ma la 
            //macchina a stati dei comandi deve provvedere ad aggiornare correttamente lo stato del comando. 

            switch (receivedPacketType)
            {
                case CtzPacketType.FirmwarePageOk:
                    if (!firmwareCommandStateMachine.commandProcessed)
                        return tmpRetVal;

                    phase = UDPStrategyPhase.CommandResults;
                    PacketsContainer endSessRetVal = ExecuteStep(null, sr);

                    PacketsContainer retVal = new PacketsContainer(tmpRetVal.GetBuffer(0));
                    retVal.AddBuffer(endSessRetVal.GetBuffer(0));
                    return retVal;

                case CtzPacketType.FirmwarePageFail:
                    if (firmwareCommandStateMachine.commandProcessed)
                    {
                        phase = UDPStrategyPhase.CommandResults;
                        return ExecuteStep(null, sr);
                    }
                    return tmpRetVal;

                case CtzPacketType.Write:
                    //Attenzione!! Qui posso ricevere soltanto la risposta alla write del clock che viene fatto
                    //alla chiamata successiva all'aggiornamento firmware.
                    //Non serve aggiungere un controllo perchè il controllo c'è già ed è nel metodo della macchina
                    //a stati che si occupa del download del firmware.
                    phase = UDPStrategyPhase.CommandResults;
                    return ExecuteStep(null, sr);
            }

            return null;
        }


        protected override PacketsContainer ExecuteCommandResults(IStrategyResult sr)
        {
            sr.CommunicationResult = executeResult;

            //Questo controllo è necessario nel caso in cui scada il timeout durante l'esecuzione di un comando
            if (firmwareCommandStateMachine != null)
            {
                if ((executeResult != MeterCommunicationResult.OK_OK) && (executeResult != MeterCommunicationResult.OK_WarningUserCode) && (executeResult != MeterCommunicationResult.NOK_HostNotResponding))
                {
                    firmwareCommandStateMachine.forceFail(sr);
                }
            }

            if (sr.CommandResults.Count > 0)
                availableCommands.SetResult(sr.CommandResults);

            phase = UDPStrategyPhase.EndSession;
            return ExecuteStep(null, sr);
        }


        public override void PostProcess(IStrategyResult sr)
        {
            //Questo metodo deve contenere le azioni da fare in post process
            //ossia dopo l'esecuzione della strategia. 
            //Le uniche strategie in cui il metodo è popolato sono la ContazNBIoTStrategy
            //e la ContazNBIoTDataDownloadStrategy.
            //Attualmente è usato solo per il calcolo del tempo rimanente di vita della batteria
            //Per hub e Meter integrati.  
        }

    }


    #region macchine a stati per i comandi

    public class FirmwareCommandStateMachine : CtzCommandStateMachine
    {
        const string FW_DWLD_WORD = "PUML2913";
        const int SEGM_LENGTH = 256;
        const int MAX_RETRIES = 3;

        private readonly byte[] fwPwd;
        private string fileName;
        private byte[] checkSum;
        public bool malformedCommand { get; private set; } = false;
        private int numberOfSegments;
        private readonly Dictionary<int, int> retries;

        private static Dictionary<string, int> acknowledgedSegmentDictionary;
        private bool ackToUpdateStart = false;

        private IFirmwareCache FirmwareCache;

        public FirmwareCommandStateMachine(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt, FwDownloadStartMode fwDownloadStartMode, bool newCommand, string dwlfst, IFirmwareCache FirmwareCache)
            : base(stratComm, protocol, timeZoneHelper, idtlt)
        {
            this.FirmwareCache = FirmwareCache;
            commandAllowedPackets = new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Write, CtzPacketType.FirmwarePageOk, CtzPacketType.FirmwarePageFail };
            fwPwd = Encoding.ASCII.GetBytes(FW_DWLD_WORD);
            retries = new Dictionary<int, int>();

            InitCmdData();

            if (acknowledgedSegmentDictionary == null)
                acknowledgedSegmentDictionary = new Dictionary<string, int>();

            //Se dalla strategia mi arriva l'ordine di ricominciare lo scaricamento da capo tratto il
            //comando come new e rimuovo dal dizionario la entry con gli acknowledged segments per il device.
            //Se però lo scaricamento è terminato e manca solo il comando di set clock non devo ricominciare da capo.
            //riconosco questa condizione dal fatto che il numero di segmenti di cui ho l'acknowledge è uguale al
            //numero di segmenti totali
            if ((fwDownloadStartMode == FwDownloadStartMode.ForceRestart) &&
                (acknowledgedSegmentDictionary.ContainsKey(idtlt)) &&
                (acknowledgedSegmentDictionary[idtlt] != numberOfSegments))
            {
                newCommand = true;
                acknowledgedSegmentDictionary.Remove(idtlt);
            }

            int acknowledgedSegment;
            if (!acknowledgedSegmentDictionary.TryGetValue(idtlt, out acknowledgedSegment))
            {
                //Se sono alla prima chiamata del giorno e sto riprendendo un comando in running
                //Riparto dall'ultimo pacchetto di cui ho avuto l'acknowledge.
                //Secondo la email di di Javier di lunedì 22/06/2020 11:18 questa eventualità non 
                //dovrebbe presentarsi perchè in caso di interruzione l'hub richiama dopo un quarto d'ora.
                if (!newCommand)
                {
                    acknowledgedSegment = getLastAckedPacketFromAnagrafica(dwlfst);
                    if (acknowledgedSegment == int.MinValue)
                    {
                        newCommand = true;
                        acknowledgedSegmentDictionary.Remove(idtlt);
                        acknowledgedSegment = -2;
                    }
                }
                else
                    acknowledgedSegment = -2;

                //Se sono alla prima chiamata ed il comando è new allora parto dall'inizio ed inizializzo
                //l'acknowledgedSegment a -2;
                acknowledgedSegmentDictionary.Add(idtlt, acknowledgedSegment);
            }
        }

        private void InitCmdData()
        {
            fileName = values[0];
            //Verifico se nel comando c'era anche il checksum del file
            if (values.Length == 6)
                checkSum = StringByteHelper.StringToByteArray(values[5]);

            //Calcolo il numero totale della pagine.
            int fileSize = (int)FirmwareCache.GetSize(fileName);
            if (fileSize <= 0)
            {
                LoggerManager.Warn($"ID {idtlt} - Firmware file {fileName} not found");
                //updateCommandResult(sr, StatoComando.Ko);
                //return null;
                malformedCommand = true;
                return;
            }

            numberOfSegments = fileSize / SEGM_LENGTH;
            if (fileSize % SEGM_LENGTH > 0)
                numberOfSegments++;

            LoggerManager.Debug($"ID {idtlt} - numberOfSegments: {numberOfSegments}");
        }


        public override PacketsContainer ExecuteStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            switch (receivedPacketType)
            {
                case CtzPacketType.Null:
                    //Questo è lo stato iniziale: è lo stato di ingresso di tutti i comandi. Tutti i comandi vengono lanciati
                    //dopo la risposta alla richiesta dati o la risposta al comando precedente.
                    //Inizializzo i dati necessari allo scaricamento firmware.
                    //Lo faccio qui e non nel costruttore perchè qui mi è più facile modificare l'esito del comando nel caso in cui 
                    //ci sia qualche errorre nei dati 
                    return executeFirstStep(receivedPacketType, packet, sr);

                case CtzPacketType.FirmwarePageOk:
                    return executeStepForFirmwarePageOk(receivedPacketType, packet, sr);

                case CtzPacketType.FirmwarePageFail:
                    return executeStepForFirmwarePageFail(receivedPacketType, packet, sr);

                case CtzPacketType.Write:
                    return executeStepForWrite(packet, sr);

                default:
                    LoggerManager.Warn($"ID {idtlt} - Unwaited packet type {receivedPacketType} for Firmware update command {stratComm.Key}");
                    updateCommandResult(sr, StatoComando.Ko);
                    return null;
            }
        }

        public PacketsContainer executeFirstStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Questo è lo stato iniziale: è lo stato di ingresso di tutti i comandi. Tutti i comandi vengono lanciati
            //dopo la risposta alla richiesta dati o la risposta al comando precedente.
            //Nel costruttore ho inizializzato tutti i dati necessari allo scaricamento firmware.

            //Negli altri comandi non metto lo stato i progress. Qui lo metto in progress.
            updateCommandResult(sr, StatoComando.InProgress, false);

            byte[] buffer = new byte[0];

            int acknowledgedSegment = acknowledgedSegmentDictionary[idtlt];
            if (acknowledgedSegment < -2)
            {
                LoggerManager.Warn($"ID {idtlt} - Firmware upgrade is already running but can't get last acknowledged page. Start from first page");
                updateCommandResult(sr, StatoComando.Ko);
            }
            else if (acknowledgedSegment == numberOfSegments)
            {
                //Qui ci dovrei arrivare solo alla connessione successiva. Devo fare il set clock.
                //DateTime deviceNow = ctzDataManager.BaseTime.ConvertLocalToDeviceTime(DateTime.Now);
                //bool isDeviceTimeDst = ctzDataManager.BaseTime.IsDeviceDst(deviceNow);
                DateTime deviceNow = timeZoneHelper.ConvertLocalToDeviceTime(DateTime.Now);
                bool isDeviceTimeDst = timeZoneHelper.IsDeviceDst(deviceNow);
                buffer = protocol.buildSetClockPacket(deviceNow, isDeviceTimeDst);
                if (buffer == null)
                {
                    LoggerManager.Warn($"ID {idtlt} - Error in prepearing set clock packet for command {stratComm.Ticket} ({stratComm.Key})");
                    updateCommandResult(sr, StatoComando.Ko);
                    return null;
                }
            }
            else
            {
                buffer = protocol.buildFirmwareUpgradeStartPacket(fwPwd);
                if (buffer == null)
                {
                    LoggerManager.Warn($"ID {idtlt} - Error in prepearing Firmware Upgrade Start packet for command {stratComm.Ticket} ({stratComm.Key})");
                    updateCommandResult(sr, StatoComando.Ko);
                    return null;
                }
            }

            return new PacketsContainer(buffer);
        }


        public PacketsContainer executeStepForFirmwarePageOk(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Il metodo getAckedFirmwareSegment restituisce -1 se ho ricevuto la conferma del pacchetto di inizio scaricamento.
            //Nella email di Javier di giovedì 25/06/2020 08:33 si dice che il la richiesta di inizializzazione firmware deve 
            //essere inviata anche quando si riprende un firmware interrotto.
            //Quindi qui troverò acknowledgedSegment == -1 anche quando riprendo uno scaricamenti precedentemente interrotto.
            //Perciò non posso aggiornare il download status ed il dizionario con il valore restituito dal metodo 
            //getAckedFirmwareSegment, ma devo prima verificare se è l'inizio di uno scaricamento nuovo devo aggiornare il 
            //Downloadstatus ed il dizionario, se è la ripresa di uno scaricamento non devo. 
            int acknowledgedSegment = ContazNBIoTDataManager.GetAckedFirmwareSegment(packet, sr.IDTLT);
            if (acknowledgedSegment == -1)
                ackToUpdateStart = true;

            if (acknowledgedSegment == int.MinValue)
            {
                LoggerManager.Warn($"ID {idtlt} - Invalid value for acknowledged packet. Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            //Aggiorno il download status ed il dizionario solo se ho ricevuto l'acknowledge ad un pacchetto 
            //diverso dal pacchetto di inizializzazione.
            //Se invece ho ricevuto proprio l'acknowledge al pacchetto di inizializzazione (-1) allora aggiorno
            //il download status ed il dizionario solo se il vecchio valore contenuto nel dizionario era -2.
            //Questo infatti significa che ho appena iniziato un nuovo scaricamento firmware.
            if ((acknowledgedSegment != -1) ||
                ((acknowledgedSegment == -1) && (acknowledgedSegmentDictionary[idtlt] == -2)))
            {
                sr.MeterInfo.DownloadStatus = $"{acknowledgedSegment}/{numberOfSegments}";
                acknowledgedSegmentDictionary[idtlt] = acknowledgedSegment;
            }

            return executeStepForNextFirmwarePage(sr);
        }

        private PacketsContainer executeStepForFirmwarePageFail(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            LoggerManager.Warn($"ID {idtlt} - Fail page response received");

            int failedSegment = ContazNBIoTDataManager.GetAckedFirmwareSegment(packet, sr.IDTLT);
            if (failedSegment == int.MinValue)
            {
                LoggerManager.Warn($"ID {idtlt} - Invalid value for failed packet: command {stratComm.Ticket} ({stratComm.Key}) fails");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            LoggerManager.Warn($"ID {idtlt} - Fail page response received to page {failedSegment}");

            int acknowledgedSegment = acknowledgedSegmentDictionary[idtlt];
            //Controllo di aver ricevuto il fail all'ultimo segmento inviato. Altrimenti dichiaro fallito il comando.
            if (failedSegment != acknowledgedSegment + 1)
            {
                LoggerManager.Warn($"ID {idtlt} - Last sent page:{acknowledgedSegment} failed page:{failedSegment}. Command {stratComm.Ticket} ({stratComm.Key}) fails");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }
            int retryNumber = getRetries(failedSegment);
            if (retryNumber == MAX_RETRIES)
            {
                LoggerManager.Warn($"ID {idtlt} - Maximum number of retries reached for packet {failedSegment}. Command {stratComm.Ticket} ({stratComm.Key}) fails");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            updateRetries(failedSegment);
            LoggerManager.Warn($"ID {idtlt} - Try to send the page {failedSegment} again, attempt number {retryNumber + 1} of {MAX_RETRIES}");

            if (acknowledgedSegment == -2)
            {
                byte[] buffer = protocol.buildFirmwareUpgradeStartPacket(fwPwd);
                if (buffer == null)
                {
                    LoggerManager.Warn($"ID {idtlt} - Error in prepearing Firmware Upgrade Start packet for command {stratComm.Ticket} ({stratComm.Key})");
                    updateCommandResult(sr, StatoComando.Ko);
                    return null;
                }
                return new PacketsContainer(buffer);
            }
            else
                return executeStepForNextFirmwarePage(sr);
        }

        private PacketsContainer executeStepForNextFirmwarePage(IStrategyResult sr)
        {
            int acknowledgedSegment = acknowledgedSegmentDictionary[idtlt];

            if (ackToUpdateStart)
            {
                ackToUpdateStart = false;
                LoggerManager.Debug($"ID {idtlt} - Received firmware start confirmation");
            }
            if (acknowledgedSegment != -1)
                LoggerManager.Debug($"ID {idtlt} - Received Acknowledge to firmware segment: {acknowledgedSegment}");

            byte[] buffer = new byte[0];
            byte[] pagetoSend = null;
            if (acknowledgedSegment == numberOfSegments - 1)
            {
                //Ho già ricevuto l'acknowledge all'ultimo segmento devo inviare il messaggio di fine download
                buffer = protocol.buildFirmwareUpgradeEndPacket(checkSum);
                if (buffer == null)
                {
                    LoggerManager.Warn($"ID {idtlt} - Error in prepearing Firmware Upgrade End packet for command {stratComm.Ticket} ({stratComm.Key})");
                    updateCommandResult(sr, StatoComando.Ko);
                    return null;
                }

                //Qui ho finito. Non ci sono risposte a questo pacchetto
                //Lascio il comando in running. Alla chiamata successiva faccio il set clock.
                acknowledgedSegment++;
                sr.MeterInfo.DownloadStatus = $"{acknowledgedSegment}/{numberOfSegments}";
                acknowledgedSegmentDictionary[idtlt] = acknowledgedSegment;

                updateCommandResult(sr, StatoComando.InProgress, true);
            }
            else
            {
                pagetoSend = getFirmwarePage(acknowledgedSegment + 1);
                if (pagetoSend == null)
                {
                    LoggerManager.Debug($"ID {idtlt} - Segment reading error {fileName}. Transfer aborted");
                    updateCommandResult(sr, StatoComando.Ko);
                    return null;
                }
                else
                {
                    buffer = protocol.buildFirmwarePagePacket((ushort)(acknowledgedSegment + 1), pagetoSend);
                    if (buffer == null)
                    {
                        LoggerManager.Warn($"ID {idtlt} - Error in prepearing Firmware Upgrade Segment packet for command {stratComm.Ticket} ({stratComm.Key})");
                        updateCommandResult(sr, StatoComando.Ko);
                        return null;
                    }
                    //return retVal;
                }
            }
            return new PacketsContainer(buffer);
        }

        private PacketsContainer executeStepForWrite(byte[] packet, IStrategyResult sr)
        {
            CtzObjects ctZobj = (CtzObjects)packet[3];
            if (ctZobj == CtzObjects.Clock)
                updateCommandResult(sr, StatoComando.Ok);
            else
            {
                LoggerManager.Warn($"ID {idtlt} - Unwaited packet for Firmware upgrade command {stratComm.Key}. Received write to object {ctZobj} expected object Clock");
                updateCommandResult(sr, StatoComando.Ko);
            }
            return null;
        }

        protected override void updateCommandResult(IStrategyResult sr, StatoComando statoComando, bool commandEnded = true)
        {
            base.updateCommandResult(sr, statoComando, commandEnded);
            if ((statoComando == StatoComando.Ok) || (statoComando == StatoComando.Ko))
            {
                sr.MeterInfo.DownloadStatus = "0/0";
                acknowledgedSegmentDictionary.Remove(idtlt);
            }
        }

        private int getLastAckedPacketFromAnagrafica(string dwlfst)
        {
            int lastAcked = int.MinValue;
            try
            {
                string[] values = dwlfst.Split('/');
                lastAcked = int.Parse(values[0]);
            }
            catch
            {
                LoggerManager.Warn($"ID {idtlt} - Error in parsing {dwlfst}");
            }
            return lastAcked;
        }


        private byte[] getFirmwarePage(int packetIndex)
        {
            byte[] segment = null;
            uint position = (uint)((packetIndex) * SEGM_LENGTH);
            int readResult = FirmwareCache.Read(fileName, position, (uint)SEGM_LENGTH, out segment);
            if (readResult != 0)
            {
                LoggerManager.Warn($"ID {idtlt} - Segment reading error {fileName} [error code {readResult}] Transfer aborted");
                segment = null;
            }
            return segment;
        }

        private void updateRetries(int pageNum)
        {
            if (retries.ContainsKey(pageNum))
                retries[pageNum]++;
            else retries[pageNum] = 1;
        }

        private int getRetries(int pageNum)
        {
            if (retries.ContainsKey(pageNum))
                return retries[pageNum];
            else return 0;
        }

    }
    #endregion macchine a stati per i comandi

}

