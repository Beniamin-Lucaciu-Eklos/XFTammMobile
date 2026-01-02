using SharedDataStore;
using SACObjects.Communications.Protocols;

namespace SACObjects.Communications.Strategies
{
    public class NmsUniTspp3TerranovaStrategyTnv : NmsUniTspp3StrategyTnv
    {
        public NmsUniTspp3TerranovaStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            dlmsProtocolTnv.InvokeIdCheck = false;
        }

        protected override byte Build_WhiteListControlInformation(MacAddress mac)
        {
            if (mac.Indirizzo[0] == 0x93 && mac.Indirizzo[1] == 0x36) //ldn(MTS) -> mac(0x9336) Metersit
                return LIGHT_SYNC_ENABLED;
            else
                return base.Build_WhiteListControlInformation(mac);
        }
    }
}
