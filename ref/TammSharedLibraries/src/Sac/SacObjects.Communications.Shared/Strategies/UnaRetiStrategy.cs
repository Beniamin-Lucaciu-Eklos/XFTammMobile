using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class UnaRetiStrategy : FtpCoreStrategy
    {
        public UnaRetiStrategy(UnaRetiProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, null)
        {
            BaseDataMan = new UnaRetiDataManager(anagrafica.TMZ);
        }
    }
}
