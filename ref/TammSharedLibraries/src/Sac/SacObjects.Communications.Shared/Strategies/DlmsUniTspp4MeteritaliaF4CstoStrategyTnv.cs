using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4MeteritaliaF4CstoStrategyTnv : DlmsUniTspp4MeteritaliaStrategyTnv  // Clyde CS
    {
        public DlmsUniTspp4MeteritaliaF4CstoStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
        }

        protected override byte[] GetSacSysT
        {
            get
            {
                return new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 };
            }
        }
    }
}
