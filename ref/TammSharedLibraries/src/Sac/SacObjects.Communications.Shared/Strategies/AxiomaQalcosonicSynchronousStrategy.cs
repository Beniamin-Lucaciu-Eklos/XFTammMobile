using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies.SynchronousPacket;
using SharedDataStore;
using System;
using System.Linq;


namespace SACObjects.Communications.Strategies
{
    public class AxiomaQalcosonicSynchronousStrategy : SyncEncryptedPacketStrategy
    {
        public AxiomaQalcosonicSynchronousStrategy(AXAPProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            DeviceType = DeviceConfiguration.tExtension.WaterMeter;
        }

        protected new AXAPProtocol Protocol { get { return (AXAPProtocol)baseProtocol; } }
        
        CoapMessage Coap;
        bool IsUnencryptedFrame;
        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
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
        public override IStrategyResult DecodeSinglePayload(PushMessage dataMessage)
        {
            Coap = new CoapMessage(dataMessage.Payload);
            IsUnencryptedFrame = UnencryptedFrame(Coap.Payload);
            return base.DecodeSinglePayload(dataMessage);
        }

        protected override byte[] Decrypter(byte[] Data, byte[] Key, byte[] IV)
        {
            if (IsUnencryptedFrame)
                return Data;
            byte[] myIV = IV.ToArray();
            myIV[15] = 1;
            byte[] Decrypted = AESCryptoHelper.AesCtrTransform(Data, Key, myIV);


            int blocchi_pieni = Decrypted.Length >> 4;

            byte[] result2 = new byte[blocchi_pieni * 14];

            //Verifica FFFF finali di ciascun blocco
            for (int i = 0; i < blocchi_pieni; i++)
            {
                if (Decrypted[(i << 4) + 14] == 0xFF && Decrypted[(i << 4) + 15] == 0xFF)
                {
                    Array.Copy(Decrypted, i << 4, result2, i * 14, 14);
                }
                else
                    return new byte[0];  
            }
            return result2;
        }

        private bool UnencryptedFrame(byte[] data) 
        {
            return data[0] == 0x01 && data[1] == 0x00;
        }

        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            // Controllo sulla trama cifrata o no.
            if (IsUnencryptedFrame)
                return Coap.Payload;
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

        protected override bool PacketValidityCheckPassed(PushMessage push)
        {
            int CoapHeaderLength = push.Payload.Length - Coap.Payload.Length;
            //Verifica CRC tenendo presente che è calcolato sul payload COAP con la lenght impostata a 0
            byte[] tmp = push.Payload.Skip(CoapHeaderLength).Take(Coap.Payload.Length - 2).ToArray();
            tmp[3] = tmp[4] = 0;
            UInt16 CrcCalcolato = CRC16_CCITT.Crc.Calculate(tmp);
            UInt16 CrcTrasmesso = BitConverter.ToUInt16(push.Payload, push.Payload.Length - 2);
            return (CrcCalcolato == CrcTrasmesso);
        }

        protected override bool MessageValidityCheckPassed(PushMessage push, byte[] data)
        {
            //Verifica che l'IDTLT nel payload cifrato sia lo stesso presente in chiaro
            int CoapHeaderLength = push.Payload.Length - Coap.Payload.Length;
            return Enumerable.SequenceEqual(push.Payload.Skip(CoapHeaderLength + 5).Take(4), IsUnencryptedFrame ? data.Skip(5).Take(4) : data.Take(4));
        }

        protected override void RebuildDataMessage(PushMessage dataMessage, byte[] decryptedPayload) 
        {
            dataMessage.Payload = IsUnencryptedFrame ? decryptedPayload.Skip(5).Take(decryptedPayload.Length - 5).ToArray() : decryptedPayload;
        }

        protected override Packet_DataManager SetupDataManager()
        {
            return new PacketAxiomaQalcosonicDataManager(anagrafica.IDTLT, (TimeZoneHelper.Zone)anagrafica.TMZ, false, TimeSpan.FromHours(anagrafica.OFGC));
        }
    }
}
