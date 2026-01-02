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
    public class E5565_Technolog_Strategy : E5565_Strategy
    {
        public E5565_Technolog_Strategy(E5565_Protocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer unused) : base(protocol, anagrafica, unused) { }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommunicationStartTime = DateTime.Now;
            try
            {
                E5565_DataManager.ManufacturerId id = new E5565_DataManager.ManufacturerId();
                if (Read(id) != E5565_Protocol.CommunicationResult.OK)
                    if (Read(id) != E5565_Protocol.CommunicationResult.OK)
                        throw new Exception("no answer from device");
                LoggerManager.Info("ID {0} - Device is {1}", IDTLT, id.Code);

                E5565_DataManager.ClockObject clock = new E5565_DataManager.ClockObject();
                if (Read(clock) == E5565_Protocol.CommunicationResult.OK)
                    BaseDataMan.EstraiDati(clock, sr);

                E5565_DataManager.InstantValue measure1 = new E5565_DataManager.InstantValue(1);
                if (Read(measure1) == E5565_Protocol.CommunicationResult.OK)
                    BaseDataMan.EstraiDati(measure1, sr);
                /*                
                //scansione dispositivo
                E5565_DataManager.StrategyId strategy_id = new E5565_DataManager.StrategyId(0);
                for (byte i = 1; i <= 8; i++)
                {
                    strategy_id.odt = i;
                    if (Read(strategy_id) == E5565_Protocol.CommunicationResult.OK)
                    {
                        BaseDataMan.EstraiDati(strategy_id, sr);
                        //if (strategy_id.Code == 1 || strategy_id.Code == 2)
                        //{
                        //    byte[] buffer;
                        //    for (UInt16 n = 0; n < strategy_id.TableLength; n += 200)
                        //    {
                        //        byte size = (byte)Math.Min(strategy_id.TableLength - n, 200);
                        //        ((E5565_Protocol)base.baseProtocol).Read(i, n, size, out buffer);
                        //        LoggerManager.Info("ID {0} - Buffer at {1} x {2}: {3}", IDTLT, n, size, StringByteHelper.ByteArrayToString(buffer));
                        //    }
                        //}
                    }
                }
                */

                //Lettura storico
                IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();

                DateTime[] possible_begin = new DateTime[3];
                possible_begin[0] = pdrInfoSource.GetLastTimestamp(anagrafica.KPDR, anagrafica.IDTLT);
                possible_begin[1] = anagrafica.DTI;
                possible_begin[2] = DateTime.Today - PersistentStoreGlobals.TraceMeasureLastDateTime_DEPTH; //Questo è il limite di quanto affonda la TraceMeasuresLasttime nel DB
                DateTime last_known = possible_begin.Max();

                AskDBase(sr, last_known, 1);
                //DateTime update = sr.CTVList.Max(t => t.DTV); //Vecchia gestione con CTV

                //Nuova gestione con singleSample
                DateTime update = sr.SamplesList.Max(s => s.TimeStamp);
                if (update > last_known)
                    anagrafica.Parameters.UpdateLast(/*anagrafica.KPDR, */OutType.P, update);   //Non è proprio corretto usare OutType.P (meglio sr.CTVList.First(t => t.DTV == update).TYPV1) ma più pesante

                SendCommands(sr, new E5565CommandsFromMDM());


                sr.CommunicationResult = MeterCommunicationResult.OK_OK;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception: {1}", ex, IDTLT, ex.Message);
                sr.CommunicationResult = MeterCommunicationResult.KO_NoAnswer;
            }
            return sr;
        }

        #region DBase

        protected DateTime AskDBase(IStrategyResult sr, DateTime lkv, byte odt)
        {
            DateTime adesso = DateTime.Now;
            E5565_DataManager.SinglePrecisionLog Logger = new E5565_DataManager.SinglePrecisionLog(odt);
            if (Read(Logger) != E5565_Protocol.CommunicationResult.OK)
                return lkv;
            E5565_DataManager.CompleteTimestamp ot = new E5565_DataManager.CompleteTimestamp(odt, (ushort)(Logger.log_size - 6));
            if (Read(ot) != E5565_Protocol.CommunicationResult.OK)
                return lkv;
            LoggerManager.Debug("ID {0} - Oldest available sample: {1}", anagrafica.IDTLT, ot.Value);
            Logger.oldest_sample = ot.Value + Logger.period;
            Logger.LastKnown = lkv;
            LoggerManager.Debug("ID {0} - Last know value timestamp: {1}", anagrafica.IDTLT, lkv);
            DateTime limit = ((E5565_DataManager)BaseDataMan).BaseTime.ConvertLocalToDeviceTime(adesso) - Logger.period + TimeSpan.FromSeconds(sr.MeterInfo.ClockDisplacement ?? 0);
            LoggerManager.Debug("ID {0} - Keep reading until last known timestamp is above: {1}", anagrafica.IDTLT, limit);
            while (Logger.LastKnown < limit)
            {
                if (Read(Logger) != E5565_Protocol.CommunicationResult.OK)
                {
                    LoggerManager.Debug("ID {0} - Incomplete extraction", anagrafica.IDTLT); //Inserire una condizione di errore? probabilmente sì TODO
                    break;
                }
            }
            LoggerManager.Debug("ID {0} - Extracting for {1} measures until {2}", anagrafica.IDTLT, Logger.Logs.Count, Logger.LastKnown);
            //foreach (MeasureDescriptor item in Logger.Logs)
            //    item.dump();
            Logger.EstraiDati(sr, null);
            return Logger.LastKnown;
        }

        #endregion

        #region Commands

        protected bool SendCommands(IStrategyResult sr, E5565CommandsFromMDM CommandEncoder)
        {
            sr.Bookmark = BookMarks.Commands;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info("ID {0} - Command phase skipped for {1}", anagrafica.IDTLT, executeResult);
                return false;
            }
            bool retVal;
            retVal = GroupAndSendCommands(sr, CommandEncoder, availableCommands.News, CommandQueue.Inbox);
            retVal |= GroupAndSendCommands(sr, CommandEncoder, availableCommands.Runnings, CommandQueue.Running);
            availableCommands.SetResult(sr.CommandResults);
            return retVal;
        }

        protected bool GroupAndSendCommands(IStrategyResult sr, E5565CommandsFromMDM CommandEncoder, List<StrategyCommand> commands, CommandQueue queue)
        {
            int cnt = commands.Count;
            LoggerManager.Debug("ID {0} - The {1} queue contains {2} commands", sr.IDTLT, queue, cnt);
            cmdQueue = queue;
            if (cnt == 0)
                return false;
            try
            {
                List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands);
                //se ci sono comandi da eseguire il valore ritornato sarà sempre true per comunicarne l'esito, a prescindere da quale esso sia
                //se invece non ci cono comandi da eseguire il valore ritornato sarà sempre false
                if (!commandsGroups.Any())
                    return false;
                LoggerManager.Debug("ID {0} - Detected {1} commands group(s) to execute", anagrafica.IDTLT, commandsGroups.Count);

                foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
                {
                    string ErrorMsg;
                    MeterCommandResult commandResult = new MeterCommandResult();
                    commandResult.DataExe = (BaseDataMan as E5565_DataManager).BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                    commandResult.Ticket = commandsGroup.Ticket;
                    commandResult.Esito = SendSingleTicketCommands(sr, CommandEncoder, commandsGroup, out ErrorMsg);
                    commandResult.FailureRson = ErrorMsg;
                    if (commandResult.Esito != StatoComando.Pending)
                        sr.CommandResults.Add(commandResult);
                    else
                        LoggerManager.Info("ID {0} - Command {1} delayed", anagrafica.IDTLT, commandResult.Ticket);
                }
                return true;
            }
            finally
            {
                cmdQueue = null;
            }
        }

        protected StatoComando SendSingleTicketCommands(IStrategyResult sr, E5565CommandsFromMDM CommandEncoder, TicketStrategyCommandsCouple commandsGroup, out string ErrorMsg)
        {
            StatoComando tmpEsito = StatoComando.Ko;
            ErrorMsg = "No commands to execute";
            foreach (StrategyCommand sc in commandsGroup.Commands)
            {
                PerformingCommand = commandsGroup.Ticket;
                //Ogni comando potrebbe essere implementato tramite più istruzioni
                List<Comando> lRequests = CommandEncoder.Encode(sc);
                if (lRequests == null)
                {
                    LoggerManager.Info("ID {0} - Ticket {1}: {2}", sr.IDTLT, commandsGroup.Ticket, CommandEncoder.ErrorMessage);
                    ErrorMsg = CommandEncoder.ErrorMessage;
                    return StatoComando.Ko;
                }
                tmpEsito = SendCommandDetails(sr, commandsGroup.Ticket, lRequests, out ErrorMsg);
            }
            PerformingCommand = null;
            return tmpEsito;
        }

        private StatoComando SendCommandDetails(IStrategyResult sr, Guid tkt, List<Comando> lRequests, out string ErrorMsg)
        {
            StatoComando result = StatoComando.Pending;    //Valore ritornato in caso di lRequests.Count == 0 (non verrà aggiornato il DB)
            ErrorMsg = string.Empty;
            for (int i = 0; i < lRequests.Count; i++)
            {
                string failure_reason;
                result = ExecuteCommand(lRequests[i], out failure_reason);
                switch (result)
                {
                    case StatoComando.Ok:
                        LoggerManager.Info("ID {0} - Ticket {1} [{2}] SUCCESS", sr.IDTLT, tkt, i);
                        //Se previsto, dopo l'esecuzione con successo di un comando, si attende il tempo di assestamento
                        if (lRequests[i].WaitTimePost != TimeSpan.Zero)
                        {
                            LoggerManager.Debug("ID {0} - Ticket {1} [{2}]: waiting relax time of {3}", sr.IDTLT, tkt, i, lRequests[i].WaitTimePost);
                            System.Threading.Thread.Sleep(lRequests[i].WaitTimePost);
                        }
                        break;
                    case StatoComando.Pending:
                        LoggerManager.Info("ID {0} - Ticket {1}: delayed", sr.IDTLT, tkt);
                        return StatoComando.Pending;
                    default:
                        LoggerManager.Warn("ID {0} - Ticket {1} FAILED for: {2}", sr.IDTLT, tkt, failure_reason);
                        ErrorMsg = string.Format("Result for '{0}' is: {1}", tkt, failure_reason);
                        return StatoComando.Ko;
                }
            }
            return result;
        }

        protected StatoComando ExecuteCommand(Comando cmd, out string failure)
        {
            LoggerManager.Info("ID {0} - Command execution: {1}", anagrafica.IDTLT, cmd);
            E5565_Protocol.CommunicationResult esito;
            if (cmd.WriteRequest)
                esito = Write(cmd.protocol_object);
            else
                esito = Read(cmd.protocol_object);
            switch (esito)
            {
                case E5565_Protocol.CommunicationResult.OK:
                    failure = string.Empty;
                    return StatoComando.Ok;
                case E5565_Protocol.CommunicationResult.timed_out:
                    failure = string.Empty;
                    return StatoComando.Pending;
                default:
                    failure = esito.ToString();
                    return StatoComando.Ko;
            }
        }

        protected abstract class Comando : BaseCommandFromMDM
        {
            public E5565_DataManager.Protocol_Object protocol_object;
            public bool WriteRequest;
            public Comando(E5565_DataManager.Protocol_Object protocol_object)
            {
                this.protocol_object = protocol_object;
                WriteRequest = true;
            }
            public override string ToString()
            {
                return (WriteRequest ? "W" : "R") + string.Format(":ODT{0} Addr:{1} Len:{2} ", protocol_object.odt, protocol_object.address, protocol_object.len);
            }
        }
        protected class WriteCommand : Comando
        {
            public WriteCommand(E5565_DataManager.Protocol_Object protocol_object) : base(protocol_object)
            {
                WriteRequest = true;
            }
        }
        protected class ReadCommand : Comando
        {
            public ReadCommand(E5565_DataManager.Protocol_Object protocol_object) : base(protocol_object)
            {
                WriteRequest = false;
            }
        }

        protected class E5565CommandsFromMDM : CommandsFromMDM<Comando>
        {
            protected override List<Comando> Encode(MdmCommand CommandCode, string value)
            {
                string[] sValues = value.Split(';');
                try
                {
                    switch (CommandCode)
                    {
                        case MdmCommand.FIOECU_SETPROFILING:
                            if (sValues.Length > 1)
                            {
                                byte[] buffer = E5565_DataManager.BuildProfile(sValues.Skip(1));
                                return Command_SetProfile(buffer);
                            }
                            ErrorMessage = "Bad format for 'FIOECU_SETPROFILING' command";
                            return null;
                        default:
                            return base.Encode(CommandCode, value);
                    }
                }
                catch (Exception ex)
                {
                    ErrorMessage = string.Format("Exception parsing command '{0}': {1}", CommandCode, ex);
                    return null;
                }
            }

            protected List<Comando> Command_SetProfile(byte[] buffer)
            {
                List<Comando> result = new List<Comando>();

                //Fase I: lettura profilo attuale
                result.AddRange(ProfileRead());

                //Fase II: scrittura comando                
                for (int i = 0; i < 6; i++)
                    result.Add(new WriteCommand(new E5565_DataManager.RawObject(6, (UInt16)(0x26 + (i * 144)), buffer.Skip(i * 144).Take(144).ToArray())));
                result.Add(new WriteCommand(new E5565_DataManager.RawObject(6, 0x06, new byte[] { 0, 38 })));

                //Fase III: rilettura profilo
                result.AddRange(ProfileRead());


                //Scrittura tabelle
                //result.Add(new Comando(new E5565_DataManager.RawObject(6, 0x05, new byte[] { 60 })));
                //result.Add(new Comando(new E5565_DataManager.RawObject(6, 0x06, new byte[] { 0, 38, 0, 38, 0 })));
                //result.Add(new Comando(new E5565_DataManager.RawObject(6, 0x12, new byte[] { 183 })));
                //result.Add(new Comando(new E5565_DataManager.RawObject(6, 0x22, new byte[] { 255, 255, 0, 0 })));
                //result.Add(new Comando(new E5565_DataManager.RawObject(6, 0x13, new byte[] { 0, 0, 0 })));
                return result;
            }
            private List<Comando> ProfileRead()
            {
                List<Comando> result = new List<Comando>();
                //Lettura 288 x 3 registri nell'ODT 6 dall'indirizzo 0x26
                for (int i = 0; i < 6; i++)
                    result.Add(new ReadCommand(new E5565_DataManager.RawObject(6, (UInt16)(0x26 + i * 0x90), new byte[144])));
                return result;
            }
        }

        #endregion
    }
}
