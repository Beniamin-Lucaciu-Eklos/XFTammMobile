using SharedDataStore;
using System;
using System.Collections.Generic;

namespace PersistentStore
{
    //TODO [SAC_SHARED] to be registered as Singleton
    public interface ISacRedis
    {
        bool Available { get; }
        void AddCommandEntry(string key, CommandSubfolder subFolder, List<StrategyCommand> commands, bool checkEqualsValue, out List<Guid> commandCanceled);
        void AddFwDownloadStatus(string key, string fds);
        bool AddIpAddress(string Idtlt, string Address, TimeSpan? IpTTL = null);
        void AddModuleEntry(ModuleEntry mod, string key);
        void AddMultidropEntry(string key, string md, TimeSpan? expiry = null);
        void AddOutboundCallEntry(string key, OutboundCallEntry se);
        void AddPdrLdnCouple(string pdr, string ldn);
        void AddPdrManuCouple(string pdr, string manuNumber);
        bool AddRTConn(RTConnection Conn, string key, TimeSpan? TTL = null);
        bool AddSACAddress(string Key, SacInfo SacInfo);
        void AddSlaEntry(string key, SlaEntry se);
        void AddStrategyRegistry(DeviceRegistry sr);
        void AddStringItem(string key, string valore);
        void AddTraceMeasureLastTimeEntry(string key, TraceMeasureEntry entry);
        void AddTraceMeasureRangeEntry(string key, TraceMeasureEntry entry);
        void Add_RSDED_ChannelsPresence(string kpdr, ChannelsPresence channelsPresence);
        void Add_RSDED_ConfigWriteSmsAnswer(string kpdr, List<string> smsList);
        void Add_RSDED_ConfigWriteSmsAnswer(string kpdr, string sms);
        void Add_RSDED_PeriodicRequest(string kpdr, RSDED_PeriodicRequestType tipo);
        bool BeginIdtltConfigChange(string idtlt);
        void Clear_RSDED_ConfigWriteSmsAnswer(string kpdr);
        void DelDisconnectionProfile(int key);
        void DeleteAllOutboundCallEntry(TipoCall Tipo);
        void DeleteAllSlaEntry();
        void DeleteAllStrategyRegistry();
        void DeleteAllTraceMeasureLastTimeEntry();
        void DeleteAllTraceMeasureRangeEntry();
        void DeleteCommandsForSubFolder(string key, CommandSubfolder subFolder);
        void DeleteDataRetention(string Idtlt);
        void DeleteFwDownloadStatus(string key);
        void DeleteOutboundCallEntry(string key);
        void DeleteStrategyRegistry(string idtlt);
        void DelIpAddress(string Idtlt);
        bool DelRTConnection(string Key);
        void DelSACAddress(string Key);
        bool EditFirmwareEntry(byte[] fileData, string fileName, bool delete);
        bool EndIdtltConfigChange(string idtlt);
        bool EstablishConnection();
        void FindAndRemoveTktFileCommand(string key, Guid ticket);
        void GetAllCommandForDevice(string key, out List<StrategyCommand> lInbox, out List<StrategyCommand> lRunning);
        List<StrategyCommand> GetSpecificCommandsForDevice(string key, CommandSubfolder folder);
        Dictionary<string, T> GetAllDict<T>(string groupPrefix);
        IDictionary<string, T> GetAllElements<T>(string groupPrefix);
        IEnumerable<string> GetAllFirmwares();
        Dictionary<string, ModuleEntry> GetAllModules();
        Dictionary<string, string> GetAllMultiDrop();
        Dictionary<string, OutboundCallEntry> GetAllOutboundCallEntry(TipoCall Tipo);
        Dictionary<string, RTConnection> GetAllRTConnections();
        Dictionary<string, SacInfo> GetAllSACAddress();
        Dictionary<string, SlaEntry> GetAllSlaEntry();
        Dictionary<string, DeviceRegistry> GetAllStrategyRegistry();
        Dictionary<string, TraceMeasureEntry> GetAllTraceMeasureLastTimeEntry();
        Dictionary<string, TraceMeasureEntry> GetAllTraceMeasureRangeEntry();
        List<T> GetAllValues<T>(string groupPrefix);
        List<string> GetAll_RSDED_ConfigWriteSmsAnswer(string kpdr);
        int GetAvailableEndpoints();
        DisconnectionProfile GetDisconnectionProfile(int key);
        bool GetDisconnectionProfile(int key, out DisconnectionProfile dp);
        string GetDownloadStatusForDevice(string key);
        FirmwareEntry GetFirmwareEntry(string key);
        string GetIpForDevice(string key);
        byte GetNextWriteDataBlock(string pdr);
        string GetPdrFromLDN(string ldn);
        string GetPdrFromMN(string mn);
        IEnumerable<string> GetSchemas(string filter);
        RTConnection GetSingleRTConnection(string Key);
        SacInfo GetSingleSACAddress(string Key);
        string GetSpecificMultidropEntry(string key);
        DeviceRegistry GetStrategyRegistry(string idtlt);
        string GetStringValue(string key);
        ChannelsPresence Get_RSDED_ChannelsPresence(string kpdr);
        RSDED_PeriodicRequestType Get_RSDED_PeriodicRequest(string kpdr);
        bool IsFirmwareLoaded(string key);
        bool IsLdnInCensimentoLdn(string ldn);
        bool IsMnInCensimentoMN(string mn);
        bool LockRTCon(string Id);
        void PublishChannel(string canale, string message);
        List<MeasureDescriptor> ReadDataRetention(string idtlt);
        bool RefreshKey(string Key, TimeSpan? TTL = null);
        bool RefreshTTL(string Key, TimeSpan? TTL = null);
        bool ReleaseRTCon(string Id);
        void Remove(string key);
        void RemoveFirmwares(IEnumerable<string> fws);
        void RemoveModuleEntry(string key);
        void RemoveMultidropEntry(string key);
        void Remove_RSDED_PeriodicRequest(string kpdr);
        void SetDisconnectionProfile(int key, DisconnectionProfile dp);
        void UnSubscribeChannel(string canale);
        bool UpdateCommandInSubFolder(string key, List<StrategyCommand> commands, CommandSubfolder subFolder);
        bool WriteDataRetention(string idtlt, List<MeasureDescriptor> Lmr);

        #region Parameters

        Parameters ReadParameters(string idtlt);
        Dictionary<string, Parameters> GetAllParametersAsDict();
        bool SetParametersDictionary(Dictionary<string, Parameters> parDict);
        void DeleteParameters(string idtlt);
        void DeleteAllParameters();
        int ParametersCount();
        bool WriteParameters(string idtlt, Parameters dtm);

        #endregion Parameters
    }
}
