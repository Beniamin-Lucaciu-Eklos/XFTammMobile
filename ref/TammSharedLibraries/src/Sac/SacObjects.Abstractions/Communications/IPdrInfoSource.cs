using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications
{
    public interface IPdrInfoSource
    {
        bool GetRegistryByIDTLT(IdentifyData identifyData, out StrategyRegistryEnhanced anagrafica);

        CommandsContainer GetCommands(string kpdr);

        void SetCommandResults(string kpdr, List<MeterCommandResult> okCommands, List<MeterCommandResult> failedCommands, List<StrategyCommand> inProgressCommands, List<StrategyCommand> inboxCommands);

        bool UpdateCODEVEs(string IDTLT, string CODEVE1, string CODEVE2, string CODEVE3, string CODEVE4, string CODEVE5);

        DateTime GetLastTimestamp(string kpdr, string Id);

        bool PDRExist(string pdr);

        void Load(IPdrInfoSource PdrCache);

        byte[] GetFirmware(string FirmwareId);
    }
}
