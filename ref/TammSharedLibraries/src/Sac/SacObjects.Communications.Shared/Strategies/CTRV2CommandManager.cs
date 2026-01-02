using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class CtrV2CommandManager : CtrCommandManager
    {
        public Func<byte, byte[], IStrategyResult, bool> downloadProcedure;
        public Func<byte, byte[], IStrategyResult, uint, byte, byte, bool> preDownloadNOSACChange;

        public byte byChannel = 1;
        protected int AnswerTimeout = 60000;

        public CtrV2CommandManager(CtrBaseProtocol ctrProtocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands, CtrDataManager ctrDataManager, Func<StrategyCommand, bool> IgnoreCondition) : base(ctrProtocol, anagrafica, commands, ctrDataManager, IgnoreCondition)
        {
            commandConverter = new MdmCommandsToCtrV2ObjectsConverter();
        }

        protected override void GroupAndSendCommandsAndExecute(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled, List<StrategyCommand> commands, BaseStrategy.CommandQueue queue)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo");
                return;
            }

            Dictionary<Guid, (List<CtrBaseWriteRegisterData> cmdList, MeterCommandResult mcr)> cmdsDictionary = GroupCommandsAndExecute(byChannel, passw, sr, ref bResultFilled, commands, queue);
            SendCommandsAndExecute(cmdsDictionary, sr, ref bResultFilled);
            bResultFilled = true;
        }

        protected virtual Dictionary<Guid, (List<CtrBaseWriteRegisterData> cmdList, MeterCommandResult mcr)> GroupCommandsAndExecute(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled, List<StrategyCommand> commands, BaseStrategy.CommandQueue queue)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo");
                return null;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: La coda {queue} contiene {commands.Count} comandi");
            Dictionary<Guid, (List<CtrBaseWriteRegisterData> cmdList, MeterCommandResult mcr)> cmdsDictionary = new Dictionary<Guid, (List<CtrBaseWriteRegisterData> cmdList, MeterCommandResult mcr)>();
            cmdQueue = queue;

            List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands);
            foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
            {
                //Il comando APN ha lunghezza fissa, quindi non ci sarebbe bisogno di spostarlo per ultimo. 
                //Tuttavia il comando è lungo, e se lo sposto per ultimo posso gestire più comandi brevi in un solo pacchetto.
                commandsGroup.moveAPNCommandToEnd();

                MeterCommandResult mcr = new MeterCommandResult();
                mcr.DataExe = ctrDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                mcr.Ticket = commandsGroup.Ticket;
                StatoComando tmpEsito = StatoComando.Ok;
                List<CtrBaseWriteRegisterData> writeRegisterDataList = GetWriteRegisterDataListFromCommands(commandsGroup.Commands, ref tmpEsito);
                mcr.Esito = tmpEsito;
                if ((writeRegisterDataList == null) || (mcr.Esito == StatoComando.Ko))
                {
                    sr.CommandResults.Add(mcr);
                    return null;
                }

                cmdsDictionary.Add(commandsGroup.Ticket, (writeRegisterDataList, mcr));
            }
            bResultFilled = true;
            return cmdsDictionary;
        }


        private void SendCommandsAndExecute(Dictionary<Guid, (List<CtrBaseWriteRegisterData> cmdList, MeterCommandResult mcr)> cmdsDictionary, IStrategyResult sr, ref bool bResultFilled)
        {
            foreach (KeyValuePair<Guid, (List<CtrBaseWriteRegisterData> cmdList, MeterCommandResult mcr)> kvp in cmdsDictionary)
            {
                foreach (CtrBaseWriteRegisterData reqData in kvp.Value.cmdList)
                {
                    CtrWriteRegisterPacket pckWR = new CtrWriteRegisterPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData.StructToByteArray());

                    ctrBaseProtocol.PackSend(pckWR, true);

                    CtrPacket answPack;
                    int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK, CtrStructs.NONE);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Ack");
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Nack");
                            kvp.Value.mcr.Esito = StatoComando.Ko;
                        }
                        else
                        {
                            kvp.Value.mcr.Esito = StatoComando.Ko;
                            LoggerManager.Warn($"ID {sr.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack");
                        }
                    }
                    else
                    {
                        kvp.Value.mcr.Esito = StatoComando.Ko;
                        executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                        break;
                    }
                }
                if (kvp.Value.cmdList.Count > 0)
                {
                    bResultFilled = true;
                    sr.CommandResults.Add(kvp.Value.mcr);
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
                            if (ctrBaseProtocol.GetType() == typeof(CtrV2PfSocketProtocol))
                            {
                                bool preDwldOk = false;
                                bool dwldProcOk = false;

                                LoggerManager.Debug($"ID {anagrafica.IDTLT} Download del firmware.");

                                if (GetFirmwareDownloadData(command, procedureData.firmwareDownloadData, sr))
                                {
                                    uint TOses_0 = 1800;
                                    byte commType = 2;
                                    byte numbOfTries = 3;

                                    LoggerManager.Debug($"ID {anagrafica.IDTLT}  TOses_0: {TOses_0} devo fare la configurazione pre download senza cambio di sac");
                                    //PER DEBUG
                                    //getDwldCommunicationsParams(byChannel, passw, sr);
                                    //PER DEBUG

                                    //La procedura è iniziata (Faccio iniziare la procedura col primo pacchetto inviato al misuratore)
                                    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InProgress;

                                    preDwldOk = preDownloadNOSACChange(byChannel, passw, sr, TOses_0, commType, numbOfTries);
                                    if (preDwldOk)
                                    {
                                        LoggerManager.Debug($"ID {anagrafica.IDTLT} Sequenza di pre-download riuscita");
                                        dwldProcOk = downloadProcedure(byChannel, passw, sr);
                                        if (dwldProcOk)
                                        {
                                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Sequenza di download riuscita");
                                        }
                                        else
                                        {
                                            LoggerManager.Warn($"ID {anagrafica.IDTLT} Sequenza di download fallita");
                                        }
                                    }
                                    else
                                    {
                                        LoggerManager.Debug($"ID {anagrafica.IDTLT} Sequenza di pre-download fallita: firmwareDownloadData.mcr.Esito: {procedureData.firmwareDownloadData.mcr.Esito}");
                                    }
                                }
                                else
                                {
                                    LoggerManager.Warn($"ID {anagrafica.IDTLT} I dati necessari al download non sono stati caricati");
                                }

                                if (preDwldOk && dwldProcOk)
                                {
                                    //commandsGroup.CommitSingleCommand(anagrafica.IDTLT, command.Command);
                                    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                                }
                                else
                                {
                                    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InProgress;
                                }
                            }
                            else
                            {
                                //commandsGroup.RejectSingleCommand(anagrafica.IDTLT, command.Command);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                LoggerManager.Warn($"ID {anagrafica.IDTLT} Per poter lanciare il download del firmware occorre modificare il file di configurazione");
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

        private List<CtrBaseWriteRegisterData> GetWriteRegisterDataListFromCommands(List<StrategyCommand> commands, ref StatoComando esito)
        {
            List<CtrBaseWriteRegisterData> writeRegisterDataList = new List<CtrBaseWriteRegisterData>();

            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Ci sono {commands.Count} comandi di tipo write per il ticket corrente");

            int index = 0;
            int objectLength = 0;

            CtrBaseWriteRegisterData reqData = null;

            for (int i = 0; i < commands.Count; i++)
            {
                StrategyCommand sc = commands[i];

                if (sc.Command == CommandName.SetValue)
                {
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
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} - Eccezione nella creazione del pacchetto write");
                        return null;
                    }
                    if (value == null)
                    {
                        esito = StatoComando.Ko;
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} - Errore nella creazione del pacchetto write");
                        return null;
                    }
                    //objectLength = value.Length + 2 + 1; //2=length of id; 1=legth of qlf
                    //In realtà il qualificatore è già inserito nel buffer
                    objectLength = value.Length + 2; //2=length of id



                    //Se è necessario creo un nuovo pacchetto
                    if ((reqData == null) || (index + objectLength > reqData.GetWObjectsLength()))
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Creo un nuovo pacchetto write");
                        //reqData = PrepareWriteRegisterData(messageNumber++); //Incremento il messageNumber dopo l'uso
                        //Attenzione!! Mando tutti i messaggi con P_SES = 0. 
                        //Uso tutti messaggi monosessione.
                        reqData = ctrBaseProtocol.PrepareWriteRegisterData(0);
                        reqData.byPASSW = StringByteHelper.StringToByteArray(anagrafica.Profile.PSW0);

                        writeRegisterDataList.Add(reqData);

                        //Azzero l'indice
                        index = 0;
                    }

                    reqData.SetWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                    reqData.SetWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                    reqData.SetWData(value, index);

                    index += value.Length;
                    reqData.byNrObj++;
                }
            }

            return writeRegisterDataList;
        }

    }

    public class MdmCommandsToCtrV2ObjectsConverter : MdmCommandsToCtrObjectsConverter
    {
        public override List<StrategyCommand> TranslateToCtrCommandList(List<StrategyCommand> commands)
        {
            CtrObj currCtrObject;
            List<StrategyCommand> koCommands = base.TranslateToCtrCommandList(commands);
            foreach (var cmd in commands)
            {
                if ((CtrObjVal.TryParseObjectId(cmd.Key, out currCtrObject)) && (currCtrObject == CtrObj.PCS_i_V8))
                {
                    cmd.Key = CtrObjVal.ConvertObjectIdToString(CtrObj.PCS_i_V2);
                }
            }
            return koCommands;
        }

    }
}
