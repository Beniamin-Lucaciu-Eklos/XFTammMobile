using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Linq;

namespace SACObjects.Communications.Strategies.Packets
{
    public class PacketAxiomaLoRaStrategy : AbstractPacketBaseStrategy
    {
        public PacketAxiomaLoRaStrategy(StrategyRegistryEnhanced anagrafica, int monthsForValidation = 12)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter)
        {
            _securityHelper = new AxiomaLoRaSecuriyHelper(anagrafica, monthsForValidation);
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new PacketAxiomaLoRaDataManager(idtlt, (TimeZoneHelper.Zone)_anagrafica.TMZ, false, TimeSpan.FromHours(_anagrafica.OFGC));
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
            // Lunghezza dei vari payload, 5, 47, 48, 51
            return push.Payload.Length == 5 || push.Payload.Length == 47 || push.Payload.Length == 48 || push.Payload.Length == 51;
        }
}
    internal class AxiomaLoRaSecuriyHelper : SecurityHelper
    {
        public AxiomaLoRaSecuriyHelper(StrategyRegistryEnhanced anagrafica, int monthsForValidation)
            : base(anagrafica)
        {
            MonthsForValidation = monthsForValidation;
        }

        /// <summary>
        /// Parametro configurabile per poter eseguire i test con trame reali raccolte in passato
        /// </summary>
        int MonthsForValidation { get; set; }


        protected override byte[] Decrypter(byte[] data, byte[] key, byte[] iv)
        {
            if (data.Length == 5 || data.Length == 47) // sempre in chiaro
                return data;
            if (data.Length == 48)  // faccio la Decodifica
            {
                return AESCryptoHelper.DecryptAes128Cbc(data, key, iv, AESCryptoHelper.CryptoSource.Watertech);
            }
            if (data.Length == 51)  // se primo byte == 1 check sulla data. ! faccio la Decodifica
            {
                if (data[0] == 1 && ValidatePacketTimestamp(data, 1))
                    return data;
                byte[] Decrypt = AESCryptoHelper.DecryptAes128Cbc(data.Take(data.Length - 3).ToArray(), key, iv, AESCryptoHelper.CryptoSource.Watertech);
                return Decrypt.Concat(data.Skip(data.Length - 3)).ToArray();
            }
            return new byte[0];
        }

        protected override byte[] ExtractIV(PushMessage push)
        {
            // IV sempre a zero
            return new byte[16];
        }

        protected override bool DecodeCheckPassed(PushMessage push, byte[] data)
        {
            int offset;
            if (data.Length == 51)
            {
                if (data[0] != 1)
                    return false;
                offset = 1;
            }
            else if (data.Length == 48 && data.Last() != 0x2F)
                return false;
            else
                offset = 0;
            return ValidatePacketTimestamp(data, offset);
        }

        //----------------------------------------------------------------------


        private bool ValidatePacketTimestamp(byte[] Data, int offset)
        {
            DateTime adesso = DateTime.UtcNow;
            DateTime Timestamp;
            //Verifica che il timestamp estratto non sia troppo vecchio (max 12 mesi) nè nel futuro (max 1 giorno)
            Timestamp = EpochLibrary.Unix.ToDateTime(BitConverter.ToUInt32(Data, offset));
            return Timestamp > adesso.AddMonths(-MonthsForValidation) && Timestamp < adesso.AddDays(1);
        }

    }
}
