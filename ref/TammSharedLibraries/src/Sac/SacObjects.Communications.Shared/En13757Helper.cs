using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public class En13757Helper
    {
        public enum ControlFieldID : byte
        {
            SND_UD = 0x53,
            SND_UD2 = 0x43,
            REQ_UD = 0x5B,
        }

        public enum ControlInformationID : byte
        {
            ABSOLUTE_TIME = 0x6C,
            RELATIVE_TIME = 0x6D,
            COMMAND_TO_DEVICE = 0x5B,
            REQUEST_USER_DATA = 0x80,
        }

        public enum ConfigWordID : ushort
        {
            NO_ENCRYPT_BLOCK = 0xC000,
            MODE5_ONE_ENCRYPT_BLOCK = 0xC510,
            MODE5_TWO_ENCRYPT_BLOCK = 0xC520,
            MODE5_FOUR_ENCRYPT_BLOCK = 0xC540,
            MODE5_FIVE_ENCRTPT_BLOCK = 0x8550,
            MODE5_SIX_ENCRYPT_BLOCK = 0xC560,
            MODE8_ONE_ENCRYPT_BLOCK = 0x8851,
        }

        public enum ConfigWordExid : byte
        {
            NO_NORMAL_PRIORITY0 = 0x01,
            NO_NORMAL_PRIORITY1 = 0x02,
            NO_NORMAL_PRIORITY2 = 0x03,
            NORMAL_PRIORITY = 0x04,
            NO_NORMAL_PRIORITY3 = 0x05,
            NO_NORMAL_PRIORITY4 = 0x06,
            NO_NORMAL_PRIORITY5 = 0x07,
            NO_NORMAL_PRIORITY6 = 0x08,
        }

        public static byte[] GetVI(byte[] remoteSyt, int fCounter)
        {
            List<byte> VI;
            try
            {
                byte[] MCounter = BitConverter.GetBytes(fCounter).Reverse().ToArray();
                VI = new List<byte>();
                VI.AddRange(remoteSyt);
                VI.AddRange(MCounter);
                for (int i = 0; i < 4; i++)
                    VI.Add(0x00);
                return VI.ToArray();
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Errore on Extract VI: {ex.Message}");
                return new byte[0];
            }
        }

        public static byte Get_Channel(ushort channel)
        {
            switch (channel)
            {
                case 64:
                    return 0x00;  //1A @ 4800
                case 128:
                    return 0x01;  //1B @ 4800 
                case 256:
                    return 0x06;  //2A @ 4800
                case 512:
                    return 0x07;  //2B @ 4800
                case 1024:
                    return 0x04;  //3A @ 4800
                case 2048:
                    return 0x05;  //3B @ 4800
                default:
                    throw new NotImplementedException();
            }
        }

        public static byte[] SetOccurrences(int numO, byte Occur)
        {
            try
            {
                List<byte> VI = new List<byte>();
                for (int i = 1; i <= numO; i++)
                    VI.Add(Occur);
                return VI.ToArray();
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error on Set Verify Key occurences {ex.Message}");
                return new byte[0];
            }
        }

        public static byte[] GetScrabledSysT(byte[] IV)
        {
            if (IV == null || IV.Length != 8)
                throw new ArgumentException("Missing IV");
            try
            {
                return new byte[] { IV[2], IV[3], IV[4], IV[5], IV[0], IV[1], IV[6], IV[7] };
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex);
                return new byte[8];
            }
        }

        public enum SecurityMode
        {
            No_Encryption = 0,
            Manufacture_specific = 1,
            DES_0 = 2,
            DES_N = 3,
            Specific_Usage_1 = 4,
            AES_CBC_128_IV = 5,
            Set_Aside_1 = 6, // Reserved
            AES_CBC_128_IV0 = 7,
            AES_CTR_128_CMAC = 8,
            AES_GCM_128 = 9,
            AES_CCM_128 = 10,
            Set_Aside_2 = 11,
            Set_Aside_3 = 12,
            Specific_Usage_2 = 13,
            Set_Aside_4 = 14,
            Specific_Usage_3 = 15,
            Set_Aside_5 = 16,
            Set_Aside_6 = 17,
            Set_Aside_7 = 18,
            Set_Aside_8 = 19,
            Set_Aside_9 = 20,
            Set_Aside_10 = 21,
            Set_Aside_11 = 22,
            Set_Aside_12 = 23,
            Set_Aside_13 = 24,
            Set_Aside_14 = 25,
            Set_Aside_15 = 26,
            Set_Aside_16 = 27,
            Set_Aside_17 = 28,
            Set_Aside_18 = 29,
            Set_Aside_19 = 30,
            Set_Aside_20 = 31,
        }

        public enum FrameType : byte
        {
            Format_Frame_No_Header = 0x69,
            Short_Full_Frame = 0x7A,
            Short_Compact_Frame = 0x7B,
            Long_Device_Response = 0x7C,
            Short_Device_Response = 0x7D,
            Full_Frame_No_Header = 0x78,
            Compact_Frame_No_Header = 0x79,
            Short_Extended_Link_Frame = 0x8C,
        }
    }
}

