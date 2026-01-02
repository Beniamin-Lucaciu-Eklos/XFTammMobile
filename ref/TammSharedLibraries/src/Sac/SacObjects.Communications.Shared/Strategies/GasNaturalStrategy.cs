using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.GasNaturalInfo;

namespace SACObjects.Communications.Strategies
{
    public class GasNaturalStrategy : BaseStrategy
    {
        public static byte cmdCounter = 0;
        public GasNaturalStrategy(GasNaturalSocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new GasNaturalDataManager();
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult();
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;

            try
            {
                sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                bool dataExtracted = false;
                if (((GasNaturalSocketProtocol)baseProtocol).firstPacket != null)
                {
                    //Il primo pacchetto contenente dati è stato ricevuto dal protocollo nella procedura di identification: qui ne estraggo i dati.
                    //((GasNaturalSocketProtocol)baseProtocol).firstPacket.dump();
                    dataExtracted = ((GasNaturalDataManager)BaseDataMan).EstraiDati(((GasNaturalSocketProtocol)baseProtocol).firstPacket, sr);
                    ((GasNaturalSocketProtocol)baseProtocol).SendResultResponse(dataExtracted);

                    //Devo inviare la risposta alla remota e rimettermi in ascolto per i successivi pacchetti.
                    receiveMessages(sr);

                    if (sr.CommunicationResult == MeterCommunicationResult.OK_OK)
                    {
                        //Se arrivo qui ho ricevuto il pacchetto "cmdo" che chiede l'invio di un comando
                        SendCommands(sr, new GNCommandsFromMDM());
                    }
                }
                else
                {
                    LoggerManager.Debug("Errore: come posso aver fatto l'identification senza in primo pacchetto?");
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Errore: " + ex.Message + Environment.NewLine + ex.StackTrace, ex);
                sr.CommunicationResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            return sr;
        }

        //Spostare nel protocollo (?)
        private void receiveMessages(IStrategyResult sr)
        {
            bool done = false;
            bool verified = false;
            GNPacket receivedPkt;

            while (!done)
            {
                sr.CommunicationResult = ((GasNaturalSocketProtocol)baseProtocol).ReceivePacket(out receivedPkt, out verified);
                if ((sr.CommunicationResult != MeterCommunicationResult.OK_OK) || (receivedPkt.msgType == "cmdo"))
                {
                    done = true;
                }
                else
                {
                    processMessage(receivedPkt, sr, ref done);
                }
            }
        }


        //Spostare nel protocollo (?)
        private void processMessage(GNPacket receivedPkt, IStrategyResult sr, ref bool done)
        {
            bool dataExtracted = ((GasNaturalDataManager)BaseDataMan).EstraiDati(receivedPkt, sr);
            LoggerManager.Debug("dataExtracted = {0}", dataExtracted);
            ((GasNaturalSocketProtocol)baseProtocol).SendResultResponse(dataExtracted);
        }

        #region comandi


        protected void SendCommands(IStrategyResult sr, GNCommandsFromMDM CommandEncoder)
        {
            LoggerManager.Debug("ID {0}: Gestione Write ed Execute", anagrafica.IDTLT);
            GroupAndSendCommands(sr, /*ref bResultFilled,*/ CommandEncoder, availableCommands.News, CommandQueue.Inbox);
            GroupAndSendCommands(sr, /*ref bResultFilled,*/ CommandEncoder, availableCommands.Runnings, CommandQueue.Running);

            if (availableCommands.News.Count + availableCommands.Runnings.Count > 0)
            {
                //Ho inviato qualche comando e non posso inviare il comando di chiusura se prima non ricevo CMDO
                ((GasNaturalSocketProtocol)baseProtocol).WaitAndClose(sr.IDTLT);
            }
            else
            {
                //Non c'erano comandi da inviare: devo mandare alla remota il messggio che indica che non ho comandi.
                //Invio il messaggio che indica che non ci sono più comandi da inviare.
                ((GasNaturalSocketProtocol)baseProtocol).SendNoMoreCommandsResponse();
            }
            availableCommands.SetResult(sr.CommandResults);
        }

        protected void GroupAndSendCommands(IStrategyResult sr, GNCommandsFromMDM CommandEncoder, List<StrategyCommand> commands, CommandQueue queue)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn("ID {0}: Per un errore di tipo {1} non eseguo il metodo", anagrafica.IDTLT, executeResult);
                return;
            }
            LoggerManager.Debug("ID {0}: La coda {1} contiene {2} comandi", sr.IDTLT, queue, commands.Count);
            cmdQueue = queue;

            List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands);
            foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
            {
                MeterCommandResult commandResult = new MeterCommandResult();
                commandResult.DataExe = (BaseDataMan as GasNaturalDataManager).BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                commandResult.Ticket = commandsGroup.Ticket;
                commandResult.Esito = SendSingleTicketCommands(sr, CommandEncoder, commandsGroup);
                sr.CommandResults.Add(commandResult);
            }
        }


        private StatoComando SendSingleTicketCommands(IStrategyResult sr, GNCommandsFromMDM CommandEncoder, TicketStrategyCommandsCouple commandsGroup)
        {
            StatoComando tmpEsito = StatoComando.Ko;
            foreach (StrategyCommand sc in commandsGroup.Commands)
            {
                //Ogni comando potrebbe essere implementato tramite più istruzioni
                List<GNCommandData> requests = CommandEncoder.Encode(sc);
                if ((requests == null) || (requests.Count == 0))
                {
                    LoggerManager.Warn("ID {0} - Ticket {1}: {2}", sr.IDTLT, commandsGroup.Ticket, CommandEncoder.ErrorMessage);
                    return StatoComando.Ko;
                }
                for (int i = 0; i < requests.Count; i++)
                {
                    requests[i].remoteID = sr.IDTLT;
                }

                //Ho già ricevuto la prima richiesta di comando: se ho dei comandi da inviare invio il primo.
                tmpEsito = ((GasNaturalSocketProtocol)baseProtocol).SendSingleCommand(requests[0]);
                if (tmpEsito == StatoComando.Ko || tmpEsito == StatoComando.Timeout)
                {
                    LoggerManager.Warn("ID {0} - Ticket {1}: performed {2} with result: {3}", sr.IDTLT, commandsGroup.Ticket, requests[0], tmpEsito);
                    return tmpEsito;
                }

                //Se ci sono ulteriori comandi aspetto la richiesta di comandi dalla remota e li invio
                for (int i = 1; i < requests.Count; i++)
                {
                    tmpEsito = ((GasNaturalSocketProtocol)baseProtocol).WaitAndSendSingleCommand(requests[i]);
                    if (tmpEsito == StatoComando.Ko || tmpEsito == StatoComando.Timeout)
                    {
                        LoggerManager.Warn("ID {0} - Ticket {1}: performed {2} with result: {3}", sr.IDTLT, commandsGroup.Ticket, requests[i], tmpEsito);
                        return tmpEsito;
                    }
                }
                LoggerManager.Warn("ID {0} - Ticket {1}: completely performed with result: {2}", sr.IDTLT, commandsGroup.Ticket, tmpEsito);
            }
            return tmpEsito;
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class GNCommandsFromMDM : CommandsFromMDM<GNCommandData>
        {
            protected override List<GNCommandData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
            {
                List<GNCommandData> commandDataList = new List<GNCommandData>();

                if (tipo == "GPRS")
                {
                    GNCommandData currCmdData = new GNCommandData();
                    currCmdData.command = string.Format("<serv ic=\"{0}\" ip=\"{1}\" pt=\"{2}\"/>", ++GasNaturalStrategy.cmdCounter, indirizzo, porta);
                    currCmdData.commandCounter = GasNaturalStrategy.cmdCounter;
                    currCmdData.commandType = "serv";
                    commandDataList.Add(currCmdData);
                    LoggerManager.Debug("Devo mandare il messaggio {0}", currCmdData.command);
                }
                return commandDataList;
            }
        }

        #endregion

        public override void Terminate()
        {
        }
    }
}
