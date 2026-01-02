using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketWinccoaStrategy : AbstractPacketBaseStrategy
    {
        public PacketWinccoaStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketWinccoaDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, false, TimeSpan.FromHours(_anagrafica.OFGC));
        }

        protected override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            return -1;    //Non mi interessa creare TM perchè sono solo valori istantanei
        }
    }  
}
