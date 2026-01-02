using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketConthidraMyWaterLoRaStrategy : AbstractPacketBaseStrategy
    {
        public PacketConthidraMyWaterLoRaStrategy(StrategyRegistryEnhanced anagrafica) : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        {
            _securityHelper = new ConthidraSecurityHelper(anagrafica); //Lo instanzio anche senza KEY per poter fare il 'DecodeCheckPassed'
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketConthidraMyWaterLoRaDataManager(idtlt, (TimeZoneHelper.Zone)_anagrafica.TMZ, true, TimeSpan.FromHours(_anagrafica.OFGC));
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
    }

    internal class ConthidraSecurityHelper : SecurityHelper
    {
        public ConthidraSecurityHelper(StrategyRegistryEnhanced anagrafica) : base(anagrafica) { }

        protected override byte[] Decrypter(byte[] data, byte[] key, byte[] iv)
        {
            return (key is null) ? data : AESCryptoHelper.AesCtrTransform(data, key, iv);
        }

        protected override bool DecodeCheckPassed(PushMessage push, byte[] data)
        {
            // Controllo se il Frame Version è 3
            return data[0] >> 4 == 3;
        }
    }
}
