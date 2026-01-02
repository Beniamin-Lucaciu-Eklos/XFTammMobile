using PersistentStore;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUnitsPP4ZennerNbiotStrategy : DlmsUnitsPP4ZennerStrategy
    {
        public DlmsUnitsPP4ZennerNbiotStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTs12CommandsFromMdm(this, true, false, UNITSType.TCP_NBIOT);
            }
        }       
    }
}


