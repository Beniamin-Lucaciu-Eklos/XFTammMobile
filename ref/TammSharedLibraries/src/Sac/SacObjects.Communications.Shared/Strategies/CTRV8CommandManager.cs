using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8CommandManager : CtrCommandManager
    {
        public Action<byte, byte[], IStrategyResult, List<StrategyCommand>> customPreprocessCommands;
        public Func<string, string> ChooseSeal;
        public Action<byte, byte[], IStrategyResult> SendFirmware;
        public Action sendFirmwareDownloadReset;
        public Func<GeneralPacket, byte, (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus)> SendWriteExecutePacket;

        public byte byChannel = 1;

        public CtrV8CommandManager(CtrBaseProtocol ctrProtocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands, CtrDataManager ctrDataManager, Func<StrategyCommand, bool> IgnoreCondition) : base(ctrProtocol, anagrafica, commands, ctrDataManager, IgnoreCondition)
        {
            commandConverter = new MdmCommandsToCtrObjectsConverter();

            //Inizializzo con metodi vuoti.
            customPreprocessCommands = DummyCustomPreprocessCommands;
            ChooseSeal = DummyChooseSeal;
            SendFirmware = DummySendFirmware;
            sendFirmwareDownloadReset = DummySendFirmwareDownloadReset;
            SendWriteExecutePacket = DummySendWriteExecutePacket;
        }

        protected override void GroupAndSendCommandsAndExecute(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled, List<StrategyCommand> commands, BaseStrategy.CommandQueue queue)
        {
            Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> cmdsDictionary = GroupCommandsAndExecute(byChannel, passw, sr, ref bResultFilled, commands, queue);
            SendCommandsAndExecute(cmdsDictionary, sr);
            bResultFilled = true;
        }

        public virtual Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> GroupCommandsAndExecute(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled, List<StrategyCommand> commands, BaseStrategy.CommandQueue queue)
        {
            Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> cmdsDictionary = new Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)>();
            cmdQueue = queue;

            List<StrategyCommand> commandsAndSeals = AddSealCommands(commands);
            List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commandsAndSeals);
            foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
            {
                MeterCommandResult mcr = new MeterCommandResult();
                mcr.DataExe = ctrDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                mcr.Ticket = commandsGroup.Ticket;
                mcr.Esito = StatoComando.InProgress;

                List<CtrV8Command> commandsDataList = null;
                StatoComando tmpEsito = StatoComando.Ok;
                //Indica se nella lista dei comandi associati al ticket c'è un comando di valvola e fa un controllo sulla data.
                bool isValveCmdPresent = IsValveCommandPresent(commandsGroup);

                if (isValveCmdPresent)
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Comando valvola presente");

                try
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Ci sono {commandsGroup.Commands.Count} comandi per il ticket {commandsGroup.Ticket}", sr.IDTLT);
                    customPreprocessCommands(byChannel, passw, sr, commands);
                    //Il comando APN ha lunghezza fissa, quindi non ci sarebbe bisogno di spostarlo per ultimo. 
                    //Tuttavia il comando è lungo, e se lo sposto per ultimo posso gestire più comandi brevi in un solo pacchetto.
                    commandsGroup.moveAPNCommandToEnd();

                    //Se non c'è nessun comando per questo ticket dichiaro il ticket fallito e vado al prossimo
                    mcr.Esito = commandsGroup.Commands.Count > 0 ? StatoComando.InProgress : StatoComando.Ko;
                    if (mcr.Esito == StatoComando.Ko)
                    {
                        sr.CommandResults.Add(mcr);
                        continue;
                    }

                    tmpEsito = mcr.Esito;
                    commandsDataList = GetCommandsDataListFromCommands(commandsGroup.Commands, ref tmpEsito);
                    mcr.Esito = tmpEsito;
                    //Se mcr.esito è ko allora ho avuto errori nella creazione dei pacchetti per questo ticket.
                    //Il comando è fallito, interrompo l'esecuzione del ticket e proseguo con il ticket successivo.

                    //Il metodo GetCommandsDataListFromCommands no restituisce mai una lista null, quindi il controllo
                    //potrebbe essere omesso. Lo lascio perchè commandsDataList viene inizializzata a null fuori dal try.
                    if ((mcr.Esito == StatoComando.Ko) || (commandsDataList == null))
                    {
                        sr.CommandResults.Add(mcr);
                        continue;
                    }

                    //La lista dei pacchetti da mandare per i comandi del ticket non può essere null.
                    //Al massimo può essere vuota. Se è vuota significa che in questo ticket non ci sono
                    //comandi di tipo write o execute, ma solo comandi di provedura (download del firmware).
                    //In tal caso passo al ticket successivo senza fare niente.
                    if (commandsDataList.Count == 0)
                        break;
                }
                catch (Exception)
                {
                    //Se ho una eccezione in questa prima fase dichiaro fallito il comando
                    mcr.Esito = StatoComando.Ko;
                    sr.CommandResults.Add(mcr);
                    continue;
                }
                cmdsDictionary.Add(commandsGroup.Ticket, (commandsDataList, mcr, isValveCmdPresent));
            }
            bResultFilled = true; //Non è sempre vero
            return cmdsDictionary;
        }

        protected virtual bool IsValveCommandPresent(TicketStrategyCommandsCouple commandsGroup)
        {
            return commandsGroup.Commands.Any(sc => CheckValveCommand(sc));
        }

        protected virtual bool CheckValveCommand(StrategyCommand sc)
        {
            if (sc == null)
                return false;

            if (sc.Key != "11.2.0")
                return false;

            if (string.IsNullOrEmpty(sc.Value))
                return false;

            string dateTimeString = sc.Value.Split(';')[2];

            //Se la seconda data non c'è il comando è accettabile
            if (string.IsNullOrEmpty(dateTimeString))
                return true;

            //Se la seconda data c'è ma non è formattata correttamente non è accettabile
            DateTime? dateTime = DateTime.MinValue;

            try
            {
                dateTime = SACUtils.UnpackDateTime(dateTimeString);
            }
            catch (Exception)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Eccezione nella estrazione della data: valore {dateTimeString} non valido");
                return false;
            }

            return dateTime.Value < DateTime.Now;
        }


        private void SendCommandsAndExecute(Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> cmdsDictionary, IStrategyResult sr)
        {
            StatoComando tmpEsito = StatoComando.Ok;

            foreach (KeyValuePair<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> kvp in cmdsDictionary)
            {
                foreach (CtrV8Command commandData in kvp.Value.cmdList)
                {
                    tmpEsito = kvp.Value.mcr.Esito;
                    try
                    {
                        (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) sendResult = SendWriteExecutePacket(commandData.packetData, byChannel);
                        executeResult = sendResult.CommunicRes;
                        CtrBaseStrategy.UpdateStatoComando(sendResult, ref tmpEsito);
                    }
                    catch (Exception)
                    {
                        executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                    }

                    //Adesso tmpEsito può valere OK o KO.
                    //Se tmpEsito è ko allora ho avuto un errore durante l'invio del pacchetto.
                    //Non è un errore di comunicazione. Il meter ha risposto NACK o con un pacchetto non atteso quindi 
                    //il comando è fallito e non ha senso inviare gli altri pacchetti del ticket. Esco dal ciclo.

                    //Se executeResult non è OK allora  ho avuto un errore di comunicazione durante l'invio dei pacchetti 
                    //del ticket. La comunicazione col meter è compromessa, non ha senso continuare ad inviare pacchetti, 
                    //perciò esco dal ciclo. L'esito del comando è già stato fissato e non lo tocco.
                    //In realtà il controllo sulla executeResult l'ho già fatto a monte, dentro la UpdateStatoComando
                    if ((tmpEsito == StatoComando.Ko) || (executeResult != MeterCommunicationResult.OK_OK))
                    {
                        kvp.Value.mcr.Esito = StatoComando.Ko;
                        sr.CommandResults.Add(kvp.Value.mcr);
                        break;
                    }
                }

                //A questo punto mcr.Esito può valere KO o InProgress.
                //Se vale InProgress vuol dire che ho finito il ciclo interno senza errori.
                //La creazione e l'invio di tutti i pacchetti necessari ad eseguire tutti i comandi associati al ticket
                //è andato a bun fine.
                //Se mcr.Esito vale InProgress significa che ancora non l'ho aggiuto alla lista dei comandi eseguiti.
                //Gli cambio il valore e lo aggiungo.
                if (kvp.Value.mcr.Esito == StatoComando.InProgress)
                {
                    kvp.Value.mcr.Esito = StatoComando.Ok;
                    //Qui se voglio richiedere lo stato della valvola solo nel caso in cui il comando sia andato a buon fine
                    if (kvp.Value.valvePresent)
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} Comando valvola presente ed andato a buon fine");
                        sr.ComunicInfo.informations = sr.ComunicInfo.parameters = ComInfo.PeriodicDataRead.Booked;
                    }
                    sr.CommandResults.Add(kvp.Value.mcr);
                }

                //Se durante l'invio dei pacchetti di un ticket ho avuto un errore di comunicazione ho interrotto l'invio dei
                //pacchetti e sono uscito dal foreach perchè la comunicazione col meter è compromessa.
                //Ho anche dichiarato l'esito del comando KO e l'ho aggiunto alla lista dei risultati dei comandi.
                //Ma dal momento che c'è stato un errore di comunicazione non devo processare i ticket restanti quindi esco 
                //anche dal foreach che cicla sui ticket.
                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    break;
                }
            }
        }

        protected override void GroupAndSendProcedureCommands(byte byChannel, byte[] passw, IStrategyResult sr, List<StrategyCommand> commands, BaseStrategy.CommandQueue queue)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo");
                return;
            }
            LoggerManager.Debug($"ID {sr.IDTLT}: La coda {queue} contiene {commands.Count} comandi");
            cmdQueue = queue;

            //Questa e' una lista di liste di comandi: ogni lista di comandi e' associata ad un ticket
            List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands);
            foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} gruppo di comandi con ticket {commandsGroup.Ticket}");
                //Per ogni ticket potrei verificare che siano tutti comandi di procedura

                foreach (StrategyCommand command in commandsGroup.Commands)
                {
                    if (isAProcedureCommand(command))
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} Comando da processare Ticket: {command.Ticket} Key: {command.Key} Value: {command.Value} CommandName: {command.Command}");

                    switch (command.Command)
                    {
                        case CommandName.Download:

                            if (command.Key == "DownloadReset")
                            {
                                sendFirmwareDownloadReset();
                                break;
                            }

                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Download del firmware.");
                            //Esecuzione del download
                            if (GetFirmwareDownloadData(command, procedureData.firmwareDownloadData, sr))
                            {
                                LoggerManager.Debug($"ID {anagrafica.IDTLT} firmwareFileName: {procedureData.firmwareDownloadData.firmwareFileName} devo fare il download");
                                SendFirmware(byChannel, passw, sr);
                                LoggerManager.Debug($"ID {anagrafica.IDTLT} risultato del download: procedureData.firmwareDownloadData.mcr.Esito: {procedureData.firmwareDownloadData.mcr.Esito}");
                                if (procedureData.firmwareDownloadData.mcr.Esito == StatoComando.Ok)
                                {
                                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Sequenza di download riuscita: procedureData.firmwareDownloadData.mcr.Esito {procedureData.firmwareDownloadData.mcr.Esito}");
                                }
                                else if (procedureData.firmwareDownloadData.mcr.Esito == StatoComando.Ko)
                                {
                                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Sequenza di download fallita: procedureData.firmwareDownloadData.mcr.Esito {procedureData.firmwareDownloadData.mcr.Esito}");
                                }
                                else if (procedureData.firmwareDownloadData.mcr.Esito == StatoComando.InProgress)
                                {
                                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Sequenza di download non ancora terminata: procedureData.firmwareDownloadData.mcr.Esito: {procedureData.firmwareDownloadData.mcr.Esito}");
                                }
                                else
                                {
                                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Errore: esito non previsto: procedureData.firmwareDownloadData.mcr.Esito: {procedureData.firmwareDownloadData.mcr.Esito}");
                                }
                            }
                            else
                            {
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            }
                            sr.CommandResults.Add(procedureData.firmwareDownloadData.mcr);
                            break;

                        case CommandName.GetValue:
                            ExecuteGetValue(byChannel, passw, sr, anagrafica.IDTLT, command);
                            break;

                        default:
                            //LoggerManager.Debug($"ID {anagrafica.IDTLT} Tipo di comando non gestito qui");
                            break;
                    }
                }
            }
        }


        //1) Tutti i comandi della lista sono di tipo execute o write.
        //2) Devo accorpare il piu' possibile tutti i comandi write register in un solo comando
        //La lista restituita non è null. Se non ci sono comandi di tipo write o execute è vuota.
        protected virtual List<CtrV8Command> GetCommandsDataListFromCommands(List<StrategyCommand> commands, ref StatoComando esito)
        {
            List<CtrV8Command> commandsDataList = new List<CtrV8Command>();

            //Aggiungo tutti i comandi di write. Li metto tutti insieme così posso inserire più oggetti in una sola trama.
            List<StrategyCommand> tmpCmdList = commands.Where(c => c.Command == CommandName.SetValue).ToList();
            List<CtrV8Command> writeCmdList = GetWriteCommandList(tmpCmdList, ref esito);
            if ((writeCmdList == null) || (esito == StatoComando.Ko))
            {
                return null;
            }
            commandsDataList.AddRange(writeCmdList);

            //Aggiungo tutti i comandi execute.
            tmpCmdList = commands.Where(c => c.Command == CommandName.ExecuteFunction).ToList();
            List<CtrV8Command> executeCmdList = GetExecuteCommandList(tmpCmdList, ref esito);
            if ((tmpCmdList == null) || (esito == StatoComando.Ko))
            {
                return null;
            }
            commandsDataList.AddRange(executeCmdList);

            return commandsDataList;
        }

        protected virtual List<CtrV8Command> GetWriteCommandList(List<StrategyCommand> commands, ref StatoComando esito)
        {
            List<CtrV8Command> commandsDataList = new List<CtrV8Command>();

            LoggerManager.Debug($"ID {anagrafica.IDTLT} Ci sono {commands.Count} comandi di tipo write per il ticket corrente");

            int index = 0;
            int objectLength = 0;

            CtrV8Command commandData = null;
            CtrBaseWriteRegisterData reqData = null;

            for (int i = 0; i < commands.Count; i++)
            {
                StrategyCommand sc = commands[i];

                //Log sul comando da processare
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Comando da processare Ticket: {sc.Ticket} Key: {sc.Key} Value: {sc.Value} CommandName: {sc.Command}");

                //Creo l'array di bytes dell'oggetto da aggiungere
                CtrObj obj = CtrObjVal.ParseObjectId(sc.Key);
                ushort id = (ushort)obj;
                byte[] value = null;
                try
                {
                    value = ctrDataManager.FormatValue(obj, sc.Value);
                }
                catch (Exception)
                {
                    esito = StatoComando.Ko;
                    LoggerManager.Warn($"Id {anagrafica.IDTLT} - Eccezione nella creazione del pacchetto write");
                    return null;
                }
                if (value == null)
                {
                    esito = StatoComando.Ko;
                    LoggerManager.Warn($"Id {anagrafica.IDTLT} - Errore nella creazione del pacchetto write");
                    return null;
                }
                //objectLength = value.Length + 2 + 1; //2=length of id; 1=legth of qlf
                //In realtà il qualificatore è già inserito nel buffer
                objectLength = value.Length + 2; //2=length of id

                //Se è necessario creo un nuovo pacchetto
                if ((commandData == null) || (index + objectLength > reqData.GetWObjectsLength()))
                {
                    LoggerManager.Debug($"Id {anagrafica.IDTLT} - Creo un nuovo pacchetto write");
                    commandData = new CtrV8Command();
                    //reqData = PrepareWriteRegisterData(messageNumber++); //Incremento il messageNumber dopo l'uso
                    //Attenzione!! Mando tutti i messaggi con P_SES = 0. 
                    //Uso tutti messaggi monosessione.
                    reqData = ctrBaseProtocol.PrepareWriteRegisterData(0);
                    reqData.byPASSW = StringByteHelper.StringToByteArray(anagrafica.Profile.PSW0);

                    DateTime validityCommandDate = DateTime.Now;
                    byte[] dv = new byte[] { (byte)(validityCommandDate.Year - 2000), (byte)validityCommandDate.Month, (byte)validityCommandDate.Day };
                    reqData.byDV = dv;

                    commandData.packetData = reqData;
                    commandData.dataType = CtrFunctions.WRITE_V8;
                    commandsDataList.Add(commandData);

                    //Azzero l'indice
                    index = 0;
                }


                //Aggiungo l'oggetto al pacchetto ed incremento l'indice
                reqData.SetWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.SetWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                reqData.SetWData(value, index);

                index += value.Length;
                reqData.byNrObj++;
            }
            return commandsDataList;
        }


        protected virtual List<CtrV8Command> GetExecuteCommandList(List<StrategyCommand> commands, ref StatoComando esito)
        {
            List<CtrV8Command> commandsDataList = new List<CtrV8Command>();

            LoggerManager.Debug($"ID {anagrafica.IDTLT} Ci sono {commands.Count} comandi di tipo execute per il ticket corrente");

            foreach (var command in commands)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Comando da processare Ticket: {command.Ticket} Key: {command.Key} Value: {command.Value} CommandName: {command.Command}");

                //N.B: Nel caso di abilitazione e disabilitazione dei sigilli la execute
                //deve essere fatta da un utente del profilo amministratore: ma non e' sempre cosi'
                //si dovra' mettere anche qui uno switch sull'oggetto da modficare                    
                byte[] passw = StringByteHelper.StringToByteArray(anagrafica.Profile.PSW0);


                CtrObj obj = CtrObjVal.ParseObjectId(command.Key);
                byte[] value = null;
                try
                {
                    value = ctrDataManager.FormatValue(obj, command.Value);
                }
                catch (Exception)
                {
                    esito = StatoComando.Ko;
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Eccezione nella creazione del pacchetto execute");
                    return null;
                }
                if (value == null)
                {
                    esito = StatoComando.Ko;
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Errore nella creazione del pacchetto execute");
                    return null;
                }

                //Preparo il pacchetto execute
                CtrV8ExecuteData reqData = ((CtrV8SocketProtocol)ctrBaseProtocol).PrepareExecutePacket(passw, obj);
                reqData.SetFData(value);

                CtrV8Command commandData = new CtrV8Command();

                commandData.packetData = reqData;
                commandData.dataType = CtrFunctions.EXECUTE_V8;
                commandsDataList.Add(commandData);
            }

            return commandsDataList;
        }

        //Deve restituire la lista dei comandi con in testa i comandi di apertura sigillo, ed in coda i comandi di chiusura.
        //Comandi di apertura, comandi originali e comandi di chiusura hanno GUID diverse
        private List<StrategyCommand> AddSealCommands(List<StrategyCommand> commands)
        {
            List<StrategyCommand> commandsAndSeals = new List<StrategyCommand>();
            List<StrategyCommand> openSeals = new List<StrategyCommand>();
            List<StrategyCommand> closeSeals = new List<StrategyCommand>();
            string sealToOpen = string.Empty;
            Guid guidAperturaSigillo = Guid.NewGuid();
            Guid guidChiusuraSigillo = Guid.NewGuid();

            bool alreadyOpen = false;
            foreach (StrategyCommand command in commands)
            {
                sealToOpen = ChooseSeal(command.Key);
                foreach (StrategyCommand openedSeal in openSeals)
                {
                    alreadyOpen = false;
                    string value = (openedSeal.Value.Split(';')[0]);
                    if (sealToOpen == value)
                    {
                        //sigillo gia' aperto
                        alreadyOpen = true;
                        break;
                    }
                }

                if ((sealToOpen != string.Empty) && (!alreadyOpen))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Aggiungo comando di sblocco del sigillo {sealToOpen}");
                    //Aggiungo il comando di sblocco del sigillo
                    StrategyCommand comandoAperturaSigillo = new StrategyCommand();
                    comandoAperturaSigillo.Ticket = guidAperturaSigillo;
                    comandoAperturaSigillo.DataRichiesta = command.DataRichiesta;
                    comandoAperturaSigillo.Command = CommandName.ExecuteFunction;
                    comandoAperturaSigillo.Key = "11.0.6";
                    comandoAperturaSigillo.Value = sealToOpen + ";1";//il tempo in ore
                    openSeals.Add(comandoAperturaSigillo);

                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Aggiungo comando di blocco del sigillo {sealToOpen}");
                    //Aggiungo il comando di blocco del sigillo
                    StrategyCommand comandoChiusuraSigillo = new StrategyCommand();
                    comandoChiusuraSigillo.Ticket = guidChiusuraSigillo;
                    comandoChiusuraSigillo.DataRichiesta = command.DataRichiesta;
                    comandoChiusuraSigillo.Command = CommandName.ExecuteFunction;
                    comandoChiusuraSigillo.Key = "11.0.7";
                    comandoChiusuraSigillo.Value = sealToOpen;
                    closeSeals.Add(comandoChiusuraSigillo);
                }
            }

            LoggerManager.Debug($"ID {anagrafica.IDTLT} openSeals.Count: {openSeals.Count}");
            foreach (StrategyCommand openedSeal in openSeals)
            {
                commandsAndSeals.Add(openedSeal);
            }
            foreach (StrategyCommand command in commands)
            {
                commandsAndSeals.Add(command);
            }
            foreach (StrategyCommand closedSeal in closeSeals)
            {
                commandsAndSeals.Add(closedSeal);
            }

            return commandsAndSeals;
        }


        #region metodi vuoti per il commandManager
        protected void DummyCustomPreprocessCommands(byte byChannel, byte[] passw, IStrategyResult sr, List<StrategyCommand> commands)
        {
            //metodo vuoto
        }

        protected string DummyChooseSeal(string Key)
        {
            return string.Empty;
        }

        protected void DummySendFirmware(byte channel, byte[] passw, IStrategyResult sr)
        {
            return;
        }

        protected void DummySendFirmwareDownloadReset()
        {
            return;
        }

        protected (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) DummySendWriteExecutePacket(GeneralPacket reqData, byte byChannel)
        {
            return (MeterCommunicationResult.OK_OK, StatoPacchetto.Pacchetto_atteso);
        }
        #endregion metodi vuoti per il commandManager
    }
}
