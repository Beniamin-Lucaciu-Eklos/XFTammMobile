using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketDiehlSharkyStrategy : PacketDiehlBaseStrategy
    {
        public PacketDiehlSharkyStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new Packet_Diehl_Sharky_DataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_GAS);
        }
    }
}
