using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class PdrInfoSourceFake : IPdrInfoSource
{
    public bool GetRegistryByIDTLT(IdentifyData identifyData, out StrategyRegistryEnhanced anagrafica)
    {
        anagrafica = null;
        return false;
    }
    public CommandsContainer GetCommands(string kpdr) => null;

    public void SetCommandResults(string kpdr, List<MeterCommandResult> okCommands, List<MeterCommandResult> failedCommands, List<StrategyCommand> inProgressCommands, List<StrategyCommand> inboxCommands) { }

    public bool UpdateCODEVEs(string IDTLT, string CODEVE1, string CODEVE2, string CODEVE3, string CODEVE4, string CODEVE5) => false;

    public DateTime GetLastTimestamp(string kpdr, string Id) => DateTime.MinValue;

    public bool PDRExist(string pdr) => false;

    public void Load(IPdrInfoSource PdrCache) { }

    public byte[] GetFirmware(string FirmwareId) => null;
}
