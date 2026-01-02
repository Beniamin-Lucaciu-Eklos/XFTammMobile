using SACObjects.Communications;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace SACObjects.Communications.Protocols
{
    public class Maddalena169Protocol : En13757Protocol
    {
        public Maddalena169Protocol(IBaseDevice baseDev, StrategyRegistryEnhanced anagrafica) : base(baseDev, anagrafica)
        {
        }

        protected override MemoryStream ManucturedStructuredPacket(MemoryStream packetMem, MbusStructure mbusStructure)
        {
            MaddalenaMbusStructure MadStruct = (MaddalenaMbusStructure)mbusStructure;
            packetMem.Write(BitConverter.GetBytes((ushort)mbusStructure.ConfigWord), 0, (BitConverter.GetBytes((ushort)mbusStructure.ConfigWord)).Length);
            packetMem.WriteByte(MadStruct.ConfExt);
            packetMem.WriteByte(MadStruct.KeyVersion);
            packetMem.Write(MadStruct.MessageCounter, 0, MadStruct.MessageCounter.Length);
            packetMem.Write(mbusStructure.EncodePacket, 0, mbusStructure.EncodePacket.Length);
            packetMem.Write(MadStruct.AuthenticationTag1, 0, MadStruct.AuthenticationTag1.Length);
            //packetMem.Write(MadStruct.TimeStamp, 0, MadStruct.TimeStamp.Length); // Remove
            //packetMem.Write(MadStruct.AuthenticationTag2, 0, MadStruct.AuthenticationTag2.Length); // Remove

            return packetMem;
        }

        public class MaddalenaMbusStructure : MbusStructure     
        {
            public byte[] MessageCounter { get; set; }      //ATTANZIONE differente dal Framecounter della classe base
            public byte ConfExt { get; set; }
            public byte KeyVersion { get; set; }
            public byte[] AuthenticationTag1 { get; set; }

            public MaddalenaMbusStructure(StrategyRegistryEnhanced anagrafica) : base(anagrafica)
            {
                ControlField = En13757Helper.ControlFieldID.SND_UD;
                ControlInfo = En13757Helper.ControlInformationID.RELATIVE_TIME;
            }

            protected byte[] GetEncodePacket(byte[] packet, byte[] KEY, byte[] IV)
            {
                return AESCryptoHelper.AesCtrTransform(packet, KEY, IV);
            }

            protected byte[] GetAuthenticationTag1(byte[] Encrypted_Data, byte[] key, byte[] IV)
            {
                //Calcolo del TAG1
                byte[] input = IV.Concat(Encrypted_Data).ToArray();
                return AES_CMAC.Calcola(key, input).Take(4).ToArray();
            }
        }

        public class MaddalenaSetRelatineTimeStruct : MaddalenaMbusStructure
        {
            public MaddalenaSetRelatineTimeStruct(StrategyRegistryEnhanced anagrafica) : base(anagrafica)
            {
                ConfigWord = En13757Helper.ConfigWordID.MODE8_ONE_ENCRYPT_BLOCK;
                byte[] SwapSysT = En13757Helper.GetScrabledSysT(SystTitle);
                IV = En13757Helper.GetVI(SwapSysT, (byte)FrameCounter);
                MessageCounter = new byte[] { (byte)FrameCounter, 0x00 };
                ConfExt = 0x04; // spostare
                KeyVersion = 0x01; // spostare
                EncodePacket = GetEncodePacket(DataToEncode(), KEY, IV);
                AuthenticationTag1 = GetAuthenticationTag1(EncodePacket, KEY, IV);

            }

            private byte[] DataToEncode()
            {
                return new byte[]
                {
                    0x03,                              // Type M. Check Annother Type (Add)
                    0xE5, 0xFB, 0x2C, 0x00, 0x00, 0x30 // Time Value Type M. RArrange after test
                };
            }
        }

        public class MaddalenaSetChannelStruct : MaddalenaMbusStructure // To Do
        {
            public MaddalenaSetChannelStruct(StrategyRegistryEnhanced anagrafica) : base(anagrafica)
            {

            }
        }

    }
}
