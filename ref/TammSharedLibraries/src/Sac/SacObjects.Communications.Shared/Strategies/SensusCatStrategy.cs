using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class SensusCatStrategy : FtpCoreStrategy
    {
        public SensusCatStrategy(SensusCatProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, null)
        {
            BaseDataMan = new SensusCatDataManager(anagrafica.TMZ);
        }
    }
}


