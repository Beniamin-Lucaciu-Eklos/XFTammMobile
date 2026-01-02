using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketItronCyble5LoRaStrategy : PacketItronBaseLoRaStrategy
    {
        public PacketItronCyble5LoRaStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketItronCyble5LoRaDataManager(idtlt, (TimeZoneHelper.Zone)_anagrafica.TMZ, true, TimeSpan.FromHours(_anagrafica.OFGC), _anagrafica.Parameters.parameters.AUX);
        }
    }
}
