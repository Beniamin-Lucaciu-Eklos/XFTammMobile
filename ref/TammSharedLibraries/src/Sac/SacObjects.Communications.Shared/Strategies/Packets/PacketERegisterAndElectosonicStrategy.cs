using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketERegisterAndElectosonicStrategy : AbstractPacketBaseStrategy
    {
        public PacketERegisterAndElectosonicStrategy(StrategyRegistryEnhanced anagrafica) : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketERegisterAndElectosonicDataManager(idtlt, _anagrafica.COST, (TimeZoneHelper.Zone)_anagrafica.TMZ, true, TimeSpan.FromHours(_anagrafica.OFGC));
        }

        protected override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vm_g:
                    return 0;
                case OutType.Qm_1h:
                    return 1;
                case OutType.Tot_Vm_h:
                    return 2;
                default:
                    return -1;
            }
        }
    }
}
