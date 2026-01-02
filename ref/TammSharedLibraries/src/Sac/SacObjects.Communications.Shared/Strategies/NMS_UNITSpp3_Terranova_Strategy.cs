using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class NMS_UNITSpp3_Terranova_Strategy: NMS_UNITSpp3_Strategy
    {
        public NMS_UNITSpp3_Terranova_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            _Protocol.InvokeIdCheck = false;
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
