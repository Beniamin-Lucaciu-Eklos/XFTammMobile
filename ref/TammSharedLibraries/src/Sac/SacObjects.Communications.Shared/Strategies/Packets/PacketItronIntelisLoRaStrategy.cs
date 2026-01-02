using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketItronIntelisLoRaStrategy : PacketItronBaseLoRaStrategy
    {
        public PacketItronIntelisLoRaStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketItronIntelisLoRaDataManager(idtlt, (TimeZoneHelper.Zone)_anagrafica.TMZ, true, TimeSpan.FromHours(_anagrafica.OFGC), _anagrafica.Parameters.parameters.AUX);
        }
    }
}
