using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System.Linq;

namespace SACObjects.Communications.Strategies.Packets
{
    //*************************************************************
    //****  A T T E N Z I O N E 
    //*************************************************************
    //
    //Iniziato per MADDALENA_ARROW_868 ma mai completato
    //
    public class PacketMaddalena868Strategy : AbstractPacketBaseStrategy
    {
        public PacketMaddalena868Strategy(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica, DeviceConfiguration.tExtension.WaterMeter, null)
        {
            _securityHelper = new Maddalena868SecurityHelper(anagrafica);
        }

        protected override MeasureStorageDataManager SetupDataManager(string idtlt)
        {
            return new MBusDataManager((TimeZoneHelper.Zone)_anagrafica.TMZ, _anagrafica.DST != DSTValue.Disabled, TimeZoneHelper.OFG_STANDARD_H2O);
        }

        protected override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            return -1;
        }
    }

    internal class Maddalena868SecurityHelper : SecurityHelper
    {
        public Maddalena868SecurityHelper(StrategyRegistryEnhanced anagrafica)
            : base(anagrafica) { }

        protected override byte[] ExtractIV(PushMessage push)
        {
            byte[] Result = new byte[12];
            Result[0] = push.Payload[2];    //Manufacturer ID 1
            Result[1] = push.Payload[3];    //Manufacturer ID 2
            Result[2] = push.Payload[8];    //Arrow Water 1
            Result[3] = push.Payload[9];    //Arrow Water 2
            Result[4] = push.Payload[4];    //Radio ID 1
            Result[5] = push.Payload[5];    //Radio ID 2
            Result[6] = push.Payload[6];    //Radio ID 3
            Result[7] = push.Payload[7];    //Radio ID 4
            Result[8] = push.Payload[10];   //vRF4BlockSample 1
            Result[9] = push.Payload[11];   //vRF4BlockSample 2
            Result[10] = push.Payload[12];  //vRF4BlockSample 3
            Result[10] = push.Payload[13];  //vRF4BlockSample 4
            return Result;
        }

        protected override byte[] ExtractEncrypted(PushMessage push)
        {
            return push.Payload.Skip(15).Take(11).ToArray();
        }

        protected override byte[] Decrypter(byte[] data, byte[] key, byte[] iv)
        {
            int N = data.Length;
            long nKey = BuildKey(key, iv);
            byte[] Result = new byte[N];
            for (int i = 0; i < N; i++)
            {
                byte Out = 0;
                for (int j = 0; j < 8; j++)
                {
                    // XOR bit 1, 2, 11, 31
                    byte Tmp = 0;
                    if ((nKey & 0x00000002) == 0x00000000) Tmp ^= 1;
                    if ((nKey & 0x00000004) == 0x00000000) Tmp ^= 1;
                    if ((nKey & 0x00000800) == 0x00000000) Tmp ^= 1;
                    if ((nKey & 0x80000000) == 0x00000000) Tmp ^= 1;
                    nKey = (nKey << 1) + Tmp;
                    Out = (byte)((Out << 1) + Tmp);
                }
                Result[i] = (byte)((data[i]) ^ Out);
            }
            return Result;
        }

        protected override bool DecodeCheckPassed(PushMessage push, byte[] data)
        {
            return data[0] == 0x4B;
        }

        protected override void RebuildDataMessage(PushMessage dataMessage, byte[] decryptedPayload)
        {
            decryptedPayload[0] = dataMessage.Payload[14];
        }

        //----------------------------------------------------------------------

        private long BuildKey(byte[] key, byte[] iv)
        {
            long nKey;
            long nBuffer;
            //key calculation
            //first 4 bytes of RF key
            nBuffer = (key[0] << 24) | (key[1] << 16) | (key[2] << 8) | key[3];
            nKey = nBuffer;
            //xor with second 4 bytes of RF key
            nBuffer = (key[4] << 24) + (key[5] << 16) + (key[6] << 8) + key[7];
            nKey ^= nBuffer;
            //xor with first 4 bytes of Ext 8 Serial Number
            nBuffer = (iv[0] << 24) + (iv[1] << 16) + (iv[2] << 8) + iv[3];
            nKey ^= nBuffer;
            //xor with second 4 bytes of Ext 8 Serial Number
            nBuffer = (iv[4] << 24) + (iv[5] << 16) + (iv[6] << 8) + iv[7];
            nKey ^= nBuffer;
            //xor with first 4 bytes of RF block
            nBuffer = (iv[8] << 24) + (iv[9] << 16) + (iv[10] << 8) + iv[11];
            nKey ^= nBuffer;
            return nKey;
        }
    }
}
