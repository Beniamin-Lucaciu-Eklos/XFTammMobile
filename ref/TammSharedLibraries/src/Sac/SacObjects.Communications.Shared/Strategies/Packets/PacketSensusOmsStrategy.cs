using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketSensusOmsStrategy : MBusUni13757Strategy
    {
        public PacketSensusOmsStrategy(StrategyRegistryEnhanced anagrafica, Protocols.BaseProtocol protocol = null)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, protocol)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketSensusOmsDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_H2O);
        }
    }
}
