using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketGreinerLoRaStrategy : AbstractPacketBaseStrategy
    {
        public PacketGreinerLoRaStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        {
            _securityHelper = new GreinerSecurityHelper(anagrafica);
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new GreinerLoRaDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, true, TimeSpan.FromHours(_anagrafica.OFGC));
        }

        protected override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vm_g:
                    return 0;
                default:
                    return -1;
            }
        }

        protected override bool PacketValidityCheckPassed(PushMessage push)
        {
            // controllo la lounghezza del pacchetto
            return (push.Payload[0] == 00 || push.Payload[0] == 32 || push.Payload[0] == 64);
        }
    }

    internal class GreinerSecurityHelper : SecurityHelper
    {
        public GreinerSecurityHelper(StrategyRegistryEnhanced anagrafica) : base(anagrafica) { }

        protected override byte[] Decrypter(byte[] Data, byte[] Key, byte[] IV)
        {
            switch (IV[0])
            {
                case 0x00:
                    return Data;
                case 0x40:
                    return AESCryptoHelper.AesCtrTransform(Data, Key, IV);
                case 0x20:
                    List<byte> Result = new List<byte>();
                    List<byte[]> lBlock = ListHelper.SplitArray(Data, 16).ToList();
                    for (int i = 0; i < lBlock.Count; i++)
                    {
                        IV[9] = (byte)i;
                        LoggerManager.Debug($"Id {Anagrafica.IDTLT} - IV of block {i} {StringByteHelper.ByteArrayToString(IV)}");
                        byte[] decrypt = AESCryptoHelper.AesCtrTransform(lBlock[i], Key, IV);
                        LoggerManager.Debug($"Id {Anagrafica.IDTLT} - Decrypted msg of block {i} {StringByteHelper.ByteArrayToString(decrypt)}");
                        Result.AddRange(decrypt);
                    }
                    return Result.ToArray();
                default:
                    return new byte[0];
            }
        }

        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            // Rimozione della versione, Data e Serial Number (1 + 4 + 4)
            return push.Payload.Skip(9).ToArray();
        }

        protected override byte[] ExtractIV(PushMessage push)
        {
            // Versione + Unix Time + Serial Number + Padding(0)
            byte[] result = new byte[16];
            Array.Copy(push.Payload, 0, result, 0, 9);
            return result;
        }

        protected override bool DecodeCheckPassed(PushMessage push, byte[] data)
        {
            //Verifica CRC tenendo presente che è calcolato sul payload intero togliendo i due ultimi byte(CRC)
            byte[] tmp = push.Payload.Take(push.Payload.Length - 2).ToArray();
            UInt16 CrcCalcolato = CRC16_EN_13757.Crc.Calculate(tmp);
            UInt16 CrcTrasmesso = BitConverter.ToUInt16(push.Payload, push.Payload.Length - 2);
            return (CrcCalcolato == CrcTrasmesso);
        }

        protected override void RebuildDataMessage(PushMessage dataMessage, byte[] decryptedPayload)
        {
            // Header non cifratto + msg decifrato
            dataMessage.Payload = (dataMessage.Payload.Take(9).Concat(decryptedPayload)).ToArray();
        }
    }
}
