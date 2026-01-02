using PersistentStore;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Threading;
using TammMobile.Core.App;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacRedis : ITMSacRedis
{
    public TMSacRedis()
    {
        WdbManager = new TMWdbManager();
    }

    public bool Available { get; }

    public ITMWdbManager WdbManager { get; }

    public List<Guid> AddCommandEntry(string key, CommandSubfolder subFolder, List<StrategyCommand> commands, bool checkEqualsValue)
    {
        return new List<Guid>();
    }

    public void AddFwDownloadStatus(string key, string fds)
    {
    }

    public bool AddIpAddress(string Idtlt, string Address, TimeSpan? IpTTL = null) => false;

    public void AddModuleEntry(ModuleEntry mod, string key)
    {
    }

    public void AddMultidropEntry(string key, string md, TimeSpan? expiry = null)
    {
    }

    public void AddOutboundCallEntry(string key, OutboundCallEntry se)
    {
    }

    public void AddPdrLdnCouple(string pdr, string ldn)
    {
    }

    public void AddPdrManuCouple(string pdr, string manuNumber)
    {
    }

    public bool AddRTConn(RTConnection Conn, string key, TimeSpan? TTL = null) => false;

    public bool AddSACAddress(string Key, SacInfo SacInfo) => false;

    public void AddSlaEntry(string key, SlaEntry se)
    {
    }

    public void AddStrategyRegistry(DeviceRegistry sr)
    {
    }

    public void AddStringItem(string key, string valore)
    {
    }

    public void AddTraceMeasureLastTimeEntry(string key, TraceMeasureEntry entry)
    {
    }

    public void AddTraceMeasureRangeEntry(string key, TraceMeasureEntry entry)
    {
    }

    public void Add_RSDED_ChannelsPresence(string kpdr, ChannelsPresence channelsPresence)
    {
    }

    public void Add_RSDED_ConfigWriteSmsAnswer(string kpdr, List<string> smsList)
    {
    }

    public void Add_RSDED_ConfigWriteSmsAnswer(string kpdr, string sms)
    {
    }

    public void Add_RSDED_PeriodicRequest(string kpdr, RSDED_PeriodicRequestType tipo)
    {
    }

    public bool BeginIdtltConfigChange(string idtlt) => false;

    public void Clear_RSDED_ConfigWriteSmsAnswer(string kpdr)
    {
    }

    public void DelDisconnectionProfile(int key)
    {
    }

    public void DeleteAllOutboundCallEntry(TipoCall Tipo)
    {
    }

    public void DeleteAllSlaEntry()
    {
    }

    public void DeleteAllStrategyRegistry()
    {
    }

    public void DeleteAllTraceMeasureLastTimeEntry()
    {
    }

    public void DeleteAllTraceMeasureRangeEntry()
    {
    }

    public void DeleteCommandsForSubFolder(string key, CommandSubfolder subFolder)
    {
    }

    public void DeleteDataRetention(string Idtlt)
    {
    }

    public void DeleteFwDownloadStatus(string key)
    {
    }

    public void DeleteOutboundCallEntry(string key)
    {
    }

    public void DeleteStrategyRegistry(string idtlt)
    {
    }

    public void DelIpAddress(string Idtlt)
    {
    }

    public bool DelRTConnection(string Key) => false;

    public void DelSACAddress(string Key)
    {
    }

    public bool AddFirmwareEntry(string fileName, byte[] fileData) => false;

    public bool EndIdtltConfigChange(string idtlt) => false;

    public bool EstablishConnection() => false;

    public void FindAndRemoveTktFileCommand(string key, Guid ticket)
    {
    }

    public void GetAllCommandForDevice(string key, out List<StrategyCommand> lInbox, out List<StrategyCommand> lRunning)
    {
        lInbox = new List<StrategyCommand>();
        lRunning = new List<StrategyCommand>();
    }

    public Dictionary<string, T> GetAllDict<T>(string groupPrefix)
    {
        return new Dictionary<string, T>();
    }

    public IDictionary<string, T> GetAllElements<T>(string groupPrefix)
    {
        return new Dictionary<string, T>();
    }

    public IEnumerable<string> GetAllFirmwares()
    {
        yield break;
    }

    public Dictionary<string, ModuleEntry> GetAllModules()
    {
        return new Dictionary<string, ModuleEntry>();
    }

    public Dictionary<string, string> GetAllMultiDrop()
    {
        return new Dictionary<string, string>();
    }

    public Dictionary<string, OutboundCallEntry> GetAllOutboundCallEntry(TipoCall Tipo)
    {
        return new Dictionary<string, OutboundCallEntry>();
    }

    public Dictionary<string, RTConnection> GetAllRTConnections()
    {
        return new Dictionary<string, RTConnection>();
    }

    public Dictionary<string, SacInfo> GetAllSACAddress()
    {
        return new Dictionary<string, SacInfo>();
    }

    public Dictionary<string, SlaEntry> GetAllSlaEntry()
    {
        return new Dictionary<string, SlaEntry>();
    }

    public Dictionary<string, DeviceRegistry> GetAllStrategyRegistry()
    {
        return new Dictionary<string, DeviceRegistry>();
    }

    public Dictionary<string, TraceMeasureEntry> GetAllTraceMeasureLastTimeEntry()
    {
        return new Dictionary<string, TraceMeasureEntry>();
    }

    public Dictionary<string, TraceMeasureEntry> GetAllTraceMeasureRangeEntry()
    {
        return new Dictionary<string, TraceMeasureEntry>();
    }

    public List<T> GetAllValues<T>(string groupPrefix)
    {
        return new List<T>();
    }

    public List<string> GetAll_RSDED_ConfigWriteSmsAnswer(string kpdr)
    {
        return new List<string>();
    }

    public int GetAvailableEndpoints()
    {
        return 0;
    }

    public DisconnectionProfile GetDisconnectionProfile(int key)
    {
        return null;
    }

    public bool GetDisconnectionProfile(int key, out DisconnectionProfile dp)
    {
        dp = null;
        return false;
    }

    public string GetDownloadStatusForDevice(string key)
    {
        return null;
    }

    public FirmwareEntry GetFirmwareEntry(string key)
    {
        return null;
    }

    public string GetIpForDevice(string key)
    {
        return null;
    }

    public byte GetNextWriteDataBlock(string pdr)
    {
       return WdbManager.IncrementAndSaveCounter();
    }

    public string GetPdrFromLDN(string ldn)
    {
        return null;
    }

    public string GetPdrFromMN(string mn)
    {
        return null;
    }

    public IEnumerable<string> GetSchemas(string filter)
    {
        yield break;
    }

    public RTConnection GetSingleRTConnection(string Key)
    {
        return null;
    }

    public SacInfo GetSingleSACAddress(string Key)
    {
        return null;
    }

    public string GetSpecificMultidropEntry(string key)
    {
        return null;
    }

    public DeviceRegistry GetStrategyRegistry(string idtlt)
    {
        return null;
    }

    public string GetStringValue(string key)
    {
        return null;
    }

    public ChannelsPresence Get_RSDED_ChannelsPresence(string kpdr)
    {
        return null;
    }

    public RSDED_PeriodicRequestType Get_RSDED_PeriodicRequest(string kpdr)
    {
        return RSDED_PeriodicRequestType.None;
    }

    public bool IsFirmwareLoaded(string key) => false;

    public bool IsLdnInCensimentoLdn(string ldn) => false;

    public bool IsMnInCensimentoMN(string mn) => false;

    public bool LockRTCon(string Id) => false;

    public void PublishChannel(string canale, string message)
    {
    }

    public List<MeasureDescriptor> ReadDataRetention(string idtlt)
    {
        return new List<MeasureDescriptor>();
    }

    public bool RefreshKey(string Key, TimeSpan? TTL = null) => false;

    public bool RefreshTTL(string Key, TimeSpan? TTL = null) => false;

    public bool ReleaseRTCon(string Id) => false;

    public void Remove(string key)
    {
    }

    public void RemoveFirmwares(IEnumerable<string> fws)
    {
    }

    public void RemoveModuleEntry(string key)
    {
    }

    public void RemoveMultidropEntry(string key)
    {
    }

    public void Remove_RSDED_PeriodicRequest(string kpdr)
    {
    }

    public void SetDisconnectionProfile(int key, DisconnectionProfile dp)
    {
    }

    public void UnSubscribeChannel(string canale)
    {
    }

    public bool UpdateCommandInSubFolder(string key, List<StrategyCommand> commands, CommandSubfolder subFolder) => false;

    public bool WriteDataRetention(string idtlt, List<MeasureDescriptor> Lmr) => false;

    public List<StrategyCommand> GetSpecificCommandsForDevice(string key, CommandSubfolder folder) => new List<StrategyCommand>(0);

    public Parameters ReadParameters(string idtlt) => null;

    public Dictionary<string, Parameters> GetAllParametersAsDict() => new Dictionary<string, Parameters>(0);

    public bool SetParametersDictionary(Dictionary<string, Parameters> parDict) => false;

    public void DeleteParameters(string idtlt)
    {
    }

    public void DeleteAllParameters()
    {
    }

    public int ParametersCount() => 0;

    public bool WriteParameters(string idtlt, Parameters dtm) => false;
}
