using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class DiehlUzbStrategy : FtpCoreStrategy
    {
        public DiehlUzbStrategy(DiehlUzbProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, null)
        {
            BaseDataMan = new DiehlUzbDataManager(anagrafica.TMZ);
        }
    }
}
