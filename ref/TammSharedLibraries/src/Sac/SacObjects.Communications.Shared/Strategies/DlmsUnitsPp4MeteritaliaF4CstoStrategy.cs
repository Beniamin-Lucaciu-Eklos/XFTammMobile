using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUnitsPP4MeteritaliaF4CstoStrategy : Dlms_UNITSpp4_Meteritalia_Strategy  // Clyde CS
    {
        public DlmsUnitsPP4MeteritaliaF4CstoStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {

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

