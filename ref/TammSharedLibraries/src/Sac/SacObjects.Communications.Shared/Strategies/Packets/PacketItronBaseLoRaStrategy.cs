using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Communications.Strategies.Packets
{
    public abstract class PacketItronBaseLoRaStrategy : AbstractPacketBaseStrategy
    {
        public PacketItronBaseLoRaStrategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        {
            _securityHelper = new ItronSecurityHelper(anagrafica);
        }

        protected override bool PacketValidityCheckPassed(PushMessage push)
        {
            UInt32? Cmac = ItronSecurityHelper.GetCmac(push.Payload);
            if (Cmac is null)
                return true;
            //la Chiave di Authenticazione per il calcolo del CMAC va messa nella Key_Garante
            UInt32 CmacCalcolato = CalculateCmac(push.Payload.Take(push.Payload.Length - 4).ToArray(), StringByteHelper.StringToByteArray(_anagrafica.KEY_GARANTE));
            return CmacCalcolato == Cmac.Value;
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

        //protected override void InsertTmOrRemoveMeasures(IStrategyResult sr)
        //{
        //    sr.Readings = sr.Readings.Distinct(new MeterReadingComparer()).ToList();

        //    MeterReading Mr = sr.Readings.FirstOrDefault(t => t.PhysicalQuantity == OutType.Tot_Vm_g);
        //    if (Mr != null && !_anagrafica.Parameters.MeasureAcquiredWithPeriod(OutType.Tot_Vm_g, Mr.Timestamp))
        //        sr.Readings = new List<MeterReading>();
        //}

        private UInt32 CalculateCmac(byte[] Encrypted_Data, byte[] authKey)
        {
            byte[] res = AES_CMAC.Calcola(Encrypted_Data, authKey);
            return BitConverter.ToUInt32(res, 0);
        }
    }

    internal class ItronSecurityHelper : SecurityHelper
    {
        public ItronSecurityHelper(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica) { }

        byte Preamble;
        SecurityLevel FrameFormat;
        byte[] MessageCounter;
        byte[] DataPayload;

        public override MeterCommunicationResult DecryptPayload(PushMessage dataMessage)
        {
            ExtractSecurityInfo(dataMessage.Payload);
            return base.DecryptPayload(dataMessage);
        }

        private void ExtractSecurityInfo(byte[] msg)
        {
            Preamble = msg[0];
            FrameFormat = (SecurityLevel)((msg[0] >> 6) & 3);
            MessageCounter = msg.Skip(1).Take(2).ToArray();
            int CmacLen = (FrameFormat == SecurityLevel.SecurityHight) ? 4 : 0;
            DataPayload = msg.Skip(3).Take(msg.Length - 3 - CmacLen).ToArray();
        }

        public static UInt32? GetCmac(byte[] data)
        {
            if ((data[0] >> 6) != 0) //SecurityLevel != Hight
                return null;
            return BitConverter.ToUInt32(data, data.Length - 4);
        }

        protected override byte[] ExtractIV(PushMessage push)
        {
            //DevEUI(8 bytes) + msg Counter (2 bytes) + 000000000000
            byte[] result = new byte[16];
            byte[] devEui = StringByteHelper.StringToByteArray(Anagrafica.IDTLT);
            Array.Reverse(devEui);
            byte[] init = devEui.Concat(MessageCounter).ToArray();
            Array.Copy(init, 0, result, 0, init.Length);
            return result;
        }

        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            return DataPayload;
        }

        protected override byte[] Decrypter(byte[] Data, byte[] Key, byte[] IV)
        {
            if (FrameFormat == SecurityLevel.SecurityLow || FrameFormat == SecurityLevel.Rfu)
                return Data;
            return AESCryptoHelper.AesCtrTransform(Data, Key, IV);
        }

        protected override void RebuildDataMessage(PushMessage dataMessage, byte[] decryptedPayload)
        {
            dataMessage.Payload = (new byte[] { Preamble }).Concat(MessageCounter).Concat(decryptedPayload).ToArray();
        }

        public enum SecurityLevel
        {
            SecurityHight = 0,
            SecurityMedium = 1,
            SecurityLow = 2,
            Rfu = 3,
        }
    }
}
