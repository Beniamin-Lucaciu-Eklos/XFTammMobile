using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketDiehlCoronaStrategy : PacketDiehlBaseStrategy
    {
        public PacketDiehlCoronaStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new Packet_Diehl_Corona_DataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_GAS);
        }
    }
}
