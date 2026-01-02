using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.Strategies
{
    public interface IBaseStrategy
    {
        List<MeterCommandResult> CommandExecutionStatusDone { get; }
        List<MeterCommandResult> CommandExecutionStatusFailed { get; }
        List<StrategyCommand> CommandExecutionStatusRunning { get; }
        List<StrategyCommand> CommandExecutionStatusUndone { get; }
        string IDTLT { get; }
        bool IsCommunicationBroken { get; }
        
        IBaseProtocol Protocol { get; }

        IBaseDataManager DataManager { get; }

        MeterCommunicationResult ExecuteResult { get; }

        void ApplyModule(IStrategyResult sr);
        void End();
        IStrategyResult Execute(CommunicationMode communicationMode);
        bool ExecuteRequest(BaseStrategy.Request rt, IStrategyResult sr, byte[] passw);
        bool ExecuteRequest(BaseStrategy.Request rt, IStrategyResult sr, byte[] passw, byte byChannel);
        ConnectionType GetConnectionType(IBaseProtocol protocol, InboundCommunicationMode Mci);
        DaysInterval GetMensile(DateTime timestamp);
        ServiceType GetService(Costruttore Cost);
        int GrandezzaPerTraceMeasure(OutType Grandezza);
        bool IsSetClockEnabled();
        void NetworkMonitoringHandle(IStrategyResult sr);
        void OffLineExecute(IStrategyResult sr);
        void RemoveTodayTmFor(OutType ot, DateTime communicationStartTime);
        void SetCommandsToExecute(CommandsContainer commandsContainer);
        void Terminate();
        void UpdateTraceMeasureDTM(IStrategyResult sr);
    }
}