using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketDiehlOmsStrategy : MBusUni13757Strategy
    {
        public PacketDiehlOmsStrategy(StrategyRegistryEnhanced anagrafica, Protocols.BaseProtocol protocol = null)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, protocol)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketDiehlOmsDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_H2O);
        }
    }
}
