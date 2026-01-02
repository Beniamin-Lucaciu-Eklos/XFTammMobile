using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketConthidraSmartIoLoRaStrategy : AbstractPacketBaseStrategy
    {
        public PacketConthidraSmartIoLoRaStrategy(StrategyRegistryEnhanced anagrafica) : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        {
            // Unencrypted Telegram
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketConthidraSmartIoLoRaDataManager(idtlt, (TimeZoneHelper.Zone)_anagrafica.TMZ, true, TimeSpan.FromHours(_anagrafica.OFGC));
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
        protected override bool PacketValidityCheckPassed(PushMessage push)
        {
            return push.Payload.Length == 51 && push.Payload[0] >= 0x10 && push.Payload[0] <= 0x16; 
        }
    }
}
