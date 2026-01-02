using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketMidometNbiotStrategy : AbstractPacketBaseStrategy
    {
        public PacketMidometNbiotStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        {
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketMidometNbiotDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, false, TimeSpan.FromHours(_anagrafica.OFGC));
        }

        protected override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vm_g:
                    return 0;
                case OutType.Qm:
                    return 1;
                default:
                    return -1;
            }
        }

        protected override void InsertTmOrRemoveMeasures(IStrategyResult sr)
        {
            MeterReading Mr = sr.Readings.FirstOrDefault(t => t.PhysicalQuantity == OutType.Tot_Vm_g);
            if (Mr != null && !_anagrafica.Parameters.MeasureAcquiredWithPeriod(OutType.Tot_Vm_g, Mr.Timestamp))
                sr.Readings = new List<MeterReading>();
        }
    }
}
