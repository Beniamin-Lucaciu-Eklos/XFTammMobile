using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketWatertechSonataStrategy : PacketWatertechBStrategy
    {
        public PacketWatertechSonataStrategy(StrategyRegistryEnhanced anagrafica, Protocols.WatertechProtocol protocol = null)   //Potrebbe essere necessario inserire il protocollo qualora ci fosse necessità di inviare comandi
            : base(anagrafica)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketWatertechSonataDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_H2O);
        }
    }
}