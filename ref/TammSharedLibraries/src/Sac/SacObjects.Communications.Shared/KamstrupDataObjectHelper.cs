using SACObjects.Abstractions;
using System;
using System.IO;
using System.Linq;
using static SACObjects.Communications.En13757Helper;

namespace SACObjects.Communications
{
    #region Gestion Moduli
    // Modulo Base
    public abstract class BaseModule
    {
        public int FrameLenght { get; set; }
        public int FrameComField { get; set; }
        public byte[] SystemTitle { get; set; }
        public int ConfigurationInfo { get; set; }
        public int AccesNumber { get; set; }
        public int FrameFormatType { get; set; } // Ci Field Frame Type // change in class
        public byte[] MbusEncryptedFrame { get; set; }

        public abstract byte[] BuildIV    { get; }
        public abstract bool CheckCrc(byte[] message);
    }

    // Modulo C1
    public class ModuleC1 : BaseModule
    {
        public int CmunicationControl { get; set; }  // CC
        public byte[] SessionNumber { get; set; }
        public byte[] PayloadCrc { get; set; }
        public int ConfigurationInfoFrame { get; set; } // APL

        public override byte[] BuildIV => SystemTitle
                                    .Concat(new byte[] { (byte)CmunicationControl })
                                    .Concat(SessionNumber)
                                    .Concat(Enumerable.Repeat<byte>(0, 7 - SessionNumber.Length))
                                    .ToArray();
        override public bool CheckCrc(byte[] message) => CRC16_EN_13757.Crc.Calculate(message, 0, message.Length - 2) == BitConverter.ToUInt16(PayloadCrc, 0);
    }

    public class ModuleC : ModuleC1
    {
    }  // Sistemare Clyde


    // Modulo C1, T1 OMS
    public class ModuleC1T1Oms : BaseModule
    {
        public byte[] PayloadCrc { get; set; }
        public StatusConfWord StatusCongigurationWord { get; set; }

        public override byte[] BuildIV => SystemTitle
                                    .Concat(Enumerable.Repeat((byte)AccesNumber, 8))
                                    .ToArray();

        override public bool CheckCrc(byte[] message) => true;
    }

    // Modulo C1, T1 BSI
    public class ModuleC1T1Bsi : BaseModule
    {
        public int CmunicationControl { get; set; }  // CC
        public int CiAuthAndFrag { get; set; }  // Authentication and fragmentation
        public int AFLL { get; set; }  // Authentication and fragmentation Layer Lenght
        public int ExtLLAccessNumberL { get; set; }  // Authentication and fragmentation Layer Lenght
        public byte[] FragControl { get; set; }  // Fragmentation Control
        public int MessageControl { get; set; }  // Message Control
        public byte[] MessageCounter { get; set; }  // Message Counter
        public byte[] AesMac { get; set; }  // AesMac
        public int ConfigurationInfoHeader { get; set; }  // CiField Short Header
        public int TplAccessCounter { get; set; }  // Tpl Access Counter
        public StatusConfWord StatusCongigurationWord { get; set; }
        public int ConfigurationWordExt { get; set; }

        public override byte[] BuildIV => SystemTitle
                                    .Concat(Enumerable.Repeat((byte)AccesNumber, 8))
                                    .ToArray();
        override public bool CheckCrc(byte[] message) => throw new ApplicationException("Not implemented yet");
    }

    public class StatusConfWord
    {
        public int Status { get; set; }
        public byte[] ConfigurationWord { get; set; }
        public byte[] DecryptVerification { get; set; }
    }

    #endregion

    public class KamstrupDataObjectHelper
    {
        public BaseModule BaseMod { get; set; }
        public ModuleC ModC { get; set; }
        public ModuleC1 ModC1 { get; set; }
        public ModuleC1T1Oms ModC1T1Oms { get; set; }
        public ModuleC1T1Bsi ModC1T1Bsi { get; set; }

        public KamstrupDataObjectHelper(byte[] msg, ModuleMode moduleMode)
        {
            PacketStream memory = new PacketStream(msg);
            switch (moduleMode)
            {
                case ModuleMode.ModuloC:
                    ModC = ExtractModeCInfo(memory);
                    BaseMod = ModC;
                    break;
                case ModuleMode.ModuloC1:
                    ModC1 = ExtractModeC1Info(memory);
                    BaseMod = ModC1;
                    break;
                case ModuleMode.ModuloC1T1OMS:
                    ModC1T1Oms = ExtractModeC1T1OmsInfo(memory);
                    BaseMod = ModC1T1Oms;
                    break;
                case ModuleMode.ModuloC1T1BSI:
                    ModC1T1Bsi = ExtractModeC1T1BsiInfo(memory);
                    BaseMod = ModC1T1Bsi;
                    break;
                default:
                    throw new ArgumentException($"Communication Module {moduleMode} not implemented yet");
            }
        }

        private ModuleC ExtractModeCInfo(PacketStream memory)
        {

            ModuleC ModC = new ModuleC
            {
                FrameLenght = memory.ReadByte(),
                FrameComField = memory.ReadByte(),
                SystemTitle = memory.ReadBytes(8),
                ConfigurationInfoFrame = memory.ReadByte(),
                CmunicationControl = memory.ReadByte(),
                AccesNumber = memory.ReadByte(),
                SessionNumber = memory.ReadBytes(4),
                MbusEncryptedFrame = memory.ReadAllRemainingBytes(2),
                PayloadCrc = memory.ReadAllRemainingBytes().Reverse().ToArray()
            };
            return ModC;
        }

        private ModuleC1 ExtractModeC1Info(PacketStream memory)
        {

            ModuleC1 ModC1 = new ModuleC1
            {
                FrameLenght = memory.ReadByte(),
                FrameComField = memory.ReadByte(),
                SystemTitle = memory.ReadBytes(8),
                ConfigurationInfoFrame = memory.ReadByte(),
                CmunicationControl = memory.ReadByte(),
                AccesNumber = memory.ReadByte(),
                SessionNumber = memory.ReadBytes(4),
                FrameFormatType = memory.ReadByte()
            };
            memory.Seek((memory.Position - 1), SeekOrigin.Begin); // (Frame Type) Riportiamo la posizione indietro di 1 perché il frame format fa parte del payload cifrato
            ModC1.MbusEncryptedFrame = memory.ReadAllRemainingBytes();
            memory.Seek((memory.Position - 2), SeekOrigin.Begin);
            ModC1.PayloadCrc = memory.ReadAllRemainingBytes().Reverse().ToArray();

            return ModC1;
        }

        private ModuleC1T1Oms ExtractModeC1T1OmsInfo(PacketStream memory)
        {
            return new ModuleC1T1Oms()
            {
                FrameLenght = memory.ReadByte(),
                FrameComField = memory.ReadByte(),
                SystemTitle = memory.ReadBytes(8),
                ConfigurationInfo = memory.ReadByte(),
                AccesNumber = memory.ReadByte(),
                StatusCongigurationWord = new StatusConfWord()
                {
                    Status = memory.ReadByte(),
                    ConfigurationWord = memory.ReadBytes(2),
                    DecryptVerification = new byte[] { 0x2F, 0X2F },
                },
                MbusEncryptedFrame = memory.ReadAllRemainingBytes()
            };
        }

        private ModuleC1T1Bsi ExtractModeC1T1BsiInfo(PacketStream memory)
        {
            return new ModuleC1T1Bsi
            {
                FrameLenght = memory.ReadByte(),
                FrameComField = memory.ReadByte(),
                SystemTitle = memory.ReadBytes(8),
                ConfigurationInfo = memory.ReadByte(),
                CmunicationControl = memory.ReadByte(),
                ExtLLAccessNumberL = memory.ReadByte(),
                CiAuthAndFrag = memory.ReadByte(),
                AFLL = memory.ReadByte(),
                FragControl = memory.ReadBytes(2),
                MessageControl = memory.ReadByte(),
                MessageCounter = memory.ReadBytes(4),
                AesMac = memory.ReadBytes(8),
                ConfigurationInfoHeader = memory.ReadByte(),
                AccesNumber = memory.ReadByte(),
                StatusCongigurationWord = new StatusConfWord()
                {
                    Status = memory.ReadByte(),
                    ConfigurationWord = memory.ReadBytes(2),
                    DecryptVerification = new byte[] { 0x2F, 0X2F },
                },
                ConfigurationWordExt = memory.ReadByte(),
                MbusEncryptedFrame = memory.ReadAllRemainingBytes()
            };
        }
    }


    public class FrameFormatAInfo
    {
        public int StatusByte { get; set; }
        public ConfigurationWord ConfigurationWord { get; set; }
        public byte[] Verification { get; set; } = new byte[] { 0x2F, 0x2F };
    }

    public class FrameFormatBInfo
    {
        public int CcField { get; set; }
        public byte[] SessionNumber { get; set; }
        public int CiFrame { get; set; }
    }

    public class ConfigurationWord
    {
        public byte[] ConfigWord { get; set; }
        public SecurityMode EncryptionField { get; set; }
    }

    public enum FrameFormat
    {
        FrameFormatA = 0,
        FrameFormatB = 1,
    }

    public class ControlInfoObject
    {
        public byte[] SystTitle { get; set; }
        public int ControlField { get; set; }
        //public int CiFieldExtention { get; set; }  // CC in caso di CI = (0x8C, 0x8D, 0x8E or 0x8F,)
        public int AccessNumber { get; set; }
        //public byte[] SessionNumber { get; set; }
        public FrameFormatAInfo FrameFormatAInfo { get; set; }
        public FrameFormatBInfo FrameFormatBInfo { get; set; }
        public ControlFieldExtentionInfo ControlFieldObjInfo { get; set; }
        public int CiFieldAuthenticatioAndFramentation { get; set; }
        public int AflLength { get; set; }
        public byte[] FragmentationControl { get; set; }
        public int MessageControl { get; set; }
        public byte[] MessageCounter { get; set; }
        public byte[] AesCmac { get; set; }
        public int AccessNumberInfo { get; set; }
        public SessionNumberInfo SessionNumberInfo { get; set; }
        public byte[] PayloadCrc { get; set; }
        public FrameFormat FrameFormatType { get; set; }

        public ControlInfoObject(PacketStream memory, out byte[] mbusEncryptedFrame)  // CC, ACC, 4SN, 2Payload CRC
        {
            if (memory == null)
                throw new ArgumentNullException(nameof(memory));
            SystTitle = memory.ReadBytes(8);
            ControlField = memory.ReadByte();
            FrameFormatType = (ControlField == 0x7A || ControlField == 0x7B) ? FrameFormat.FrameFormatA : FrameFormat.FrameFormatB;
            if (FrameFormatType == FrameFormat.FrameFormatA)
            {
                ProcessFrameFormatACiField(memory, out mbusEncryptedFrame);
            }
            else
            {
                FrameFormatType = FrameFormat.FrameFormatB;
                FrameFormatBInfo = new FrameFormatBInfo();
                ProcessCiField(memory, FrameFormatBInfo, out mbusEncryptedFrame);
                ControlFieldObjInfo = new ControlFieldExtentionInfo((byte)FrameFormatBInfo.CcField);

                if (FrameFormatBInfo.SessionNumber?.Length > 0)
                {
                    SessionNumberInfo = new SessionNumberInfo(BitConverter.ToInt32(FrameFormatBInfo.SessionNumber, 0));
                }
            }
        }

        private void ProcessFrameFormatACiField(PacketStream memory, out byte[] mbusEncryptedFrame)
        {
            mbusEncryptedFrame = null;
            // Crc, Acc, Sts, CF, E Mbus_Enc
            PayloadCrc = memory.ReadBytes(2);
            AccessNumber = memory.ReadByte();
            FrameFormatAInfo = new FrameFormatAInfo
            {
                StatusByte = memory.ReadByte()
            };
            ConfigurationWord configuration = new ConfigurationWord()
            {
                ConfigWord = memory.ReadBytes(2)
            };
            configuration.EncryptionField = (SecurityMode)((BitConverter.ToUInt16(configuration.ConfigWord, 0) & 0x1F00) >> 8);
        }

        private void ProcessCiField(PacketStream memory, FrameFormatBInfo ffb, out byte[] mbusEncryptedFrame)
        {
            mbusEncryptedFrame = null;

            ffb.CcField = memory.ReadByte();
            AccessNumber = memory.ReadByte();

            switch (ControlField)
            {
                case 0x8C:
                    CiFieldAuthenticatioAndFramentation = memory.ReadByte();
                    AflLength = memory.ReadByte();
                    FragmentationControl = memory.ReadBytes(2);
                    MessageControl = memory.ReadByte();
                    MessageCounter = memory.ReadBytes(4);
                    AesCmac = memory.ReadBytes(8);
                    mbusEncryptedFrame = memory.ReadAllRemainingBytes(2);
                    break;
                case 0x8D:
                    ffb.SessionNumber = memory.ReadBytes(4);
                    PayloadCrc = memory.ReadBytes(2);
                    memory.Seek((memory.Position - 2), SeekOrigin.Begin); // Riportiamo la posizione indietro di 2 perché il Crc fa parte del payload cifrato
                    mbusEncryptedFrame = memory.ReadAllRemainingBytes();
                    break;
                case 0x8E:
                    mbusEncryptedFrame = memory.ReadAllRemainingBytes(2);
                    break;
                case 0x8F:
                    ffb.SessionNumber = memory.ReadBytes(4);
                    PayloadCrc = memory.ReadBytes(2);
                    mbusEncryptedFrame = memory.ReadAllRemainingBytes(2);
                    break;
                default:
                    throw new ArgumentException($"Control Field {ControlField:X2} not implemented yet");
            }
        }
    }

    public class ControlFieldExtentionInfo // CC
    {
        public bool IsComBidirezional { get; set; } = false;
        public int ResponseDelay { get; set; }
        public bool IsSynchFrame { get; set; } = false;
        public bool IsRelayed { get; set; } = false;
        public bool IsHighPriority { get; set; } = false;
        public int Accessibility { get; set; }
        public int Repeated { get; set; }
        public int Reserved { get; set; }

        public ControlFieldExtentionInfo(byte cc)
        {
            IsComBidirezional = IsBitSet(cc, 7);
            ResponseDelay = (cc >> 6) & 1;
            IsSynchFrame = IsBitSet(cc, 5);
            IsRelayed = IsBitSet(cc, 4);
            IsHighPriority = IsBitSet(cc, 3);
            Accessibility = (cc >> 2) & 1;
            Repeated = (cc >> 1) & 1;
            Reserved = (cc >> 0) & 1;
        }

        public static bool IsBitSet(byte b, int pos)  // Usare il metodo della sac.object.communication.mbusdatarecord
        {
            return ((b >> pos) & 1) != 0;
        }
    }

    public class SessionNumberInfo
    {
        /* ENC FILED specifies the encryption method, 
         * value 0 meaning no encryption and the value 1 meaning AES-128 Counter Mode encryption; 
         * other values are reserved for future use.If AES-128 Counter Mode is used, the remaining bytes of the frame,
         * from and including the PayloadCRC field (but excluding the CRC fields), will be encrypted.*/
        public SecurityMode EncryptionField { get; set; }
        /*Time-field is a relative minute counter and is used together with the Session-field to ensure that the encrypted transmission is protected from replay attacks*/
        public int TimeField { get; set; }
        /*Session-field is a zero-based index of the communication session within the minute specified by the Time-field*/
        public int SessionField { get; set; }
        public SessionNumberInfo(Int32 ssn)
        {
            // Estrazione dei campi
            EncryptionField = (SecurityMode)((ssn >> 29) & 0x7);      // 3 bit (31-29)
            TimeField = (ssn >> 4) & 0x1FFFFFF;                       // 25 bit (28-4)
            SessionField = ssn & 0xF;                                 // 4 bit (3-0)
        }

        public static bool IsBitSet(byte b, int pos)  // Usare il metodo della sac.object.communication.mbusdatarecord
        {
            return ((b >> pos) & 1) != 0;
        }
    }

    public enum ModuleMode
    {
        Unknown = -1,
        ModuloC = 0,
        ModuloC1 = 1,
        ModuloC1T1OMS = 2,
        ModuloC1T1BSI = 3,
    }
}

