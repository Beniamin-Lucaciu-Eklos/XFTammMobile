using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.Strategies.BaseStrategy;

namespace SACObjects.Communications.Strategies
{
    public class CtrCommandManager
    {
        protected readonly CtrBaseProtocol ctrBaseProtocol;
        protected readonly StrategyRegistryEnhanced anagrafica;
        protected readonly CtrDataManager ctrDataManager;
        protected readonly CommandsContainer availableCommands;
        public MdmCommandsToCtrObjectsConverter commandConverter;
        protected readonly Func<StrategyCommand, bool> IgnoreCondition;
        public CommandQueue? cmdQueue = null;
        public ProcedureData procedureData;
        public MeterCommunicationResult executeResult { get; protected set; } = MeterCommunicationResult.OK_OK;
        public Action<byte, byte[], IStrategyResult, string, StrategyCommand> ExecuteGetValue;
        public Action<byte[], char[]> fillCmdByteArray;


        public CtrCommandManager(CtrBaseProtocol ctrProtocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands, CtrDataManager ctrDataManager, Func<StrategyCommand, bool> IgnoreCondition)
        {
            this.ctrBaseProtocol = ctrProtocol;
            this.anagrafica = anagrafica;
            this.availableCommands = commands;
            this.ctrDataManager = ctrDataManager;
            this.IgnoreCondition = IgnoreCondition;
            procedureData = new ProcedureData();
            fillCmdByteArray = MyFillCmdByteArray;
        }

        public virtual void SendCommands(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            sr.Bookmark = BookMarks.Commands;
            //LoggerManager.Debug($"ID {anagrafica.IDTLT} - La coda News contiene {availableCommands.News.Count} comandi");
            //LoggerManager.Debug($"ID {anagrafica.IDTLT} - La coda Runnings contiene {availableCommands.Runnings.Count} comandi");

            //Controllo che non ci siano comandi non CTR tra i News (quelli Runnings hanno già superato il test)
            List<StrategyCommand> NOCTRCommands = commandConverter.ExtractNoCtrCommands(availableCommands.News);
            ResultsNotAdmittedCommands(sr, NOCTRCommands, "Not a CTR command");

            List<StrategyCommand> failedCommands = commandConverter.TranslateToCtrCommandList(availableCommands.News);
            ResultsNotAdmittedCommands(sr, failedCommands, "Failed CTR encoding");
            _ = commandConverter.TranslateToCtrCommandList(availableCommands.Runnings);

            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Gestione Write ed Execute");
            GroupAndSendCommandsAndExecute(byChannel, passw, sr, ref bResultFilled, availableCommands.News.Where(sc => !IgnoreCondition(sc)).ToList(), BaseStrategy.CommandQueue.Inbox);
            GroupAndSendCommandsAndExecute(byChannel, passw, sr, ref bResultFilled, availableCommands.Runnings, BaseStrategy.CommandQueue.Running);

            LoggerManager.Debug($"ID {anagrafica.IDTLT}: Gestione Procedure commands");
            //In realtà la Ignore Condition è nata per il comando valvola che non è un procedure command.
            //Quindi qui non sarebbe necessario applicarla. 
            GroupAndSendProcedureCommands(byChannel, passw, sr, availableCommands.News.Where(sc => !IgnoreCondition(sc)).ToList(), BaseStrategy.CommandQueue.Inbox);
            GroupAndSendProcedureCommands(byChannel, passw, sr, availableCommands.Runnings, BaseStrategy.CommandQueue.Running);

            //Prima di chiamare il SetResult ripristino i comandi che avevo precedentemente tolto
            availableCommands.News.AddRange(NOCTRCommands);
            availableCommands.SetResult(sr.CommandResults);
        }

        /// <summary>
        /// I comandi NO CTR vengono inseriti tra i CommandResult per aggiornare il DB e cancellati da Redid tolti da Redis
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="KPDR"></param>
        /// <param name="NOCTRCommands"></param>
        public void ResultsNotAdmittedCommands(IStrategyResult sr, List<StrategyCommand> NOCTRCommands, string failureReason)
        {
            if (NOCTRCommands.Any())
            {
                foreach (StrategyCommand sc in NOCTRCommands)
                {
                    MeterCommandResult mcr = new MeterCommandResult();
                    mcr.DataExe = DateTime.Now;   //<--- Qui andrebbe inserita l'ora espressa nella TimeZone del dispositivo (RemoteTime)
                    mcr.Ticket = sc.Ticket;
                    mcr.Esito = StatoComando.Ko;
                    mcr.FailureRson = failureReason;
                    sr.CommandResults.Add(mcr);
                }

                availableCommands.News.RemoveAll(comm => NOCTRCommands.Contains(comm));
            }
        }

        protected virtual void GroupAndSendCommandsAndExecute(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled, List<StrategyCommand> commands, BaseStrategy.CommandQueue queue)
        {
            LoggerManager.Warn("Base method was called");
        }

        protected virtual void GroupAndSendProcedureCommands(byte byChannel, byte[] passw, IStrategyResult sr, List<StrategyCommand> commands, BaseStrategy.CommandQueue queue)
        {
            LoggerManager.Warn("Base method was called");
        }

        protected virtual bool isAProcedureCommand(StrategyCommand sc)
        {
            return (sc.Command == CommandName.Download) || (sc.Command == CommandName.GetValue);
        }

        protected virtual bool GetFirmwareDownloadData(StrategyCommand command, FirmwareDownloadData firmwareDownloadData, IStrategyResult sr)
        {
            //Formato del comando firmware:
            //filename;CIA;VF;identify;data di attivazione(anno/mese/giorno)

            firmwareDownloadData.DataReset();
            firmwareDownloadData.mcr.Ticket = command.Ticket;
            firmwareDownloadData.mcr.DataExe = ctrDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);

            int index = 0;
            string[] valueParts = command.Value.Split(';');

            firmwareDownloadData.firmwareFileName = valueParts[index++];
            if (string.IsNullOrEmpty(firmwareDownloadData.firmwareFileName))
            {
                return false;
            }

            char[] ciaCharArray = valueParts[index++].ToCharArray();
            if (ciaCharArray.Length > 5)
            {
                return false;
            }
            fillCmdByteArray(firmwareDownloadData.cia, ciaCharArray);

            char[] vfCharArray = valueParts[index++].ToCharArray();
            if (vfCharArray.Length > 6)
            {
                return false;
            }
            fillCmdByteArray(firmwareDownloadData.vf, vfCharArray);

            //Identify
            bool identifyParsed = GetIdentify(valueParts[index++], firmwareDownloadData);
            if (!identifyParsed)
                return false;

            //anno della data di attivazione
            string[] actDateParts = valueParts[index].Split('/');
            for (int i = 0; i < actDateParts.Length; i++)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: actDateParts[{i}] = {actDateParts[i]}");
            }
            int year = 0;
            if (!int.TryParse(actDateParts[2], out year))
            {
                return false;
            }
            firmwareDownloadData.activationDate[0] = (byte)(year - 2000);

            //mese della data di attivazione
            byte month = 0;
            if (!byte.TryParse(actDateParts[1], out month))
            {
                return false;
            }
            firmwareDownloadData.activationDate[1] = month;

            //giorno della data di attivazione
            byte day = 0;
            if (!byte.TryParse(actDateParts[0], out day))
            {
                return false;
            }
            firmwareDownloadData.activationDate[2] = day;

            //Inserisco una durata di default. Sovrascrivibile nelle classi derivate.
            firmwareDownloadData.Durata = new byte[2] { 0xFF, 0xFF };

            LoggerManager.Debug($"ID {anagrafica.IDTLT} class device: {sr.MeterInfo.CAP}");

            if (sr.MeterInfo.CAP == "AA2")
            {
                bool populated = PopulateAuthenticationData(firmwareDownloadData);
                if (populated)
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Authentication Data for firmware upgrade correctly populated");
                else
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error in populating authentication Data for firmware upgrade");
                return populated;
            }

            return true;
        }

        protected virtual bool GetIdentify(string identifyString, FirmwareDownloadData firmwareDownloadData)
        {
            //Controlli
            if (string.IsNullOrEmpty(identifyString))
                return false;

            string[] identifyParts = identifyString.Split('.');
            if (identifyParts == null)
                return false;

            if ((identifyParts.Length < 4) || (identifyParts.Length > 6))
                return false;


            //Leggo la identify
            bool parsed = true;
            byte[] identify = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                parsed = parsed && byte.TryParse(identifyParts[i], out identify[i]);
            }

            if (!parsed)
            {
                return false;
            }
            Array.Copy(identify, firmwareDownloadData.identify, 4);

            return true;
        }

        private bool PopulateAuthenticationData(FirmwareDownloadData firmwareDownloadData)
        {
            //Attenzione!! qui mi era venuta la tentazione di scegliere la chiave random, me è meglio di no.
            //La chiave deve essere legata all'apparato o al firmware perchè se devo popolare la 
            //firmwareDownloadData più volte durante uno scaricamento del firmware, è bene che la 
            //chiave ed il mac calcolati siano gli stessi ogni volta.
            //Per adesso scelgo di prendere la chiave di cifratura dal file stesso. 
            //Come chiave prendo i bytes del file dal 100 al 115
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - firmwareDownloadData.firmwareFileName: {firmwareDownloadData.firmwareFileName}");
            try
            {
                byte[] key;
                int readResult = availableCommands.FirmwareCache.Read(firmwareDownloadData.firmwareFileName, 100, 16, out key);
                if (readResult != 0)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareDownloadData.firmwareFileName} [error code {readResult}] Transfer aborted");
                    return false;
                }

                long size = availableCommands.FirmwareCache.GetSize(firmwareDownloadData.firmwareFileName);

                byte[] firmware;
                readResult = availableCommands.FirmwareCache.Read(firmwareDownloadData.firmwareFileName, 0, (uint)size, out firmware);
                if (readResult != 0)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareDownloadData.firmwareFileName} [error code {readResult}] Transfer aborted");
                    return false;
                }

                //Calcolo il MAC del file
                byte[] mac = AES_CMAC.Calcola(key, firmware);

                firmwareDownloadData.Key = key;
                firmwareDownloadData.MAC = mac;

                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Filename: {firmwareDownloadData.firmwareFileName}  Key: {StringByteHelper.ByteArrayToString(key)} MAC: {StringByteHelper.ByteArrayToString(mac)}");
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Exception un populating authentication data: {e.Message}  Key: {e.StackTrace}");
                return false;
            }
            return true;
        }

        public void MyFillCmdByteArray(byte[] byteArray, char[] charArray)
        {
            for (int i = 0; i < byteArray.Length; i++)
            {
                byteArray[i] = i < charArray.Length ? Convert.ToByte(charArray[i]) : Convert.ToByte(' ');
            }
        }
    }

    #region Conversione comandi: da MDMCommand ad oggetti CTR

    //Era protected: messo pubblico per metodo di test
    public class MdmCommandsToCtrObjectsConverter
    {
        protected static MdmCommand[] CtrCommands;

        //Array di comandi ammessi e rifiutati delle singole strategie.
        //Per accettare o rifiutare un comando inserirlo qui
        public MdmCommand[] MyAdmittedCtrCommands { get; set; } = new MdmCommand[] { };
        public MdmCommand[] MyForbittenCtrCommands { get; set; } = new MdmCommand[] { };

        public virtual void CreateCtrCommandsArray()
        {
            if (CtrCommands == null)
                CtrCommands = new MdmCommand[] { MdmCommand.AIRDENSITY, MdmCommand.AUTOCONNECT, MdmCommand.CH4C, MdmCommand.CO2C, MdmCommand.COC,
                MdmCommand.DISCONNECT_CONTROL, MdmCommand.Download, MdmCommand.Firmware, MdmCommand.FRMW, MdmCommand.GASDENSITY, MdmCommand.H2C,
                MdmCommand.H2C, MdmCommand.INPUTPULSEWEIGHT, MdmCommand.N2C, MdmCommand.PCS, MdmCommand.PDR, MdmCommand.RELDENSITY, MdmCommand.RIFTEL10,
                MdmCommand.RIFTEL20, MdmCommand.WAKEUP1, MdmCommand.GPRSAPN, MdmCommand.RILT, MdmCommand.OFG, MdmCommand.GASPARAMS, MdmCommand.DOUT_WRITE };
        }

        protected virtual CtrCommandObjectInfo CmdDecode(StrategyCommand sc)
        {
            if (!Enum.TryParse(sc.Key, out MdmCommand mdmCmd))
            {
                LoggerManager.Warn($"Invalid CTR command {sc.Key}");
                return null;
            }

            switch (mdmCmd)
            {
                case MdmCommand.AIRDENSITY:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.AIRDENSITY);

                case MdmCommand.AUTOCONNECT:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.InboundDataCommunicationParameters);

                case MdmCommand.CH4C:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.CH4C);

                case MdmCommand.CO2C:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.CO2C);

                case MdmCommand.COC:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.COC);

                case MdmCommand.DISCONNECT_CONTROL:
                    return new CtrCommandObjectInfo(CommandName.ExecuteFunction, CtrObj.ValveCommand);

                case MdmCommand.Download:
                case MdmCommand.Firmware:
                case MdmCommand.FRMW:
                    return new CtrCommandObjectInfo(CommandName.Download, MdmCommand.Firmware.ToString());

                case MdmCommand.GASDENSITY:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.GASDENSITY);

                case MdmCommand.H2C:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.H2C);

                case MdmCommand.INPUTPULSEWEIGHT:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.Imp_Vm);  //Oppure CTRObj.Imp_Vbs

                case MdmCommand.N2C:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.N2C);

                case MdmCommand.PCS:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.PCS_i_V8);

                case MdmCommand.PDR:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.Pdr);

                case MdmCommand.RELDENSITY:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.RELDENSITY);

                case MdmCommand.RIFTEL10:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.RifTelSAC1);

                case MdmCommand.RIFTEL20:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.RifTelSAC2);

                case MdmCommand.WAKEUP1:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.InboundDataCommunicationParameters);

                case MdmCommand.GPRSAPN:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.GRPS_DCE1);

                case MdmCommand.RILT:    //Parametrizzare? 
                    return new CtrCommandObjectInfo(CommandName.GetValue, MdmCommand.RILT.ToString());

                //case MdmCommand.DownloadReset:
                //    return new CTRCommandObjectInfo(CommandName.Download, "Reset");

                case MdmCommand.OFG:
                    return new CtrCommandObjectInfo(CommandName.SetValue, CtrObj.OFG);

                case MdmCommand.GASPARAMS:    //Parametrizzare? 
                    return new CtrCommandObjectInfo(CommandName.SetValue,
                            new CtrObj[] { CtrObj.CO2C, CtrObj.H2C, CtrObj.N2C, CtrObj.COC, CtrObj.CH4C, CtrObj.PCS_i_V8, CtrObj.RELDENSITY, CtrObj.AIRDENSITY, CtrObj.GASDENSITY });

                case MdmCommand.DOUT_WRITE:
                    return CreateCtrCommandObjectInfoForDoWrite(sc);

                default:
                    LoggerManager.Warn($"Invalid CTR command {sc.Key}");
                    return null;
            }
        }

        public virtual CtrCommandObjectInfo CreateCtrCommandObjectInfoForDoWrite(StrategyCommand sc)
        {
            if (!Enum.TryParse(sc.Key, out MdmCommand mdmCmd))
            {
                LoggerManager.Warn($"Invalid CTR command {sc.Key}");
                return null;
            }

            if (mdmCmd != MdmCommand.DOUT_WRITE)
            {
                LoggerManager.Warn($"Invalid command type {mdmCmd}");
                return null;
            }

            string[] values = sc.Value.Split(';');

            if (values.Length != 2)
            {
                LoggerManager.Warn($"Command {mdmCmd}: numb of arguments: {values.Length} expected 2");
                return null;
            }

            if (!byte.TryParse(values[0], out byte DoutNumber))
            {
                LoggerManager.Warn($"Invalid value {values[0]}: for Digital Out number");
                return null;
            }

            if (!CheckStatusArgument(values[1]))
            {
                LoggerManager.Warn($"Invalid value {values[1]}: for Digital Out status");
                return null;
            }


            //Qui si fa la mappatura vera e propria si deve customizzare solo questa perte
            return GetCtrCommandObjectInfoForDoWrite(DoutNumber);
        }

        //Per adesso gestisco "0" "1" "ON" "OFF"
        //Se anche il valore della stringa di comando può variare a secondo del meter a cui è
        //destinato posso fare l'override di questo metodo nei vari MDMCommandsToCTRObjectsConverter 
        protected virtual bool CheckStatusArgument(string argument)
        {
            bool retVal = false;
            if (byte.TryParse(argument, out byte tmpStatus))
            {
                if ((tmpStatus == 0) || (tmpStatus == 1))
                    retVal = true;
            }
            else
            {
                string lowerArgument = argument.ToLower();
                if ((lowerArgument == "on") || (lowerArgument == "off"))
                    retVal = true;
            }
            return retVal;
        }


        public virtual CtrCommandObjectInfo GetCtrCommandObjectInfoForDoWrite(byte DoutNumber)
        {
            LoggerManager.Warn("Base method was called");
            return null;
        }

        protected void TranslateToCtrCommand(StrategyCommand sc, List<StrategyCommand> commandsToAdd, List<StrategyCommand> commandsToRemove, List<StrategyCommand> commandsNotOk)
        {
            //Se è già un comando accettabile dal CTR non lo traduco
            if (CtrObjVal.TryParseObjectId(sc.Key, out _))
                return;

            CtrCommandObjectInfo cmdObjInfo = CmdDecode(sc);
            if (cmdObjInfo == null)
            {
                commandsToRemove.Add(sc);
                commandsNotOk.Add(sc);
                return;
            }

            sc.Command = cmdObjInfo.commandName;
            if (cmdObjInfo.objectsNames.Length == 1)
            {
                sc.Key = cmdObjInfo.objectsNames[0];
            }
            else
            {
                char splitChar = sc.Value.Contains('-') ? '-' : ';';
                //Questo per i comandi che settano più di un parametro con un comando solo
                string[] values = sc.Value.Split(splitChar);
                if (values.Length != cmdObjInfo.objectsNames.Length)
                {
                    //Errore. Il numero di valori da settare è diverso da quello degli oggetti. 
                    //L'errore potrebbe essere nella formattazione del comando o nel dizionario
                    throw new FormatException("Values number mismatch");
                }
                Translate(sc, cmdObjInfo, values, commandsToAdd, commandsToRemove);
            }
        }

        private static void Translate(StrategyCommand sc, CtrCommandObjectInfo cmdObjInfo, string[] values, List<StrategyCommand> commandsToAdd, List<StrategyCommand> commandsToRemove)
        {
            for (int i = 0; i < cmdObjInfo.objectsNames.Length; i++)
            {
                //Aggiungo solo i comandi per quelli oggetti il cui valore è presente nell'array
                if (!string.IsNullOrEmpty(values[i]))
                {
                    StrategyCommand scToAdd = new StrategyCommand
                    {
                        Ticket = sc.Ticket,
                        DataRichiesta = sc.DataRichiesta,
                        Command = cmdObjInfo.commandName,
                        Key = cmdObjInfo.objectsNames[i],
                        Value = values[i]
                    };
                    commandsToAdd.Add(scToAdd);
                    if (!commandsToRemove.Contains(sc))
                    {
                        commandsToRemove.Add(sc);
                    }
                }
            }
        }

        public virtual List<StrategyCommand> TranslateToCtrCommandList(List<StrategyCommand> commands)
        {
            List<StrategyCommand> commandsToAdd = new List<StrategyCommand>();
            List<StrategyCommand> commandsToRemove = new List<StrategyCommand>();
            List<StrategyCommand> commandsNotOk = new List<StrategyCommand>();
            foreach (StrategyCommand command in commands)
            {
                TranslateToCtrCommand(command, commandsToAdd, commandsToRemove, commandsNotOk);
            }

            foreach (StrategyCommand cmd in commandsNotOk)
                LoggerManager.Warn($"CTR Decode failure for command {cmd.Ticket} {cmd.Command} {cmd.Key} {cmd.Value}");

            if (commandsToRemove.Count > 0)
            {
                commands.RemoveAll(comm => commandsToRemove.Contains(comm));
            }
            if (commandsToAdd.Count > 0)
            {
                commands.AddRange(commandsToAdd);
            }

            return commandsNotOk;
        }

        public List<StrategyCommand> GetSinglePacketCommands(List<StrategyCommand> ctrCmmands)
        {
            return ctrCmmands.Where(c => !string.IsNullOrEmpty(c.Key)).ToList();
        }

        public List<StrategyCommand> GetProcedureCommands(List<StrategyCommand> ctrCmmands)
        {
            return ctrCmmands.Where(c => string.IsNullOrEmpty(c.Key)).ToList();
        }

        public virtual List<StrategyCommand> ExtractNoCtrCommands(List<StrategyCommand> Commands)
        {
            CtrObj ctrObject;
            List<StrategyCommand> NoCtrCommands = new List<StrategyCommand>();
            foreach (StrategyCommand sc in Commands)
            {
                try
                {
                    //Se è già un comando accettabile dal CTR non rimuovo e non lo traduco
                    if (CtrObjVal.TryParseObjectId(sc.Key, out ctrObject))
                        continue;

                    CreateCtrCommandsArray();
                    MdmCommand mdmCmd = (MdmCommand)Enum.Parse(typeof(MdmCommand), sc.Key);

                    //1) Se il comando non è uno di quelli accettabili per il CTR e non è nemmeno
                    //   uno di quelli accettabili per la mia strategia lo rifiuto
                    //2) Se il comando sarebbe accettabile per il CTR, ma la mia strategia lo deve
                    //   rifiutare lo rifiuto 
                    if (((!CtrCommands.Contains(mdmCmd)) && (!MyAdmittedCtrCommands.Contains(mdmCmd)))
                        || (MyForbittenCtrCommands.Contains(mdmCmd)))
                        NoCtrCommands.Add(sc);
                }
                catch
                {
                    NoCtrCommands.Add(sc);
                }
            }

            foreach (StrategyCommand cmd in NoCtrCommands)
                LoggerManager.Warn($"Invalid CTR command {cmd.Ticket} {cmd.Command} {cmd.Key} {cmd.Value}");

            return NoCtrCommands;
        }
    }

    public class CtrCommandObjectInfo
    {
        public CommandName commandName;
        public string[] objectsNames = null;

        public CtrCommandObjectInfo(CommandName cmdName, string cmdObject)
        {
            commandName = cmdName;
            this.objectsNames = new string[1] { cmdObject };
        }

        public CtrCommandObjectInfo(CommandName cmdName, CtrObj obj)
        {
            commandName = cmdName;
            objectsNames = new string[1];
            objectsNames[0] = CtrObjVal.ConvertObjectIdToString(obj);
        }

        public CtrCommandObjectInfo(CommandName cmdName, CtrObj[] objs)
        {
            commandName = cmdName;
            if (objs != null)
            {
                objectsNames = new string[objs.Length];
                for (int i = 0; i < objs.Length; i++)
                {
                    objectsNames[i] = CtrObjVal.ConvertObjectIdToString(objs[i]);
                }
            }
        }
    }

    public class ProcedureData
    {
        public FirmwareDownloadData firmwareDownloadData;

        public ProcedureData()
        {
            firmwareDownloadData = new FirmwareDownloadData();
        }
    }

    public class FirmwareDownloadData
    {
        public String firmwareFileName = string.Empty;
        public byte[] cia;  //Codice identificativo apparato
        public byte[] vf;   //Versione firmware
        public byte[] identify;  //Identificativo del firmware
        public byte[] activationDate;  //Data di attivazione
        public byte[] Key;  //Chiave che deve essere passata al Meter con il comando F_PDL
        public byte[] MAC;  //MAC che deve essere passato al Meter con il comando F_PDL
        public byte[] Durata;  //Durata della chiave in ore. Deve essere passata al Meter con il comando F_PDL
        public byte[] CRC;  //Il CRC da inviare per la validazione del firmware (Solo per CPL)
        public int totalSegments = 0;
        public int downloadedSegments = 0;

        //viene aggiornato per adessso solo nel metodo checkDwldStatusBeforeDwld, ma può 
        //servire anche dopo per fermare il download sulla base dell'esito del comando o altro
        public bool canProceed = false;

        public MeterCommandResult mcr;

        public FirmwareDownloadData()
        {
            Initialize();
        }

        public void DataReset()
        {
            Initialize();
        }

        private void Initialize()
        {
            firmwareFileName = string.Empty;
            totalSegments = 0;
            downloadedSegments = 0;

            cia = new byte[5];
            vf = new byte[6];
            identify = new byte[4];
            activationDate = new byte[3];
            Key = new byte[16];
            MAC = new byte[16];
            Durata = new byte[2];
            CRC = new byte[2];

            mcr = new MeterCommandResult();
            mcr.Esito = StatoComando.Ko; //Sarebbe inutile perchè è il primo valore dell'enumerato.
        }


        public void Dump()
        {
            LoggerManager.Debug($"firmwareFileName: {firmwareFileName}");
            LoggerManager.Debug($"cia: {LogHelper.HexFormat(cia)}");
            LoggerManager.Debug($"vf: {LogHelper.HexFormat(vf)}");
            LoggerManager.Debug($"identify: {LogHelper.HexFormat(identify)}");
            LoggerManager.Debug($"activationDate: {LogHelper.HexFormat(activationDate)}");
            LoggerManager.Debug($"Key: {LogHelper.HexFormat(Key)}");
            LoggerManager.Debug($"MAC: {LogHelper.HexFormat(MAC)}");
            LoggerManager.Debug($"Durata: {LogHelper.HexFormat(Durata)}");
            LoggerManager.Debug($"CRC: {LogHelper.HexFormat(CRC)}");
        }
    }

    #endregion
}
