using PersistentStore;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4ZennerNbIoTStrategyTnv : DlmsUniTspp4ZennerStrategyTnv
    {
        public DlmsUniTspp4ZennerNbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTs12CommandsFromMdmTnv(this, true, false, UNITSType.TCP_NBIOT);
            }
        }       
    }
}


