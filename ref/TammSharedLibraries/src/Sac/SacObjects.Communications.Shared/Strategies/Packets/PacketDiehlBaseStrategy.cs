using System;
using System.Linq;
using SharedDataStore;

namespace SACObjects.Communications.Strategies.Packets
{
    public abstract class PacketDiehlBaseStrategy : AbstractPacketBaseStrategy
    {
        protected PacketDiehlBaseStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, null)
        {
            _securityHelper = new DiehlSecurityHelper(anagrafica);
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

    internal class DiehlSecurityHelper : SecurityHelper
    {
        public DiehlSecurityHelper(StrategyRegistryEnhanced anagrafica) : base(anagrafica)
        { }

        protected override byte[] Decrypter(byte[] data, byte[] key, byte[] iv)
        {
            if (key.Length > 0)
                return AESCryptoHelper.DecryptAes128Cbc(data, key, iv, AESCryptoHelper.CryptoSource.Watertech);
            else
                return data;
        }

        protected override byte[] ExtractIV(PushMessage push)
        {
            byte[] source = push.Payload;
            byte[] Result = new byte[2 * 8];
            Array.Copy(source, 2, Result, 0, 8);
            for (int i = 8; i < (2 * 8); i++)
            {
                Result[i] = source[11];
            }
            return Result;
        }

        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            return push.Payload.Skip(15).ToArray();
        }

        protected override bool DecodeCheckPassed(PushMessage push, byte[] data)
        {
            return data[0] == 0x2F && data[1] == 0x2F;
        }
    }
}
