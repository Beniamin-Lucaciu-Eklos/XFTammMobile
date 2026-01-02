using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.CtzInfo;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Strategies
{
    public class ContazNbiotStrategy : BaseUDPSessionStrategy
    {
        private CtzConnectionType currentConnectionType = CtzConnectionType.Null;
        protected Dictionary<UDPStrategyPhase, CtzPacketType[]> allowedPackets;

        protected delegate PacketsContainer ExecuteStepMethod(byte[] receivedPacket, CtzPacketType receivedPacketType, IStrategyResult sr);
        protected ExecuteStepMethod executeStrategyStep;

        protected readonly TimeZoneHelper.Zone remoteZoneCode;
        protected readonly TimeZoneHelper.Zone deviceZoneCode;

        protected CtzDeviceType deviceType = CtzDeviceType.Unknown;
        protected CtzDeviceProtocol deviceProtoType = CtzDeviceProtocol.Unknown;

        private ContazNbiotStrategy currentStrategy = null;
        protected UDPStrategyPhase exitPhase = UDPStrategyPhase.EndSession;

        //private string fwVersion = string.Empty;
        private bool fwCmdPresent;
        private bool fwNewCmdPresent;
        private bool fwRunningCmdPresent;
        protected BootLoaderType bootLoaderType;

        protected FwDownloadStartMode fwDownloadStartMode = FwDownloadStartMode.Auto;

        protected bool[] CheckResults = new bool[] { true, true, true, true };

        protected ContazNBIoTDataManager ctzDataManager
        {
            get
            {
                return BaseDataMan as ContazNBIoTDataManager;
            }
        }

        public ContazNbiotStrategy(ContazNBIoTProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandsContainer)
            : base(protocol, anagrafica, commandsContainer)
        {
            executeResult = MeterCommunicationResult.OK_OK;
            phase = UDPStrategyPhase.None;
            CheckFwCommandPresence(commandsContainer);

            remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            deviceZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;

            BaseDataMan = new ContazNBIoTDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            allowedPacketsBeforeConnection();
            executeStrategyStep = ExecuteStepBeforeConnection;
        }

        protected bool IsInRangeForSet(TimeSpan Difference)
        {
            if ((Difference >= TimeLimitToSkipSetClock.Lower && Difference <= TimeLimitToSkipSetClock.Upper) ||
                (Difference >= -TimeLimitToSkipSetClock.Upper && Difference <= -TimeLimitToSkipSetClock.Lower))
                return true;
            return false;

        }

        protected bool IsOutOfRangeForSet(TimeSpan Difference)
        {
            if ((Difference < -TimeLimitToSkipSetClock.Upper) || (Difference > TimeLimitToSkipSetClock.Upper))
                return true;

            return false;
        }

        public override IStrategyResult CreateStrategyResult()
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.WaterMeter); //Vedere se va bene anche per gli HUB
            sr.InternalInfo = new CtzExtraInfo();
            return sr;
        }

        public override void ReadyToStart()
        {
            phase = UDPStrategyPhase.BeforeConnection;
        }

        public override bool HasComeToEnd()
        {
            return phase == UDPStrategyPhase.Finished;
        }

        private void StrategySetup()
        {
            //Aggiorno il protocollo ed il datamanager
            switch (deviceProtoType)
            {
                case CtzDeviceProtocol.Rev01:
                    baseProtocol = new ContazNBIoTRev01Protocol(((ContazNBIoTProtocol)baseProtocol).getDevice());
                    BaseDataMan = new ContazNBIoTRev01DataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
                    break;

                case CtzDeviceProtocol.Rev02:
                    baseProtocol = new ContazNBIoTRev02Protocol(((ContazNBIoTProtocol)baseProtocol).getDevice());
                    BaseDataMan = new ContazNBIoTRev02DataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
                    break;

                //Per adesso il dataManager non cambia
                case CtzDeviceProtocol.Rev10:
                    baseProtocol = new ContazNBIoTRev10Protocol(((ContazNBIoTProtocol)baseProtocol).getDevice());
                    BaseDataMan = new ContazNBIoTRev02DataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
                    break;

                case CtzDeviceProtocol.Rev20:
                    baseProtocol = new ContazNBIoTRev20Protocol(((ContazNBIoTProtocol)baseProtocol).getDevice());
                    BaseDataMan = new ContazNBIoTRev20DataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
                    break;
            }
            ((ContazNBIoTDataManager)BaseDataMan).deviceType = deviceType;
            ((ContazNBIoTProtocol)baseProtocol).SetBootLoader(bootLoaderType);

            switch (currentConnectionType)
            {
                case CtzConnectionType.InitialInstallation:
                case CtzConnectionType.DataDownload:
                case CtzConnectionType.Service:
                case CtzConnectionType.DataDownloadManual:
                    if (fwCmdPresent)
                    {
                        currentStrategy = new ContazNbiotFirmwareDownloadStrategy((ContazNBIoTProtocol)baseProtocol, anagrafica, availableCommands);
                    }
                    else
                    {
                        currentStrategy = new ContazNbiotDataDownloadStrategy((ContazNBIoTProtocol)baseProtocol, anagrafica, availableCommands);
                    }
                    break;

                case CtzConnectionType.Reset:
                    currentStrategy = new ContazNbiotResetStrategy((ContazNBIoTProtocol)baseProtocol, anagrafica, availableCommands);
                    break;

                case CtzConnectionType.FirmwareDownloadContinue:
                    //Quando mi arriva una richiesta di connessione di questo tipo significa che sull'apparato sta girando un
                    //BootLoader di tipo D.XX6 o superiore ed il meter ha intenzione di riprendere uno scaricamento firmware 
                    //precedentemente interrotto. Per questo motivo lancio la strategia per fare l'aggiornamento del firmware.
                    //Tuttavia, è stato precedentemente fatto in controllo per verificare che, quando arriva una richiesta di  
                    //apertura connessione di questo tipo sia effettivamente presente un comando di download del firmware.
                    //se il comando non c'è viene alzato un flag nell'array degli errori e la strategia per l'aggiornamento del
                    //firmware non partirà ed uscirà con errore.
                    currentStrategy = new ContazNbiotFirmwareDownloadStrategy((ContazNBIoTProtocol)baseProtocol, anagrafica, availableCommands);
                    break;
            }
            if (currentStrategy != null)
            {
                currentStrategy.phase = phase;
                currentStrategy.currentConnectionType = currentConnectionType;
                currentStrategy.deviceType = deviceType;
                currentStrategy.deviceProtoType = deviceProtoType;
                currentStrategy.BaseDataMan = BaseDataMan;
                currentStrategy.CheckResults = CheckResults;
                currentStrategy.fwDownloadStartMode = fwDownloadStartMode;
            }
        }

        #region presenza del comando firmware

        private void CheckFwCommandPresence(CommandsContainer commandsContainer)
        {
            string[] frmwCmds = new string[] { MdmCommand.Firmware.ToString(), MdmCommand.Download.ToString(), MdmCommand.FRMW.ToString() };

            string[] newCommands = commandsContainer.News.Select(sc => sc.Key).ToArray();
            string[] runningCommands = commandsContainer.Runnings.Select(sc => sc.Key).ToArray();

            fwNewCmdPresent = (newCommands.Intersect(frmwCmds).Any());
            fwRunningCmdPresent = (runningCommands.Intersect(frmwCmds).Any());

            fwCmdPresent = (fwRunningCmdPresent) || (fwNewCmdPresent);
        }

        #endregion presenza del comando firmware

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            throw new NotImplementedException();
        }

        public bool CheckPacket(CtzPacketType receivedPacketType, UDPStrategyPhase phase)
        {
            CtzPacketType[] allowedPacketTypes = null;
            if (!allowedPackets.TryGetValue(phase, out allowedPacketTypes))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Unwaited packet: missing phase {phase} for packet {receivedPacketType}");
                return false;
            }
            if (!allowedPacketTypes.Contains(receivedPacketType))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Unwaited packet {receivedPacketType} for phase {phase}");
                return false;
            }
            return true;
        }

        public override PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr)
        {
            CtzPacketType receivedPacketType = CtzObjectInfo.getPacketType(receivedPacket);

            if (receivedPacketType != CtzPacketType.Null)
            {
                if (!((ContazNBIoTProtocol)baseProtocol).crcCheck(receivedPacket))
                {
                    //In realtà qui dovrei mettere NOK o KO a seconda della fase in cui ci troviamo.
                    //E non solo! Devo sapere se ho recuperato qualcosa.
                    executeResult = MeterCommunicationResult.NOK_MalformedPacket;

                    //Termino la sessione
                    phase = exitPhase;
                    if (currentStrategy != null)
                        currentStrategy.phase = currentStrategy.exitPhase;
                    return ExecuteStep(null, sr);
                }
            }

            if (currentStrategy == null)
            {
                //qui posso esserci solo se ancora non ho aperto la connessione, ossia se sono in fase "BeforeConnection"
                if (phase != UDPStrategyPhase.BeforeConnection)
                {
                    //Termino la sessione
                    //phase = exitPhase;
                    //return ExecuteStep(null, sr);
                    return ExecuteEndSession(sr);
                }

                //Verifico che il pacchetto ricevuto sa uno di quelli attesi per la fase BeforeConnection nella strategia ContazNBIoTStrategy
                if (!CheckPacket(receivedPacketType, phase))
                {
                    //Termino la sessione
                    //phase = exitPhase;
                    //return ExecuteStep(null, sr);
                    return ExecuteEndSession(sr);
                }

                //Forse questo if non serve Sicuramente currentConnectionType é null
                if (currentConnectionType == CtzConnectionType.Null)
                {
                    GetInfoFromConnectionRequestPacket(receivedPacket, sr);

                    StrategySetup();
                }
            }

            if (currentStrategy != null)
            {
                PacketsContainer retVal = currentStrategy.ExecuteStep(receivedPacket, sr);
                phase = currentStrategy.phase;
                return retVal;
            }

            return null;
        }

        private void GetInfoFromConnectionRequestPacket(byte[] receivedPacket, IStrategyResult sr)
        {
            CtzOpenSessionPacketProcessor packetProcessor = new CtzOpenSessionPacketProcessor(receivedPacket, ((ContazNBIoTProtocol)baseProtocol), anagrafica.IDTLT, anagrafica.COST, fwRunningCmdPresent);

            packetProcessor.ProcessOpeningSessionPacket();

            currentConnectionType = packetProcessor.connectionType;
            deviceType = packetProcessor.deviceType;
            deviceProtoType = packetProcessor.deviceProtoType;
            bootLoaderType = packetProcessor.bootLoaderType;
            fwDownloadStartMode = packetProcessor.fwDownloadStartMode;
            CheckResults = packetProcessor.CheckResults;

            //Popolo la strategyResult con la VF
            if (CheckResults[(int)StartError.VfInfo])
            {
                sr.MeterInfo.VF = packetProcessor.fwVersion.Substring(0, 2) + "." + packetProcessor.fwVersion.Substring(2);
                if ((deviceType == CtzDeviceType.NbMeter) || (deviceType == CtzDeviceType.StaticMeter))
                    ((CtzExtraInfo)sr.InternalInfo).HubVFInNBMeter = sr.MeterInfo.VF;
            }
        }

        #region strategia vuota

        private void allowedPacketsBeforeConnection()
        {
            allowedPackets = new Dictionary<UDPStrategyPhase, CtzPacketType[]>();

            allowedPackets.Add(UDPStrategyPhase.BeforeConnection,
                new CtzPacketType[] { CtzPacketType.Connection });

            allowedPackets.Add(UDPStrategyPhase.CommandResults,
                new CtzPacketType[] { CtzPacketType.Null });

            allowedPackets.Add(UDPStrategyPhase.EndSession,
                new CtzPacketType[] { CtzPacketType.Null });
        }

        private PacketsContainer ExecuteStepBeforeConnection(byte[] receivedPacket, CtzPacketType receivedPacketType, IStrategyResult sr)
        {
            switch (phase)
            {
                case UDPStrategyPhase.BeforeConnection:
                    return ExecuteConnection(receivedPacket, sr);

                case UDPStrategyPhase.CommandResults:
                case UDPStrategyPhase.EndSession:
                    return ExecuteEndSession(sr);
            }
            return null;
        }

        #endregion strategia vuota


        #region passi delle strategie

        protected PacketsContainer ExecuteConnection(byte[] receivedPacket, IStrategyResult sr)
        {
            //Gestire l'errore di costruttore o di protocollo
            if (CheckResults.Any(e => !e))
            {
                phase = exitPhase;
                return ExecuteStep(null, sr);
            }

            //Non è necessario verificare che sia un pacchetto di connessione perchè in questa fase è l'unico 
            //pacchetto che posso ricevere perchè ho controllato a monte.
            //Il pacchetto di disponibilità ed il pacchetto di risposta hanno lo stesso codice ?;8 ma sono diversi. 
            //Li distinguo per il tipo di connessione:
            //Il primo pacchetto può avere uno tra i tipi di connessione 2, 3, 5, 6, 8 (vedi email di giovedì 19/03/2020 13:34) 
            //Il secondo pacchetto deve avere tipo di connessione 4 (Connessione aperta)
            CtzConnectionType connType = ((ContazNBIoTProtocol)baseProtocol).getConnectionType(receivedPacket);
            if (ContazNBIoTProtocol.acceptableConnections.Contains(connType))
            {
                sr.Bookmark = BookMarks.Login;
                return ExecuteConnectionRequest(receivedPacket);
            }
            else if (connType == CtzConnectionType.OpenSession)
            {
                //Ho ricevuto la risposta, sono connesso
                //Cambio stato ed eseguo lo step.
                phase = UDPStrategyPhase.Connected;
                return ExecuteStep(null, sr);
            }
            else
            {
                //tipo di connessione non valido
                LoggerManager.Warn($"Unwaited connection type: {connType}");
                return null;
            }
        }


        protected PacketsContainer ExecuteConnectionRequest(byte[] receivedPacket)
        {
            PacketsContainer retVal = null;

            //Estraggo il tipo di connessione che è arrivata nel pacchetto
            //Suppongo che il pacchetto arrivato sia una richiesta di connessione: è un pacchetto ASCII
            //Il primo pacchetto può avere uno tra i tipi di connessione 2, 3, 5, 6, 8 (vedi email di giovedì 19/03/2020 13:34) 
            //In realtà il controllo è ridondante.
            CtzConnectionType connType = ((ContazNBIoTProtocol)baseProtocol).getConnectionType(receivedPacket);
            if (ContazNBIoTProtocol.acceptableConnections.Contains(connType))
            {
                //Creo il pacchetto da inviare
                byte[] buffer = ((ContazNBIoTProtocol)baseProtocol).buildConnectionPacket(StringByteHelper.StringToByteArray(anagrafica.Profile.PSW0));
                retVal = new PacketsContainer(buffer);
            }
            else
            {
                LoggerManager.Warn($"ID [{anagrafica.IDTLT}] Invalid connection type value: {connType}");
            }
            return retVal;
        }

        protected virtual PacketsContainer ExecuteCommandResults(IStrategyResult sr)
        {
            LoggerManager.Warn($"ID {anagrafica.IDTLT} Base method was called");
            return null;
        }

        protected PacketsContainer ExecuteEndSession(IStrategyResult sr)
        {
            byte[] buffer = ((ContazNBIoTProtocol)baseProtocol).buildEndSessionPacket();
            PacketsContainer retVal = new PacketsContainer(buffer);
            phase = UDPStrategyPhase.Finished;
            sr.Bookmark = BookMarks.Logout;
            sr.CommunicationResult = executeResult;
            return retVal;
        }

        #endregion passi delle strategie


        public override void PostProcess(IStrategyResult sr)
        {
            if (currentStrategy != null)
                currentStrategy.PostProcess(sr);
        }


        public override void Terminate()
        {
        }

        //Qui devo chiudere la sessione.
        //Lo uso per chiudere il colloquio con l'apparato prima che il distributor cancelli la UDPSessionInfo 
        //relativa al colloqui in corso quando passa un po' di tempo senza ricevere pacchetti dall' hub
        public override void SessionTimeoutExpired(IStrategyResult sr)
        {
            executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            BookMarks? b = sr.Bookmark;
            phase = exitPhase;
            if (currentStrategy != null)
            {
                currentStrategy.phase = currentStrategy.exitPhase;
                currentStrategy.executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            ExecuteStep(null, sr);
            sr.Bookmark = b;
        }
    }

    #region CtzFwVersionExplorer e CtzVfInfo

    public class CtzFwVersionExplorer
    {
        public static CtzVfInfo getInfoFromVF(string vf, string idtlt)
        {
            CtzVfInfo vfInfo = new CtzVfInfo();
            vfInfo.firmwareVersion = vf;

            CtzDeviceType tmpDeviceType = CtzDeviceType.Unknown;
            CtzDeviceProtocol tmpDeviceProtoType = CtzDeviceProtocol.Unknown;
            bool devTypeCorrect = false;
            bool protoTypeCorrect = false;
            string errMessage = ($"ID {idtlt} Invalid format for firmware version {vf}");

            if (!isValidVF(vf))
            {
                vfInfo.errorMessage = errMessage;
                return vfInfo;
            }

            byte[] vfBytes = getVfBytes(vf);
            if (vfBytes == null)
            {
                vfInfo.errorMessage = errMessage;
                return vfInfo;
            }

            errMessage = string.Empty;
            tmpDeviceType = getDeviceType(vfBytes);
            if (tmpDeviceType != CtzDeviceType.Unknown)
            {
                devTypeCorrect = true;
            }

            tmpDeviceProtoType = getProtocolRevision(vfBytes);
            if (tmpDeviceProtoType != CtzDeviceProtocol.Unknown)
            {
                protoTypeCorrect = true;
            }

            vfInfo.deviceType = tmpDeviceType;
            vfInfo.deviceProtoType = tmpDeviceProtoType;
            vfInfo.correct = devTypeCorrect && protoTypeCorrect;
            if (!vfInfo.correct)
            {
                if (!devTypeCorrect && protoTypeCorrect)
                    errMessage = ($"ID {idtlt} Can't find device type for firmware version {vf}");
                if (devTypeCorrect && !protoTypeCorrect)
                    errMessage = ($"ID {idtlt} Can't find protocol revision for firmware version {vf}");
                if (!devTypeCorrect && !protoTypeCorrect)
                    errMessage = ($"ID {idtlt} Can't find device type and protocol revision for firmware version {vf}");
                vfInfo.errorMessage = errMessage;
            }
            return vfInfo;
        }



        public static byte[] getVfBytes(string vf)
        {
            ushort usvf;
            if (!ushort.TryParse(vf, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out usvf))
                return null;
            return BitConverter.GetBytes(usvf).Reverse().ToArray();
        }

        public static bool isValidVF(string vf)
        {
            if (vf.Length != 4)
                return false;

            byte[] vfBytes = getVfBytes(vf);
            if (vfBytes == null)
                return false;

            return isValidVF(vfBytes);
        }

        public static bool isValidVF(byte[] vfBytes)
        {
            byte[] validVersions = new byte[] { 0xA2, 0xE2, 0xF2 };
            if (!validVersions.Contains(vfBytes[0]))
                return false;

            return true;
        }

        public static CtzDeviceType getDeviceType(string vf)
        {
            CtzDeviceType retVal = CtzDeviceType.Unknown;

            if (!isValidVF(vf))
                return retVal;

            byte[] vfBytes = getVfBytes(vf);
            if (vfBytes == null)
                return retVal;

            return getDeviceType(vfBytes);
        }

        public static CtzDeviceType getDeviceType(byte[] vfBytes)
        {
            if (!isValidVF(vfBytes))
                return CtzDeviceType.Unknown;

            //Se inizia per A2 è un hub
            if (vfBytes[0] == 0xA2)
                return CtzDeviceType.Hub;

            //Gli static meter sono NBMeter ultrasonici
            if (vfBytes[0] == 0xF2)
                return CtzDeviceType.StaticMeter; //CONTAZARA_NBMETER 

            if (vfBytes[0] == 0xE2)
            {
                if ((vfBytes[1] >= 0x80) && (vfBytes[1] <= 0x83))
                    return CtzDeviceType.Hub;

                return CtzDeviceType.NbMeter;  //CONTAZARA_NBMETER
            }

            return CtzDeviceType.Unknown;
        }


        public static CtzDeviceProtocol getProtocolRevision(string vf)
        {
            CtzDeviceProtocol retVal = CtzDeviceProtocol.Unknown;

            if (!isValidVF(vf))
                return retVal;

            byte[] vfBytes = getVfBytes(vf);
            if (vfBytes == null)
                return retVal;

            return getProtocolRevision(vfBytes);
        }

        private static CtzDeviceProtocol getProtocolRevision(byte[] vfBytes)
        {
            if (!isValidVF(vfBytes))
                return CtzDeviceProtocol.Unknown;

            //Comune a tutti e tre i possibili valori di vfBytes[0]
            if ((vfBytes[1] >= 0xD0) && (vfBytes[1] <= 0xE3))
                return CtzDeviceProtocol.Rev01;
            if (vfBytes[1] == 0xE4)
                return CtzDeviceProtocol.Rev01;
            if (vfBytes[1] == 0xE5)
                return CtzDeviceProtocol.Rev02;
            if ((vfBytes[1] >= 0xE6) && (vfBytes[1] <= 0xE8))
                return CtzDeviceProtocol.Rev10;
            if (vfBytes[1] >= 0xE9)
                return CtzDeviceProtocol.Rev20;

            switch (vfBytes[0])
            {
                case 0xA2:
                    if (vfBytes[1] < 0xD0)
                        return CtzDeviceProtocol.Rev00;
                    break;

                case 0xE2:
                    if (vfBytes[1] < 0x80)
                        return CtzDeviceProtocol.Rev00;
                    if ((vfBytes[1] >= 0x80) && (vfBytes[1] <= 0x83))
                        return CtzDeviceProtocol.Rev01;
                    if ((vfBytes[1] > 0x83) && (vfBytes[1] < 0xD0))
                        return CtzDeviceProtocol.Rev00;
                    break;
            }

            return CtzDeviceProtocol.Unknown;
        }



        public static bool vfCompare(string vf, string vfThres, out int compareResult, out string errorMessage)
        {
            compareResult = 0;
            errorMessage = string.Empty;

            byte[] validVersions = new byte[] { 0xa2, 0xe2 };
            if (vf.Length != 4)
            {
                errorMessage = $"Invalid format for firmware version {vf}";
                return false;
            }

            if (vfThres.Length != 4)
            {
                errorMessage = $"Invalid format for threshold firmware version {vfThres}";
                return false;
            }

            byte vfByte;
            byte vfThresByte;

            //Estraggo il primo byte per vedere il tipo di apparato
            if ((!byte.TryParse(vf.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out vfByte)) || (!validVersions.Contains(vfByte)))
            {
                errorMessage = $"Invalid format for firmware version {vf}";
                return false;
            }

            if ((!byte.TryParse(vfThres.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out vfThresByte)) || (!validVersions.Contains(vfThresByte)))
            {
                errorMessage = $"Invalid format for threshold firmware version {vfThres}";
                return false;
            }

            //I due firmware iniziano per 'A' o 'E' altrimenti non avrebbero superato il primo controllo.
            //Se le due versioni firmware sono di tipo diversi (una 'A' e l'altra 'E') non posso confrontarle.
            if (vfByte != vfThresByte)
            {
                errorMessage = $"Impossible to compare version {vf} with versione {vfThres}";
                return false;
            }

            //Estraggo il secondo byte su cui fare il confronto vero e proprio
            if (!byte.TryParse(vf.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out vfByte))
            {
                errorMessage = $"Invalid format for firmware version {vf}";
                return false;
            }

            if (!byte.TryParse(vfThres.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out vfThresByte))
            {
                errorMessage = $"Invalid format for threshold firmware version {vfThres}";
                return false;
            }

            if (vfByte != vfThresByte)
                compareResult = vfByte > vfThresByte ? 1 : -1;

            return true;
        }
    }

    public class CtzVfInfo
    {
        public string firmwareVersion;
        public bool correct = false;
        public CtzDeviceType deviceType = CtzDeviceType.Unknown;
        public CtzDeviceProtocol deviceProtoType = CtzDeviceProtocol.Unknown;
        public string errorMessage = string.Empty;
    }

    #endregion CtzFwVersionExplorer e CtzVfInfo

    #region Bootloader

    public static class CtzBootLoaderManager
    {
        public static BootLoaderType GetBootLoaderType(string bootLoaderVersion, string idtlt)
        {
            BootLoaderType bootLoaderType = BootLoaderType.Unknown;

            if (string.IsNullOrEmpty(bootLoaderVersion))
                return bootLoaderType;

            switch (bootLoaderVersion)
            {
                case "D2D2":
                case "D2E2":
                case "D2E3":
                    bootLoaderType = BootLoaderType.BlRev0_Rev01_D0_like;
                    break;

                case "D2D3":
                case "D2D4":
                case "D2D5":
                    bootLoaderType = BootLoaderType.BlRev1_Rev10_E6_like;
                    break;

                case "D2D6":
                case "D2E6":
                    bootLoaderType = BootLoaderType.BlRev2_Rev10_E6_like_plus;
                    break;
            }


            LoggerManager.Info($"ID {idtlt} Bootloader version: {bootLoaderVersion} (BootLoader Type: {bootLoaderType})");
            return bootLoaderType;
        }

        #region Verifiche su formato del pacchetto e versione firmware e bootloader

        public static bool ProtocolAndBootLoaderCheck(byte[] message, CtzDeviceProtocol deviceProtoType, BootLoaderType bootLoaderType, bool fwRunningCmdPresent, ref string protoVersionFromPacket, string idtlt, string firmwareVersion, string bootLoaderVersion)
        {
            if (!CheckForRev_00_01_02Consistency(message, deviceProtoType, bootLoaderType, fwRunningCmdPresent, idtlt, firmwareVersion, bootLoaderVersion))
                return false;

            if (!CheckForRev10Consistency(message, deviceProtoType, bootLoaderType, fwRunningCmdPresent, idtlt, firmwareVersion, bootLoaderVersion))
                return false;

            if (!CheckForRev20Consistency(message, deviceProtoType, bootLoaderType, fwRunningCmdPresent, idtlt, firmwareVersion, bootLoaderVersion))
                return false;

            return CheckProtocolVersionConsistency(deviceProtoType, bootLoaderType, ref protoVersionFromPacket, idtlt, firmwareVersion, fwRunningCmdPresent);
        }

        private static bool CheckForRev_00_01_02Consistency(byte[] message, CtzDeviceProtocol deviceProtoType, BootLoaderType bootLoaderType, bool fwRunningCmdPresent, string idtlt, string firmwareVersion, string bootLoaderVersion)
        {
            if ((deviceProtoType == CtzDeviceProtocol.Rev00) || (deviceProtoType == CtzDeviceProtocol.Rev01) || (deviceProtoType == CtzDeviceProtocol.Rev02))
            {
                //Se dal pacchetto ricavo che il protocollo è di tipo 00 01 o 02 e mi arriva un pacchetto lungo come
                //quello che mi manderebbe un protocollo di tipo 20 sicuramente è un errore.
                if (message.Length == ContazNBIoTProtocol.CTZ_P2_OPENING_PACKET_LEN)
                {
                    //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a Rev20 like connection packet.");
                    LoggerManager.Warn($"ID {idtlt} Received Rev20 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release.");
                    return false;
                }

                //Se arriva un pacchetto lungo come quello che invierebbe il protocollo 10 potrebbe essere il bootLoader
                if (message.Length == ContazNBIoTProtocol.CTZ_P1_OPENING_PACKET_LEN)
                {
                    //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a Rev10 like connection packet. Checking bootloader version and firmware download command.");
                    LoggerManager.Warn($"ID {idtlt} Received Rev10 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release. Possible mismatch. Checking bootloader version and firmware download command.");
                    if ((bootLoaderType == BootLoaderType.BlRev1_Rev10_E6_like) || (bootLoaderType == BootLoaderType.BlRev2_Rev10_E6_like_plus))
                    {
                        //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a Rev10 like connection packet. Bootloader version is {bootLoaderVersion}. Checking download command.");
                        LoggerManager.Warn($"ID {idtlt} Received Rev10 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release. Checking download command.");
                        if (fwRunningCmdPresent)
                        {
                            //LoggerManager.Warn($"ID {idtlt} Protocol release: {deviceProtoType} bootloader version: {bootLoaderVersion} firmware download command is running. Accept the Rev10 like connection packet. Probably bootloader is running.");
                            LoggerManager.Warn($"ID {idtlt} Protocol release: {deviceProtoType} bootloader version: {bootLoaderVersion} firmware download command is running. Accept the Rev10 like connection packet. Probably bootloader is running.");
                            return true;
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {idtlt} Protocol release: {deviceProtoType} bootloader version: {bootLoaderVersion} firmware download command is not running. Can't accept a Rev10 like connection packet.");
                            return false;
                        }
                    }
                }

                //Qualunque altra lunghezza non è accettabile
                if (message.Length == ContazNBIoTProtocol.CTZ_P0_OPENING_PACKET_LEN)
                    return true;

                return false;
            }

            return true;
        }

        private static bool CheckForRev10Consistency(byte[] message, CtzDeviceProtocol deviceProtoType, BootLoaderType bootLoaderType, bool fwRunningCmdPresent, string idtlt, string firmwareVersion, string bootLoaderVersion)
        {
            if (deviceProtoType == CtzDeviceProtocol.Rev10)
            {
                //Se dal pacchetto ricavo che il protocollo è di tipo 10 e mi arriva un pacchetto lungo come
                //quello che mi manderebbe un protocollo di tipo 20 sicuramente è un errore.
                if (message.Length == ContazNBIoTProtocol.CTZ_P2_OPENING_PACKET_LEN)
                {
                    //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a Rev20 like connection packet.");
                    LoggerManager.Warn($"ID {idtlt} Received Rev20 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release.");
                    return false;
                }


                //Se arriva un pacchetto lungo come quello che invierebbe il protocollo 00 01 o 02 potrebbe essere il bootLoader
                if (message.Length == ContazNBIoTProtocol.CTZ_P0_OPENING_PACKET_LEN)
                {
                    //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a Rev00-01-02 like connection packet. Checking bootloader version and firmware download command.");
                    LoggerManager.Warn($"ID {idtlt} Received Rev00-01-02 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release. Possible mismatch. Checking bootloader version and firmware download command.");
                    if (bootLoaderType == BootLoaderType.BlRev0_Rev01_D0_like)
                    {
                        //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a Rev00-01-02 like connection packet. Bootloader version is {bootLoaderVersion}. Checking download command.");
                        LoggerManager.Warn($"ID {idtlt} Received Rev00-01-02 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release. Checking download command.");
                        if (fwRunningCmdPresent)
                        {
                            LoggerManager.Warn($"ID {idtlt} Protocol release: {deviceProtoType} bootloader version: {bootLoaderVersion} firmware download command is running. Accept the Rev00-01-02 like connection packet. Probably bootloader is running.");
                            return true;
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {idtlt} Protocol release: {deviceProtoType} bootloader version: {bootLoaderVersion} firmware download command is not running. Can't accept a Rev00-01-02 like connection packet.");
                            return false;
                        }
                    }
                }

                //Qualunque altra lunghezza non è accettabile
                if (message.Length == ContazNBIoTProtocol.CTZ_P1_OPENING_PACKET_LEN)
                    return true;

                return false;
            }

            return true;
        }

        private static bool CheckForRev20Consistency(byte[] message, CtzDeviceProtocol deviceProtoType, BootLoaderType bootLoaderType, bool fwRunningCmdPresent, string idtlt, string firmwareVersion, string bootLoaderVersion)
        {
            //Se mi arriva un pacchetto 
            if (deviceProtoType == CtzDeviceProtocol.Rev20)
            {
                //Se arriva un pacchetto lungo come quello che invierebbe il protocollo 00 01 o 02 potrebbe essere il bootLoader
                if (message.Length == ContazNBIoTProtocol.CTZ_P0_OPENING_PACKET_LEN)
                {
                    //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a Rev00-01-02 like connection packet. Checking bootloader version and firmware download command.");
                    LoggerManager.Warn($"ID {idtlt} Received Rev00-01-02 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release. Possible mismatch. Checking bootloader version and firmware download command.");
                    if (bootLoaderType == BootLoaderType.BlRev0_Rev01_D0_like)
                    {
                        //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a a Rev00-01-02 like connection packet. Bootloader version is {bootLoaderVersion}. Checking download command.");
                        LoggerManager.Warn($"ID {idtlt} Received Rev00-01-02 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release. Checking download command.");
                        if (fwRunningCmdPresent)
                        {
                            LoggerManager.Warn($"ID {idtlt} Protocol release: {deviceProtoType} bootloader version: {bootLoaderVersion} firmware download command is running. Accept the a Rev00-01-02 like connection packet. Probably bootloader is running.");
                            return true;
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {idtlt} Protocol release: {deviceProtoType} bootloader version: {bootLoaderVersion} firmware download command is not running. Can't accept a Rev00-01-02 like connection packet.");
                            return false;
                        }
                    }
                }

                //Se arriva un pacchetto lungo come quello che invierebbe il protocollo 10 potrebbe essere il bootLoader
                if (message.Length == ContazNBIoTProtocol.CTZ_P1_OPENING_PACKET_LEN)
                {
                    //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a Rev10 like connection packet. Checking bootloader version and firmware download command.");
                    LoggerManager.Warn($"ID {idtlt} Received Rev10 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release. Possible mismatch. Checking bootloader version and firmware download command.");
                    if ((bootLoaderType == BootLoaderType.BlRev1_Rev10_E6_like) || (bootLoaderType == BootLoaderType.BlRev2_Rev10_E6_like_plus))
                    {
                        //LoggerManager.Warn($"ID {idtlt} Unexpected protocol release {deviceProtoType} extracted from firmware version {firmwareVersion} in a Rev10 like connection packet. Bootloader version is {bootLoaderVersion}. Checking download command.");
                        LoggerManager.Warn($"ID {idtlt} Received Rev10 like connection packet containing {firmwareVersion} firmware version that uses {deviceProtoType} protocol release. Checking download command.");
                        if (fwRunningCmdPresent)
                        {
                            LoggerManager.Warn($"ID {idtlt} Protocol release: {deviceProtoType} bootloader version: {bootLoaderVersion} firmware download command is running. Accept the Rev10 like connection packet. Probably bootloader is running.");
                            return true;
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {idtlt} Protocol release: {deviceProtoType} bootloader version: {bootLoaderVersion} firmware download command is not running. Can't accept a Rev10 like connection packet.");
                            return false;
                        }
                    }
                }

                //Qualunque altra lunghezza non è accettabile
                if (message.Length == ContazNBIoTProtocol.CTZ_P2_OPENING_PACKET_LEN)
                    return true;

                return false;
            }

            return true;
        }

        /// <summary>
        /// Restuisce true nel caso in cui il pacchetto sia accettabile e false in cao di errore
        /// </summary>
        /// <param name="deviceProtoType"></param>
        /// <param name="bootLoaderType"></param>
        /// <param name="protoVersionFromPacket"></param>
        /// <param name="idtlt"></param>
        /// <param name="firmwareVersion"></param>
        /// <param name="fwRunningCmdPresent"></param>
        /// <returns></returns>
        private static bool CheckProtocolVersionConsistency(CtzDeviceProtocol deviceProtoType, BootLoaderType bootLoaderType, ref string protoVersionFromPacket, string idtlt, string firmwareVersion, bool fwRunningCmdPresent)
        {
            //Provo ad estrarre la protocol revision del pacchetto per verificare che combaci con quella ricavata dalla VF
            if ((deviceProtoType == CtzDeviceProtocol.Rev10) || (deviceProtoType == CtzDeviceProtocol.Rev20))
            {
                string protoVersionForLog = "Unknown";

                //Attenzione!! La versione di protocollo nel pacchetto di apertura connessione
                //è presente solo per i protocollo 1 e 2. Ma nel pacchetto si trova 01 e 02.
                if (protoVersionFromPacket == "01")
                    protoVersionForLog = "10";

                if (protoVersionFromPacket == "02")
                    protoVersionForLog = "20";

                LoggerManager.Info($"ID {idtlt} Protocol from packet: {protoVersionFromPacket} that is {protoVersionForLog}. Firmware version From packet: {firmwareVersion}.");

                //Attenzione!! La versione di protocollo nel pacchetto di apertura connessione
                //è presente solo per i protocollo 1 e 2. Ma nel pacchetto si trova 01 e 02


                if ((protoVersionFromPacket == "01") && (deviceProtoType != CtzDeviceProtocol.Rev10))
                {
                    //Se il protocollo indicato nel pacchetto è 10 ma dalla versione firmware ho dedotto che dovrebbe essere diverso 
                    //allora potrebbe essere un primo pacchetto inviato dal bootloader. 
                    //Devo vedere che il bootloader si di tipo BlRev1_Rev10_E6_like o BlRev2_Rev10_E6_like_plus, in tal caso devo verificare
                    //che ci sia un comando di scaricamento firmware in running. Se c'è accetto il pacchetto, altrimenti no.
                    LoggerManager.Warn($"ID {idtlt} Protocol from packet: {protoVersionFromPacket} that is {protoVersionForLog}, deviceProtoType: {deviceProtoType}. Possible mismatch. Checking bootloader version and firmware download command.");
                    if ((bootLoaderType == BootLoaderType.BlRev1_Rev10_E6_like) || (bootLoaderType == BootLoaderType.BlRev2_Rev10_E6_like_plus))
                    {
                        LoggerManager.Warn($"ID {idtlt} Protocol from packet: {protoVersionFromPacket} that is {protoVersionForLog}, deviceProtoType: {deviceProtoType}, bootLoaderType {bootLoaderType}. Checking download command.");
                        if (fwRunningCmdPresent)
                        {
                            LoggerManager.Warn($"ID {idtlt} Protocol from packet: {protoVersionFromPacket} that is {protoVersionForLog}, deviceProtoType: {deviceProtoType}, bootLoaderType {bootLoaderType}. Firmware download command is running. Accept the packet with protocol {protoVersionFromPacket}. Probably bootloader is running.");
                            return true;
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {idtlt} Protocol from packet: {protoVersionFromPacket} that is {protoVersionForLog}, deviceProtoType: {deviceProtoType}, bootLoaderType {bootLoaderType}. Firmware download command is not running. Can't accept the packet with protocol {protoVersionFromPacket}.");
                            return false;
                        }
                    }
                }

                if ((protoVersionFromPacket == "02") && (deviceProtoType != CtzDeviceProtocol.Rev20))
                {
                    //Se il protocollo indicato nel pacchetto è 20 ma dalla versione firmware ho dedotto che dovrebbe essere diverso 
                    //allora ho sicuramente un errore perchè anche se stesse girando il bootloader non manderebbe mai un pacchetto
                    //di tipo 20
                    LoggerManager.Warn($"ID {idtlt} Protocol from packet: {protoVersionFromPacket} that is {protoVersionForLog}, deviceProtoType: {deviceProtoType}. Protocol mismatch. Can't accept the packet.");
                    return false;
                }
            }
            return true;
        }

        public static FwDownloadStartMode CheckFwDownloadStartMode(BootLoaderType bootLoaderType, CtzConnectionType currentConnectionType, bool fwRunningCmdPresent)
        {
            //Se durante uno scaricamento firmware la connessione si interrompe, quando il device fa la connessione successiva,
            //il pacchetto di inizializzazione della connessione è inviato dal bootLoader e non dal programma principale.
            //Nelle versione D.XX6 ed oltre, se il bootloader vuole continuare lo scaricamento interrotto nella chiamata
            //precedente invia un pacchetto di inizializzazione della connessione con richiesta di tipo FirmwareDownloadContinue.
            //Se invece c'è stato un rollback ed il bootloader vuole ricominciare da capo lo scaricamento del firmware invia
            //un pacchetto di inizializzazione della connessione con richiesta di tipo diverso da FirmwareDownloadContinue.
            //Spero che sia una normale connessione di scaricamento dati.

            if ((bootLoaderType == BootLoaderType.BlRev2_Rev10_E6_like_plus) &&
                (currentConnectionType != CtzConnectionType.FirmwareDownloadContinue) &&
                (fwRunningCmdPresent))
                return FwDownloadStartMode.ForceRestart;
            return FwDownloadStartMode.Continue;
        }

        public static bool CheckConnTypeAndFwCmdPresence(CtzConnectionType currentConnectionType, bool fwRunningCmdPresent, string idtlt)
        {
            if ((currentConnectionType == CtzConnectionType.FirmwareDownloadContinue) && (!fwRunningCmdPresent))
            {
                LoggerManager.Warn($"ID {idtlt} Received \"{currentConnectionType}\" connection type request but Firmware upgrade command is not running");
                return false;
            }
            return true;
        }


        public static bool CheckConnTypeAndBootloaderVersion(CtzConnectionType currentConnectionType, BootLoaderType bootLoaderType, string idtlt, string bootLoaderVersion)
        {
            if ((currentConnectionType == CtzConnectionType.FirmwareDownloadContinue) && (bootLoaderType != BootLoaderType.BlRev2_Rev10_E6_like_plus))
            {
                LoggerManager.Warn($"ID {idtlt} Received \"{currentConnectionType}\" connection type request but BootLoader version is {bootLoaderVersion}");
                return false;
            }
            return true;
        }

        public static bool CheckConnTypeAndMessageLength(CtzConnectionType currentConnectionType, int messageLength, string idtlt)
        {
            if ((currentConnectionType == CtzConnectionType.FirmwareDownloadContinue) && (messageLength != ContazNBIoTProtocol.CTZ_P1_OPENING_PACKET_LEN))
            {
                LoggerManager.Warn($"ID {idtlt} Received \"{currentConnectionType}\" in an opening packet message with unexpected format");
                return false;
            }
            return true;
        }


        #endregion Verifiche su formato del pacchetto e versione firmware e bootloader
    }

    #endregion Bootloader

    public class CtzOpenSessionPacketProcessor
    {
        //Parametri di ingresso
        private readonly byte[] openSessionPacket;
        private readonly ContazNBIoTProtocol protocol;
        private readonly string idtlt;
        private readonly Costruttore cost;
        private readonly bool fwRunningCmdPresent;

        //Parametri di utilizzo, non necessariamente devono essere restituiti ala strategia
        private CtzVfInfo ctzVfInfo;
        private string protoVersionFromPacket;
        private string bootLoaderVersion;

        //Parametri di uscita (da restituire alla strategia)
        public string fwVersion { get; private set; }
        public CtzConnectionType connectionType { get; private set; }
        public CtzDeviceType deviceType { get; private set; } = CtzDeviceType.Unknown;
        public CtzDeviceProtocol deviceProtoType { get; private set; } = CtzDeviceProtocol.Unknown;
        public BootLoaderType bootLoaderType { get; private set; }
        public FwDownloadStartMode fwDownloadStartMode { get; private set; } = FwDownloadStartMode.Auto;
        public bool[] CheckResults { get; private set; } = new bool[] { true, true, true, true };


        public CtzOpenSessionPacketProcessor(byte[] openSessionPacket, ContazNBIoTProtocol protocol, string idtlt, Costruttore cost, bool fwRunningCmdPresent)
        {
            this.openSessionPacket = openSessionPacket;
            this.protocol = protocol;
            this.idtlt = idtlt;
            this.cost = cost;
            this.fwRunningCmdPresent = fwRunningCmdPresent;
        }

        public void ProcessOpeningSessionPacket()
        {
            ReadInfosFromPacket();
            PerformChecks();
        }

        private void ReadInfosFromPacket()
        {
            connectionType = protocol.getConnectionType(openSessionPacket);
            LoggerManager.Info($"ID {idtlt} Received \"{connectionType}\" type connection request");
            fwVersion = protocol.getFirmwareVersion(openSessionPacket);

            ctzVfInfo = CtzFwVersionExplorer.getInfoFromVF(fwVersion, idtlt);
            deviceType = ctzVfInfo.deviceType;
            deviceProtoType = ctzVfInfo.deviceProtoType;

            //Recupero le ultime info necessarie alla estrazione ed ai controlli
            protoVersionFromPacket = protocol.getProtocolVersion(openSessionPacket);
            bootLoaderVersion = protocol.getBootLoaderVersion(openSessionPacket);
            CtzSessionOpenPacketFormat packetFormat = protocol.getSessionOpenPacketFormat(openSessionPacket);

            //Lettura della versione di bootloader ed esecuzione dei controlli
            bootLoaderType = CtzBootLoaderManager.GetBootLoaderType(bootLoaderVersion, idtlt);
            fwDownloadStartMode = CtzBootLoaderManager.CheckFwDownloadStartMode(bootLoaderType, connectionType, fwRunningCmdPresent);
        }

        private void PerformChecks()
        {
            CheckResults[(int)StartError.VfInfo] = CtzVersionInfoCheck();

            CheckResults[(int)StartError.Protocol] = CtzBootLoaderManager.ProtocolAndBootLoaderCheck(openSessionPacket, deviceProtoType, bootLoaderType, fwRunningCmdPresent, ref protoVersionFromPacket, idtlt, ctzVfInfo.firmwareVersion, bootLoaderVersion);

            CheckResults[(int)StartError.Constructor] = CostruttoreCheck();

            //Check sulla versione di bootloader, sulla richiesta di connessione di tipo 3D
            //e sulla presenza di un comando di aggiornamento firmware in running
            CheckResults[(int)StartError.FwConnectionRequest] = CtzBootLoaderManager.CheckConnTypeAndFwCmdPresence(connectionType, fwRunningCmdPresent, idtlt);
            CheckResults[(int)StartError.FwConnectionRequest] &= CtzBootLoaderManager.CheckConnTypeAndBootloaderVersion(connectionType, bootLoaderType, idtlt, bootLoaderVersion);
            CheckResults[(int)StartError.FwConnectionRequest] &= CtzBootLoaderManager.CheckConnTypeAndMessageLength(connectionType, openSessionPacket.Length, idtlt);
        }

        private bool CtzVersionInfoCheck()
        {
            if (!ctzVfInfo.correct)
            {
                LoggerManager.Warn($"ID {idtlt} Can't get full information firmware version. \"{ctzVfInfo.firmwareVersion}\". Use \"{deviceType}\" device type and \"{deviceProtoType}\" protocol. ");
                return false;
            }
            return true;
        }

        private bool CostruttoreCheck()
        {
            //Se dalla versione firmware riesco a capire il tipo di device verifico che il costruttore
            //in anagrafica sia quello combacia con il tipo di apparato.
            if (((deviceType == CtzDeviceType.Hub) && (cost != Costruttore.CONTAZARA_HUB)) ||
                ((deviceType == CtzDeviceType.NbMeter) && (cost != Costruttore.CONTAZARA_NBMETER)) ||
                ((deviceType == CtzDeviceType.StaticMeter) && (cost != Costruttore.CONTAZARA_NBMETER)))
            {
                LoggerManager.Warn($"Id {idtlt} Device type mismatch: extracted device type is {deviceType} and registered device type is {cost}");
                //Segnalo un errore di costruttore che mi servirà per terminare la chiamata
                return false;
            }
            return true;
        }

    }

    public enum StartError
    {
        VfInfo = 0,
        Constructor = 1,
        Protocol = 2,
        FwConnectionRequest = 3
    }

    public enum FwDownloadStartMode
    {
        Auto,
        Continue,
        ForceRestart
    }

}

