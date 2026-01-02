using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class SiemensUH50NbIoTStrategy : NotSupportedStrategy
    {
        public SiemensUH50NbIoTStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandscontainer)
            : base(protocol, anagrafica, commandscontainer)
        { }
    }
}
