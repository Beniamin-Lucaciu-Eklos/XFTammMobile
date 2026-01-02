using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Linq;


namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketAxiomaQalcosonicStrategy : AbstractPacketBaseStrategy
    {
        public PacketAxiomaQalcosonicStrategy(StrategyRegistryEnhanced anagrafica) : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        {
            //_securityHelper = new AxiomaSecurityHelper(anagrafica); Rimandato alla fase di verifica validità
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketAxiomaQalcosonicDataManager(idtlt, (TimeZoneHelper.Zone)_anagrafica.TMZ, false, TimeSpan.FromHours(_anagrafica.OFGC));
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

        //Solo se il pacchetto è cifrato viene costruito il SecurityHelper
        protected override bool PacketValidityCheckPassed(PushMessage push)
        {
            CoapMessage Coap = new CoapMessage(push.Payload);
            if (Coap.Payload[0] == 0x01 && Coap.Payload[1] == 0x00)
            {
                _securityHelper = new AxiomaNoSecurityHelper(_anagrafica, Coap);
                return true;
            }
            _securityHelper =  new AxiomaSecurityHelper(_anagrafica, Coap);
            int CoapPayloadSize = Coap.Payload.Length;
            //int CoapPayloadSize = (_securityHelper as AxiomaSecurityHelper).BuildCoapMessage(push.Payload);
            int CoapHeaderLength = push.Payload.Length - CoapPayloadSize;
            //Verifica CRC tenendo presente che è calcolato sul payload COAP con la lenght impostata a 0
            byte[] tmp = push.Payload.Skip(CoapHeaderLength).Take(CoapPayloadSize - 2).ToArray();
            tmp[3] = tmp[4] = 0;
            UInt16 CrcCalcolato = CRC16_CCITT.Crc.Calculate(tmp);
            UInt16 CrcTrasmesso = BitConverter.ToUInt16(push.Payload, push.Payload.Length - 2);
            return (CrcCalcolato == CrcTrasmesso);
        }

    }

    internal class AxiomaSecurityHelper : SecurityHelper
    {
        public AxiomaSecurityHelper(StrategyRegistryEnhanced anagrafica, CoapMessage coap) : base(anagrafica)
        {
            Coap = coap;
        }

        readonly CoapMessage Coap;

        protected override byte[] Decrypter(byte[] data, byte[] key, byte[] iv)
        {
            //Simone§ La modifica dell'IV andrebbe nell'estrazione dell'IV e le verifiche dei FFFF finali andrebbero fatte in fase di check
            byte[] myIV = iv.ToArray();
            myIV[15] = 1;
            byte[] Decrypted = AESCryptoHelper.AesCtrTransform(data, key, myIV);

            int BlocchiPieni = Decrypted.Length >> 4;

            byte[] Result = new byte[BlocchiPieni * 14];

            //Verifica FFFF finali di ciascun blocco
            for (int i = 0; i < BlocchiPieni; i++)
            {
                if (Decrypted[(i << 4) + 14] == 0xFF && Decrypted[(i << 4) + 15] == 0xFF)
                {
                    Array.Copy(Decrypted, i << 4, Result, i * 14, 14);
                }
                else
                    return new byte[0];
            }
            return Result;
        }

        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            byte[] result = new byte[Coap.Payload.Length - 11 - 2]; //COAP + Header.Length + CRC.Length
            Array.Copy(Coap.Payload, 11, result, 0, result.Length);
            return result;
        }

        protected override byte[] ExtractIV(PushMessage push)
        {
            byte[] result = new byte[16];
            result[0] = 0x01;
            Array.Copy(Coap.Payload, 5, result, 6, 6);
            return result;
        }

        protected override bool DecodeCheckPassed(PushMessage push, byte[] data)
        {
            //Verifica che l'IDTLT nel payload cifrato sia lo stesso presente in chiaro
            int CoapHeaderLength = push.Payload.Length - Coap.Payload.Length;
            return Enumerable.SequenceEqual(push.Payload.Skip(CoapHeaderLength + 5).Take(4), data.Take(4));
        }
    }

    internal class AxiomaNoSecurityHelper : SecurityHelper
    {
        public AxiomaNoSecurityHelper(StrategyRegistryEnhanced anagrafica, CoapMessage coap) : base(anagrafica)
        {
            Coap = coap;
        }

        readonly CoapMessage Coap;

        protected override byte[] Decrypter(byte[] data, byte[] key, byte[] iv)
        {
            return data;
        }

        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            return Coap.Payload.Skip(5).ToArray();
        }
    }
}
