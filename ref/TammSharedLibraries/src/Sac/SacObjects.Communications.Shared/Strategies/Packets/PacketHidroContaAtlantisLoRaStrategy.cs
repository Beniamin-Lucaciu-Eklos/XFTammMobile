using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketHidroContaAtlantisLoRaStrategy : AbstractPacketBaseStrategy
    {
        public PacketHidroContaAtlantisLoRaStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        { }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketHidroContaAtlantisLoRaDataManager(idtlt, (TimeZoneHelper.Zone)_anagrafica.TMZ, true, TimeSpan.FromHours(_anagrafica.OFGC));
        }

        protected override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vm_g:
                    return 0;
                case OutType.Qm_1h:
                    return 1;
                default:
                    return -1;
            }
        }

        protected override bool PacketValidityCheckPassed(PushMessage push)
        {
            //Mi aspetto 2 tipi di msg. Status report e Alarm notification
            int check = push.Payload[0] >> 4;
            return check == 9 || check == 11 || check == 13;
        }
    }
}
