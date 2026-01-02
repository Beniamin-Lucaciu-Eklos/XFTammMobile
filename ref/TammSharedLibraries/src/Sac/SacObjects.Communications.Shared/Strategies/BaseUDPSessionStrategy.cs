using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Strategies
{
    public abstract class BaseUDPSessionStrategy : BaseStrategy
    {
        public UDPStrategyPhase phase = UDPStrategyPhase.None;

        public BaseUDPSessionStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandsContainer)
            : base(protocol, anagrafica, commandsContainer)
        {
        }

        public abstract IStrategyResult CreateStrategyResult();

        public abstract PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr);

        public abstract void SessionTimeoutExpired(IStrategyResult sr);

        public abstract void PostProcess(IStrategyResult sr);

        public abstract void ReadyToStart();

        public abstract bool HasComeToEnd();

        protected CommandListsManager commandListManager;
    }

    public enum UDPStrategyPhase
    {
        None,
        BeforeConnection,
        Connected,
        Initialization,
        Informations,
        Parameters,
        ParametersAdditional,
        ClockSetting,
        DataRequest,
        Commands,
        CommandResults,
        EndSession,
        Finished,

        //Nuove fasi per Panasonic
        BeforePush,
        PushReceived,
        EventsRequest,

        //Nuove fasi per GazModem3
        ReceivingDpTableStruct,
        ReceivingZdTableStruct,
        ReceivingCurrentValues,
        ReceivingCurrentEvents,
        ReceivingRegisteredData,
        ReceivingRegisteredNextData,
        IdentificationReceived,
        WaitForHeaderOnly,
        CommandsOneByOne,
        AskForDpTableStructure,
        AskForZdTableStructure,
    }

    public abstract class CommandStateMachine
    {
        protected StrategyCommand stratComm;
        protected MdmCommand commandCode;
        protected string[] values;
        protected string idtlt;
        protected byte commandStep = 0;
        protected TimeZoneHelper timeZoneHelper;

        public Guid ticket
        {
            get
            {
                if (stratComm == null)
                    return Guid.Empty;
                return stratComm.Ticket;
            }
        }

        protected StatoComando commandStatus;
        //public StatoComando currentCommandStatus
        //{
        //    get { return commandStatus; }
        //}

        protected bool commandProcessEnded;
        public bool commandProcessed
        {
            get { return commandProcessEnded; }
        }

        protected void commandFinished()
        {
            commandProcessEnded = true;
        }

        protected CommandStateMachine(StrategyCommand stratComm, string idtlt, TimeZoneHelper timeZoneHelper)
        {
            this.idtlt = idtlt;
            this.stratComm = stratComm;
            this.timeZoneHelper = timeZoneHelper;
            if (!checkMdmCommandKey())
            {
                LoggerManager.Warn($"ID {idtlt} Invalid command name {stratComm.Key}");
                throw new Exception($"ID {idtlt} Invalid command name {stratComm.Key}");
            }

            if (string.IsNullOrEmpty(stratComm.Value))
            {
                LoggerManager.Warn($"ID {idtlt} Missing command string for command {stratComm.Ticket} ({stratComm.Key})");
                throw new Exception($"ID {idtlt} Missing command string for command {stratComm.Ticket} ({stratComm.Key})");
            }
            values = stratComm.Value.Split(';');
        }

        protected virtual bool checkMdmCommandKey()
        {
            return Enum.TryParse(stratComm.Key, out commandCode);
        }

        protected virtual void updateCommandResult(IStrategyResult sr, StatoComando statoComando, bool commandEnded = true)
        {
            commandStatus = statoComando;
            commandProcessEnded = commandEnded;

            MeterCommandResult mcr = sr.CommandResults.Find(m => m.Ticket == stratComm.Ticket);
            if (mcr == null)
            {
                mcr = new MeterCommandResult();
                mcr.Ticket = stratComm.Ticket;
                sr.CommandResults.Add(mcr);
            }
            mcr.Esito = statoComando;
            mcr.DataExe = timeZoneHelper.ConvertUTCToRemoteTime(DateTime.UtcNow);
        }

        public void forceFail(IStrategyResult sr)
        {
            updateCommandResult(sr, StatoComando.Ko);
        }
    }

    public class CommandListsManager
    {
        public enum ListType
        {
            New,
            Running,
            None
        };

        public ListType currentCommandList { get; private set; }

        private int currentCommandIndex = 0;

        public bool anyCommandPresent { get; private set; }

        private CommandsContainer availableCommands;
        private List<StrategyCommand> currentList;

        public StrategyCommand currentCommand
        {
            get { return currentList[currentCommandIndex]; }
        }

        public CommandListsManager(CommandsContainer availableCommands)
        {
            currentCommandList = ListType.New;
            anyCommandPresent = false;
            this.availableCommands = availableCommands;
            initializeCurrentCommandList();
        }

        public void SetCurrentList()
        {
            currentList = currentCommandList == ListType.New ? availableCommands.News : availableCommands.Runnings;
        }

        #region indice dei comandi da processare
        private void initializeCurrentCommandList()
        {
            if (availableCommands == null)
            {
                currentCommandList = ListType.None;
            }
            else
            {
                if (availableCommands.News == null || availableCommands.News.Count == 0)
                {
                    if (availableCommands.Runnings == null || availableCommands.Runnings.Count == 0)
                    {
                        //Se non ci sono comandi nè new nè running metto l'indice a None
                        currentCommandList = ListType.None;
                    }
                    else
                    {
                        //Se ci sono solo comandi running metto l'indice a Running
                        currentCommandList = ListType.Running;
                    }
                }
            }

            anyCommandPresent = currentCommandList != ListType.None;
        }

        public void updateCurrentCommandIndex()
        {
            if (currentCommandList == ListType.New)
            {
                if (currentCommandIndex < availableCommands.News.Count - 1)
                {
                    currentCommandIndex++;
                }
                else
                {
                    if (availableCommands.Runnings.Count == 0)
                    {
                        currentCommandList = ListType.None;
                        currentCommandIndex = 0;
                    }
                    else
                    {
                        currentCommandList = ListType.Running;
                        currentCommandIndex = 0;
                    }
                }
            }
            else if (currentCommandList == ListType.Running)
            {
                if (currentCommandIndex < availableCommands.Runnings.Count - 1)
                {
                    currentCommandIndex++;
                }
                else
                {
                    currentCommandList = ListType.None;
                    currentCommandIndex = 0;
                }
            }
        }
        #endregion indice dei comandi da processare
    }
}
