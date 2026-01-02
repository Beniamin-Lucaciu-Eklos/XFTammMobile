using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.Strategies
{
    public interface ICtrBaseStrategy : IBaseStrategy
    {
        new ICtrBaseProtocol Protocol { get; }

        new ICtrDataManager DataManager { get; }

        bool AddNullValidityTrace(string IDTLT, DateTime when, OutType outType);

        void AddNullValidityTracesToSr(IStrategyResult sr);

        void AskForPeriodicData(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled);

        void AskForPeriodicDataPeriod0(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled);

        void AskForPeriodicDataPeriod1(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled);

        void AskForRegister(CtrObj[] categoryIDs, byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled, bool tmCheck);

        void AskForTrace(bool useTraceC, CtrObj[] categoryIDs, byte byChannel, byte[] passw, byte byPeriod, IStrategyResult sr, ref bool bResultFilled);

        void AskForTable(byte byChannel, byte[] passw, CtrStructs tableStructure, IStrategyResult sr, ref bool bResultFilled);

        void AskForEvents(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled);

        List<byte[]> BuildBackupTimedQueriesForCategoryAndSla(byte byChannel, byte[] passw, StrategyRegistryEnhanced srAnagrafica, DateTime period);

        List<byte[]> BuildBackupUntimedQueriesForCategoryAndSla(byte byChannel, byte[] passw, StrategyRegistryEnhanced srAnagrafica);

        TimeSpan CalculateTsDifference(DateTime deviceWhen);

        void ClearNullValidityTraceList(string sLogId);

        bool EstraiDatiAndMeasureAcquireRegister(object dataPack, IStrategyResult sr, CtrObj ctrObject, bool tmCheck, DateTime date);

        bool EstraiDatiAndMeasureAcquireTrace(object dataPack, IStrategyResult sr);

        bool GetClock(byte[] passw, IStrategyResult sr);

        ClockValue BuildClockValue(DateTime dt);

        bool SetClock(byte[] passw, ClockValue currentDeviceClock);

        void SendConfigurationStatus(byte byChannel, byte[] passw, CtrConfigurationChange modo);

        bool IsMeasurePresent(CtrObj ctrObject, DateTime when);

        (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendWriteExecutePacket(GeneralPacket reqData, byte byChannel);

        ClockValue SyncNow();

        (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendResetDiag(byte[] passw);

        (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendResetEvents(byte[] passw);

        (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFcall(byte[] passw, byte dceNumber, CtrFcallMode modo);

        (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFsosbat(byte[] passw, InfoSosBat[] infoSosBats);

        (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFdsig(byte[] passw, Sigilli idSigillo);

        (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFasig(byte[] passw, Sigilli idSigillo);

        int IndicativeNumberOfTraceRequests { get; set; }
    }
}