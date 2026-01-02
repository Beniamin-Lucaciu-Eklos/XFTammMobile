using SACObjects.Communications.Devices;
using SharedDataStore;
using System.IO;

namespace SACObjects.Communications.Protocols
{
    public class Telereading169Protocol : En13757Protocol
    {
        public Telereading169Protocol(IBaseDevice baseDev, StrategyRegistryEnhanced anagrafica) : base(baseDev, anagrafica)
        {
        }

        protected override MemoryStream ManucturedStructuredPacket(MemoryStream packetMem, MbusStructure mbusStructure)
        {
            //TelereadingMBUSStructure MadStruct = (TelereadingMBUSStructure)mbusStructure;
            //packetMem.Write(BitConverter.GetBytes((ushort)mbusStructure.ConfigWord), 0, (BitConverter.GetBytes((ushort)mbusStructure.ConfigWord)).Length);
            //packetMem.WriteByte(MadStruct.ConfExt);
            //packetMem.WriteByte(MadStruct.KeyVersion);
            //packetMem.Write(MadStruct.MessageCounter, 0, MadStruct.MessageCounter.Length);
            //packetMem.Write(mbusStructure.EncodePacket, 0, mbusStructure.EncodePacket.Length);
            //packetMem.Write(MadStruct.AuthenticationTag1, 0, MadStruct.AuthenticationTag1.Length);
            ////packetMem.Write(MadStruct.TimeStamp, 0, MadStruct.TimeStamp.Length); // Remove
            ////packetMem.Write(MadStruct.AuthenticationTag2, 0, MadStruct.AuthenticationTag2.Length); // Remove

            return packetMem;
        }

        //public class TelereadingMbusStructure : MbusStructure
        //{
        //    public byte[] MessageCounter { get; set; }     //ATTANZIONE differente dal Framecounter della classe base
        //    public byte ConfExt { get; set; }
        //    public byte KeyVersion { get; set; }
        //    public byte[] AuthenticationTag1 { get; set; }
        //    //public byte[] AuthenticationTag2; // Remove After
        //    //public byte[] TimeStamp;

        //    public TelereadingMbusStructure(StrategyRegistryEnhanced anagrafica) : base(anagrafica)
        //    {
        //        //ControlField = EN_13757Helper.ControlFieldID.SND_UD;
        //        //ControlInfo = EN_13757Helper.ControlInformationID.RELATIVE_TIME;
        //    }

        //    //protected byte[] GetEncodePacquet(byte[] packet, byte[] KEY, byte[] IV)
        //    //{
        //    //    AesCounterMode acm = new AesCounterMode(IV);
        //    //    ICryptoTransform ict = acm.CreateDecryptor(KEY, null);
        //    //    byte[] encodedPacquet = new byte[packet.Length];
        //    //    ict.TransformBlock(packet, 0, packet.Length, encodedPacquet, 0);
        //    //    return encodedPacquet;
        //    //}

        //    //protected byte[] GetAuthenticationTag1(byte[] IV, byte[] Encrypted_Data, byte[] key)
        //    //{
        //    //    //Calcolo del TAG1
        //    //    AES_CMAC aes_cmac = new AES_CMAC();
        //    //    byte[] res = new byte[16];
        //    //    byte[] input = IV.Concat(Encrypted_Data).ToArray();
        //    //    aes_cmac.CalcolaAES(key, input, res);
        //    //    return MBusHelper.ArraySlice(res, 0, 4);
        //    //}

        //    //// To remove
        //    //protected byte[] GetTimeStamp(DateTime date)
        //    //{
        //    //    return BitConverter.GetBytes(Int32.Parse(((int)(DateTime.Now - new DateTime(2013, 1, 1, 00, 00, 00)).TotalSeconds).ToString())).Reverse().ToArray().Skip(1).ToArray();
        //    //}

        //    //// To remove
        //    //protected byte[] GetAuthenticationTag2(byte[] Syst, byte fCounter, byte status, byte[] configField, byte confExt, byte keyV, byte[] MessCounter, byte[] Encrypted_Data, byte[] AuthenticationTag1, byte[] key)
        //    //{
        //    //    byte[] Key_Mac2 = StringByteHelper.StringToByteArray("26F77EEC5FB850D69602C2F14F348B39");
        //    //    byte[] VI = Syst.Concat(new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }).ToArray();
        //    //    List<byte> InputData = new List<byte>();
        //    //    //InputData.AddRange(Key_Mac2);
        //    //    InputData.AddRange(VI);
        //    //    InputData.Add(fCounter);
        //    //    InputData.Add(status);
        //    //    InputData.AddRange(configField);
        //    //    InputData.Add(ConfExt);
        //    //    InputData.Add(keyV);
        //    //    InputData.AddRange(MessCounter);
        //    //    InputData.AddRange(Encrypted_Data);
        //    //    InputData.AddRange(AuthenticationTag1);
        //    //    //Calcolo del TAG2
        //    //    AES_CMAC aes_cmac = new AES_CMAC();
        //    //    byte[] res = new byte[16];
        //    //    aes_cmac.CalcolaAES(Key_Mac2, InputData.ToArray(), res);
        //    //    return MBusHelper.ArraySlice(res, 0, 2);
        //    //}
        //}
    }
}

