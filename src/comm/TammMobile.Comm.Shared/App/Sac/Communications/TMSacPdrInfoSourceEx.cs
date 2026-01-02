using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace TammMobile.Comm.Shared.Sac;

public interface ITMPdrInfoSourceEx
{
    void LoadAnagrafica(StrategyRegistryEnhanced anagrafica);
}

public class TMSacPdrInfoSourceEx : IPdrInfoSource, ITMPdrInfoSourceEx
{
    private StrategyRegistryEnhanced _mobileAnagrafica;

    public void LoadAnagrafica(StrategyRegistryEnhanced anagrafica)
    {
        _mobileAnagrafica = anagrafica;
    }

    public bool GetRegistryByIDTLT(IdentifyData identifyData, out StrategyRegistryEnhanced anagrafica)
    {
        anagrafica = _mobileAnagrafica;
        return _mobileAnagrafica is not null;
    }

    public CommandsContainer GetCommands(string kpdr) => null;

    public byte[] GetFirmware(string FirmwareId) => null;

    public DateTime GetLastTimestamp(string kpdr, string Id) => default;

    public bool PDRExist(string pdr) => false;

    public void SetCommandResults(string kpdr, List<MeterCommandResult> okCommands, List<MeterCommandResult> failedCommands, List<StrategyCommand> inProgressCommands, List<StrategyCommand> inboxCommands)
    {
    }

    public void Load(IPdrInfoSource PdrCache)
    {
    }

    public bool UpdateCODEVEs(string IDTLT, string CODEVE1, string CODEVE2, string CODEVE3, string CODEVE4, string CODEVE5) => false;
}
