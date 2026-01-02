using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacInfoSourceForReceivingService : IPdrInfoSource
{
    public bool GetRegistryByIDTLT(IdentifyData identifyData, out StrategyRegistryEnhanced anagrafica)
    {
        anagrafica = null;
        return false;
    }


    public void SetCommandResults(string kpdr, List<MeterCommandResult> okCommands, List<MeterCommandResult> failedCommands, List<StrategyCommand> inProgressCommands, List<StrategyCommand> inboxCommands)
    {
    }

    public bool UpdateCODEVEs(string IDTLT, string CODEVE1, string CODEVE2, string CODEVE3, string CODEVE4, string CODEVE5) => false;

    public CommandsContainer GetCommands(string kpdr) => null;

    public DateTime GetLastTimestamp(string kpdr, string Id) => DateTime.MinValue;

    public bool PDRExist(string pdr) => true;

    public void Load(IPdrInfoSource PdrCache) { }

    public byte[] GetFirmware(string FirmwareId) => null;
}
