using SACObjects.Communications;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{

    public class WatertechProtocol : En13757Protocol
    {
        public WatertechProtocol(IBaseDevice baseDev, StrategyRegistryEnhanced anagrafica) : base(baseDev, anagrafica)
        {
        }

        protected override MemoryStream ManucturedStructuredPacket(MemoryStream packetMem, MbusStructure mbusStructure)
        {
            WatertechMbusStructure WtStruture = (WatertechMbusStructure)mbusStructure;
            packetMem.Write(BitConverter.GetBytes((ushort)mbusStructure.ConfigWord), 0, (BitConverter.GetBytes((ushort)mbusStructure.ConfigWord)).Length);
            if (mbusStructure.EncodePacket != null)
                packetMem.Write(mbusStructure.EncodePacket, 0, mbusStructure.EncodePacket.Length);
            packetMem.Write(WtStruture.UMI_Header, 0, WtStruture.UMI_Header.Length);
            packetMem.Write(WtStruture.UMI, 0, WtStruture.UMI.Length);
            return packetMem;
        }

        public class WatertechMbusStructure : MbusStructure  // Clyde CS
        {
            public readonly byte[] UMI_Header = new byte[] { 0x04, 0xFD, 0x08 };
            public byte[] UMI { get; set; }

            public WatertechMbusStructure(StrategyRegistryEnhanced anagrafica) : base(anagrafica)
            {
            }

            protected byte[] GetEncodePacquet(byte[] packet)
            {
                return AESCryptoHelper.EncryptAes128Cbc(packet, KEY, IV, AESCryptoHelper.CryptoSource.Watertech);
            }

        }

        #region Comandi Watertech
        public class WatertechSetRelativeTimeStruct : WatertechMbusStructure
        {
            public WatertechSetRelativeTimeStruct(StrategyRegistryEnhanced anagrafica, double shiftDateTime) : base(anagrafica)
            {
                ControlField = En13757Helper.ControlFieldID.SND_UD;
                ControlInfo = En13757Helper.ControlInformationID.RELATIVE_TIME;
                ConfigWord = En13757Helper.ConfigWordID.MODE5_TWO_ENCRYPT_BLOCK;
                UMI = BitConverter.GetBytes((int)FrameCounter); 
                base.IV = GetVI(SystTitle, (byte)FrameCounter);
                EncodePacket = GetEncodePacquet(ComposeDataToEncode(shiftDateTime));
            }

            private byte[] ComposeDataToEncode(double timeToShift)
            {               
                int AddOrSubstract = (timeToShift < 0) ? 1 : 2; //1 - for Add, 2 - For Substract
                TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Abs(timeToShift));
                List<byte> dataToEncode = new List<byte>();
                dataToEncode.AddRange(En13757Helper.SetOccurrences(2, 0x2F));
                dataToEncode.Add((byte)AddOrSubstract);
                dataToEncode.AddRange(new byte[] { (byte)(timeSpan.Seconds), (byte)(timeSpan.Minutes), (byte)(timeSpan.Hours) }); // Time Value Type j deve arrivare da fuori ss mm hh
                dataToEncode.AddRange(En13757Helper.SetOccurrences(6, 0x00));
                dataToEncode.AddRange(En13757Helper.SetOccurrences(4, 0x2F));
                dataToEncode.AddRange(UMI_Header);
                dataToEncode.AddRange(UMI);
                dataToEncode.AddRange(En13757Helper.SetOccurrences(9, 0x2F));
                return dataToEncode.ToArray();
            }
        }

        public class WatertechGetAuxData : WatertechMbusStructure
        {
            public WatertechGetAuxData(StrategyRegistryEnhanced anagrafica) : base(anagrafica)
            {
                ControlField = En13757Helper.ControlFieldID.REQ_UD;
                ControlInfo = En13757Helper.ControlInformationID.REQUEST_USER_DATA;
                ConfigWord = En13757Helper.ConfigWordID.NO_ENCRYPT_BLOCK;
                UMI = BitConverter.GetBytes((int)FrameCounter);
                base.IV = GetVI(SystTitle, (byte)FrameCounter);
                EncodePacket = null;
            }
        }

        public class WatertechSetChannelStruct : WatertechMbusStructure
        {
            public WatertechSetChannelStruct(StrategyRegistryEnhanced anagrafica, ushort RadioChannel) : base(anagrafica)
            {
                ControlField = En13757Helper.ControlFieldID.SND_UD2;
                ControlInfo = En13757Helper.ControlInformationID.COMMAND_TO_DEVICE;
                ConfigWord = En13757Helper.ConfigWordID.MODE5_ONE_ENCRYPT_BLOCK;
                UMI = BitConverter.GetBytes((int)FrameCounter);
                base.IV = GetVI(SystTitle, (byte)FrameCounter);
                EncodePacket = GetEncodePacquet(ComposeDataToEncode(RadioChannel));
            }

            private byte[] ComposeDataToEncode(ushort RadioChannel)
            {
                List<byte> dataToEncode = new List<byte>();
                dataToEncode.AddRange(En13757Helper.SetOccurrences(2, 0x2F));
                dataToEncode.AddRange(UMI_Header);
                dataToEncode.AddRange(BitConverter.GetBytes((int)FrameCounter));
                dataToEncode.AddRange(new byte[] { 0x01, 0xFF, 0x70 });
                dataToEncode.Add(En13757Helper.Get_Channel(RadioChannel)); 
                dataToEncode.AddRange(En13757Helper.SetOccurrences(3, 0x2F));
                return dataToEncode.ToArray();
            }
        }

        public class WatertechSetClearStatusFlagStruct : WatertechMbusStructure
        {
            public WatertechSetClearStatusFlagStruct(StrategyRegistryEnhanced anagrafica) : base(anagrafica)
            {
                ControlField = En13757Helper.ControlFieldID.SND_UD;
                ControlInfo = En13757Helper.ControlInformationID.COMMAND_TO_DEVICE;
                ConfigWord = En13757Helper.ConfigWordID.MODE5_TWO_ENCRYPT_BLOCK;
                UMI = BitConverter.GetBytes((int)FrameCounter);
                base.IV = GetVI(SystTitle, (byte)FrameCounter);
                EncodePacket = GetEncodePacquet(ComposeDataToEncode());
            }

            private byte[] ComposeDataToEncode()
            {
                List<byte> dataToEncode = new List<byte>();
                dataToEncode.AddRange(En13757Helper.SetOccurrences(2, 0x2F));
                dataToEncode.AddRange(UMI_Header);
                dataToEncode.AddRange(BitConverter.GetBytes((int)FrameCounter));
                dataToEncode.AddRange(new byte[] { 0x01, 0xFD, 0x97, 0x06});
                dataToEncode.Add((byte) 0xFF); // Settare i bit da azzerare
                dataToEncode.AddRange(En13757Helper.SetOccurrences(18, 0x2F));
                return dataToEncode.ToArray();
            }
        }

        public static byte[] GetVI(byte[] remoteSyt, byte fCounter)
        {
            try
            {
                List<byte> VI = new List<byte>();
                VI.AddRange(remoteSyt);
                for (int i = 0; i < 8; i++)
                    VI.Add(fCounter);
                return VI.ToArray();
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error on Get VI {ex.Message} ");
                return new byte[0];
            }
        }

        #endregion
    }
}











