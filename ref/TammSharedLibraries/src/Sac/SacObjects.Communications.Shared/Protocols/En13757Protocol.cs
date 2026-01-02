using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.IO;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Tsm.Utils;
using static SACObjects.Communications.En13757Helper;
//using SACObjects.Communications;

namespace SACObjects.Communications.Protocols
{
    public class En13757Protocol : BaseProtocol  // Clyde CS
    {
        #region Header

        public class Header
        {
            //Avendo inerito in queta classe i GetHeader posso rendere privato il Set delle proprietà

            public FrameType CI { get; private set; }
            public byte STATUS { get; private set; }

            private static SecurityMode GetSecurityMode(ushort ConfigurationField)
            {
                return (SecurityMode)((ConfigurationField & 0x1F00) >> 8);
            }

            public Mode Mode_X { get; private set; }

            private static Mode ReadMode(PacketStream memory, ushort ConfigurationField, byte AccessNumber, byte[] syst)
            {
                return GetSecurityMode(ConfigurationField) switch
                {
                    SecurityMode.No_Encryption => new Mode0(ConfigurationField, memory, syst),
                    SecurityMode.AES_CBC_128_IV => new Mode5(ConfigurationField, AccessNumber, memory, syst),
                    SecurityMode.AES_CBC_128_IV0 => new Mode7(ConfigurationField, memory),
                    SecurityMode.AES_CTR_128_CMAC => new Mode8(ConfigurationField, memory, syst),
                    _ => null,
                };
            }

            /// <summary>
            /// Nel caso non ci sia header la comunicazione non è mai cifrata 
            /// Dal manuale: This data structure does not support transmission properties like encryption, access number or additional meter address
            /// </summary>
            public static Header CreateHeaderFromNoTpl(PushMessage message)
            {
                Header result = new Header();
                using (PacketStream memory = new PacketStream(message.Payload))
                {
                    result.CI = (FrameType)memory.ReadUByte();
                    result.Mode_X = new Mode(memory); // Syst = MacAddress.ConvertFromLDNWithUNITS(message.IDTLT)) ma dovrebbe essere inutile
                }
                return result;
            }

            public static Header CreateHeaderFromShortTpl(PushMessage message)
            {
                Header result = new Header();
                using (PacketStream memory = new PacketStream(message.Payload))
                {
                    result.CI = (FrameType)memory.ReadUByte();
                    byte AccessNumber = memory.ReadUByte();
                    result.STATUS = memory.ReadUByte();
                    ushort ConfigurationField = memory.ReadUInt16();
                    result.Mode_X = ReadMode(memory, ConfigurationField, AccessNumber, MacAddress.ConvertFromLDNWithUNITS(message.IDTLT));
                }
                return result;
            }

            public static Header CreateHeaderFromLongTpl(PushMessage message)
            {
                Header result = new Header();
                using (PacketStream memory = new PacketStream(message.Payload))
                {
                    result.CI = (FrameType)memory.ReadUByte();
                    byte[] SystemTitleForDecrypter = memory.ReadBytes(8);
                    byte AccessNumber = memory.ReadUByte();
                    result.STATUS = memory.ReadUByte();
                    ushort ConfigurationField = memory.ReadUInt16();
                    result.Mode_X = ReadMode(memory, ConfigurationField, AccessNumber, SystemTitleForDecrypter);
                }
                return result;
            }

            public static Header CreateHeaderFromMaddalena169ShortTpl(PushMessage message)
            {
                Header result = new Header();
                result.CI = FrameType.Short_Compact_Frame; // 0x7B;
                result.STATUS = message.Info169.Status;
                ushort ConfigurationField = message.Info169.ConfWord;
                using (PacketStream memory = new PacketStream(message.Payload))
                {
                    result.Mode_X = ReadMode(memory, ConfigurationField, 0, MacAddress.ConvertFromLDNWithUNITS(message.IDTLT));
                }
                return result;
            }

            public static Header CreateHeaderFromWatertechShortTpl(PushMessage message)
            {
                Header result = new Header();
                result.CI = FrameType.Short_Full_Frame; // 0x7A;
                result.STATUS = message.Info169.Status;
                ushort ConfigurationField = message.Info169.ConfWord;
                using (PacketStream memory = new PacketStream(message.Payload))
                {
                    byte AccessNumber = memory.ReadUByte();
                    result.Mode_X = ReadMode(memory, ConfigurationField, AccessNumber, MacAddress.ConvertFromLDNWithUNITS(message.IDTLT));
                }
                return result;
            }

            public static Header CreateHeaderFromMaddalenaLoRaShortTpl(PushMessage message)
            {
                Header result = new Header();
                result.CI = FrameType.Short_Compact_Frame; // 0x7B;
                ushort ConfigurationField = message.Payload[0];
                if ((ConfigurationField & 0x10) != 0)
                {
                    //Status is present
                    result.STATUS = message.Payload[1];
                }
                //I byte del counter o del timestamp servono in fase di autenticazione
                //La porta serve anche per la decifratura
                result.Mode_X = new Mode8_MAD(message, (byte)message.Info169.ConfWord, StringByteHelper.StringToByteArray(message.IDTLT));
                return result;
            }

            public static Header CreateHeaderFromFiorentiniMBusShortEll(PushMessage message)
            {
                byte ciByte = message.Payload[10];

                //Verifica se il byte ciByte è un valore vallido per l'enumerativo FrameType
                if (!Enum.IsDefined(typeof(FrameType), ciByte))
                {
                    throw new ArgumentOutOfRangeException(nameof(ciByte), $"Invalid FrameType value: {ciByte}");
                }

                FrameType frameType = (FrameType)ciByte;
                if (frameType != FrameType.Short_Extended_Link_Frame)
                {
                    throw new ArgumentException($"Invalid FrameType {frameType} for Fiorentini Mbus packet");
                }

                Header result = new()
                {
                    //CI = FrameType.Short_Extended_Link_Frame, // 0x8C;
                    CI = frameType, // 0x8C;
                    STATUS = message.Payload[40]
                };
                ushort ConfigurationField = BitConverter.ToUInt16(message.Payload.Skip(41).Take(2).ToArray(), 0);
                PacketStream memory = new PacketStream(message.Payload);
                result.Mode_X = ReadMode(memory, ConfigurationField, 0, null);

                return result;
            }

        }

        #endregion

        #region Mode

        /// <summary>
        /// Classe base usata anche per le trame con NoneTPL
        /// </summary>
        public class Mode
        {
            /// <summary>
            /// The Key_ID is used to identify the applied key for this message
            /// </summary>
            public byte Key_ID { get; set; }

            public byte[] Encrypted_Data { get; set; }
            public byte[] Decrypted_Data { get; set; }
            //Dati non cifrati in coda a quelli cifrati
            public byte[] Unencrypted_Data { get; set; }

            public byte[] Key { get; set; }
            /// <summary>
            /// Inizialization vector
            /// </summary>
            public byte[] IV { get; set; }

            public byte[] DefaultIV { get; protected set; }

            protected Mode() { }


            public Mode(PacketStream packet)
            {
                Encrypted_Data = packet.ReadAllRemainingBytes();
                Decrypted_Data = Encrypted_Data;
                DefaultIV = new byte[0];
            }

            public virtual bool Decrypter()
            {
                return true;
            }

            public virtual bool Authentication()
            {
                return true;
            }
        }

        /// <summary>
        /// Ha un Configuration Field e Unencrypted data
        /// </summary>
        public class Mode0 : Mode
        {
            public Mode0(ushort CONFIGURATION_FIELD, PacketStream packet, byte[] syst) : base(packet)
            {
                //Il CONFIGURATION_FIELD ha alcuni bit con informazioni ma per ora non ci servono
            }
        }

        /// <summary>
        /// Implementa AES-CBC-128;IV!=0
        /// </summary>
        public class Mode5 : Mode
        {
            public Mode5(ushort CONFIGURATION_FIELD, byte ACCESS_NO, PacketStream packet, byte[] syst)
            {
                byte Acc_NO = ACCESS_NO;
                //Lenght of Encrypted data, given in block of 16 bytes each
                int Number_Encrypted_Block = (CONFIGURATION_FIELD & 0x00F0) >> 4;
                Encrypted_Data = packet.ReadBytes(Number_Encrypted_Block * 16);
                Unencrypted_Data = packet.ReadAllRemainingBytes();
                DefaultIV = syst.Concat(Enumerable.Repeat(Acc_NO, 8)).ToArray();
            }

            public override bool Decrypter()
            {
                if (IV == null)
                    return false;
                try
                {
                    Decrypted_Data = AESCryptoHelper.DecryptAes128Cbc(Encrypted_Data, Key, IV, AESCryptoHelper.CryptoSource.Watertech);
                    return (Decrypted_Data != null);
                }
                catch (Exception)
                {
                    return false;
                }
            }

            public override bool Authentication()
            {
                // In questo caso non è una vera autenticazione ma una verifica che la trama sia stata decifrata correttamente
                if ((Decrypted_Data[0] == 0x2F) && (Decrypted_Data[1] == 0x2F))
                    return true;
                return false;
            }
        }


        /// <summary>
        /// Implementa AES-CBC-128_CMAC;IV=0
        /// </summary>
        public class Mode7 : Mode
        {
            public byte[] MessageCounter { get; set; }
            public byte[] MeterId { get; set; }
            public byte[] PaddingNumber { get { return Enumerable.Repeat((byte)0x07, 7).ToArray(); } }

            public Mode7(ushort CONFIGURATION_FIELD, PacketStream packet)
            {
                Key_ID = (byte)(CONFIGURATION_FIELD & 0x000F);
                //Lenght of Encrypted data, given in block of 16 bytes each
                int Number_Encrypted_Block = (CONFIGURATION_FIELD & 0x00F0) >> 4;

                Mode7Field mode7Header = new Mode7Field(packet, Number_Encrypted_Block);
                MessageCounter = mode7Header.MessageCounter;
                MeterId = mode7Header.MeterId;
                Encrypted_Data = mode7Header.Encrypted_Data;
                Unencrypted_Data = mode7Header.Unencrypted_Data;
                DefaultIV = new byte[16];
            }

            public override bool Decrypter()
            {
                if (IV == null)
                    return false;
                try
                {
                    Decrypted_Data = AESCryptoHelper.DecryptAes128Cbc(Encrypted_Data, Key, IV, AESCryptoHelper.CryptoSource.Watertech);
                    return (Decrypted_Data != null);
                }
                catch (Exception)
                {
                    return false;
                }
            }

            public override bool Authentication()
            {
                // In questo caso non è una vera autenticazione ma una verifica che la trama sia stata decifrata correttamente
                if ((Decrypted_Data[0] == 0x2F) && (Decrypted_Data[1] == 0x2F))
                    return true;
                return false;
            }

            internal class Mode7Field // servirà in futuro???
            {
                public int FrameLength { get; set; }
                public int MessageType { get; set; }
                public byte[] SystemTitle { get; set; }
                public int ExtendedCiField { get; set; }
                public int CcField { get; set; }
                public int AccessNumber { get; set; }
                public int CiFieldAuthAndFragControlL { get; set; }
                public int Lenght { get; set; }
                public byte[] FieldLsbMsb { get; set; }
                public int MsgControl { get; set; }
                public byte[] MessageCounter { get; set; }
                public byte[] AesCMmac { get; set; }
                public int TplCField { get; set; }
                public byte[] MeterId { get; set; }
                public byte[] ManufacturerCode { get; set; }
                public int Version { get; set; }
                public int DeviceType { get; set; }
                public int TplAccessNumber { get; set; }
                public int STATUS { get; set; }
                public byte[] ConfigurationField { get; set; }
                public int ConfigFieldExt { get; set; }
                public byte[] Encrypted_Data { get; set; }
                public byte[] Unencrypted_Data { get; set; }

                public Mode7Field(PacketStream packet, int Number_Encrypted_Block)
                {
                    FrameLength = packet.ReadByte();
                    MessageType = packet.ReadByte();
                    SystemTitle = packet.ReadBytes(8);
                    ExtendedCiField = packet.ReadByte();
                    CcField = packet.ReadByte();
                    AccessNumber = packet.ReadByte();
                    CiFieldAuthAndFragControlL = packet.ReadByte();
                    Lenght = packet.ReadByte();
                    FieldLsbMsb = packet.ReadBytes(2);
                    MsgControl = packet.ReadByte();
                    MessageCounter = packet.ReadBytes(4);
                    AesCMmac = packet.ReadBytes(8);
                    TplCField = packet.ReadByte();
                    MeterId = packet.ReadBytes(4);
                    ManufacturerCode = packet.ReadBytes(2);
                    Version = packet.ReadByte();
                    DeviceType = packet.ReadByte();
                    TplAccessNumber = packet.ReadByte();
                    STATUS = packet.ReadByte();
                    ConfigurationField = packet.ReadBytes(2);
                    ConfigFieldExt = packet.ReadByte();
                    Encrypted_Data = packet.ReadBytes(Number_Encrypted_Block * 16);
                    Unencrypted_Data = packet.ReadAllRemainingBytes();
                }

            }
        }

        /// <summary>
        /// Implementa Security mechanism AES-CTR-128;CMAC
        /// </summary>
        public class Mode8 : Mode
        {
            public byte[] Message_counter { get; set; }
            protected byte[] TAG1 { get; set; }
            public byte[] Timestamp { get; set; }


            protected Mode8() { }

            public Mode8(ushort CONFIGURATION_FIELD, PacketStream packet, byte[] syst)
            {
                Key_ID = (byte)(CONFIGURATION_FIELD & 0x000F);
                //  Auth_TAG2 is used to identify if TAG2 and Transmission Time Stamp are present (2+3 byte)
                bool Auth_TAG2 = Check_Auth_TAG2(CONFIGURATION_FIELD);
                bool Len_E_Bit = Check_Len_E_Bit(CONFIGURATION_FIELD);
                // Selector for key derivation function: byte KDF_Selection
                //KDF_Selection = (byte)((CONFIGURATION_FIELD & 0x6000) >> 13);
                bool CFE = Check_CFE(CONFIGURATION_FIELD);
                if (CFE)
                {
                    byte Config_Field_Extension = packet.ReadUByte();
                    if ((Config_Field_Extension & 0x04) != 0)
                    {
                        // Key_version
                        _ = packet.ReadUByte();
                    }
                }
                //Lenght_E se presente indica la lunghezza dei dati cifrati e permette quindi di capire
                //quanti dati non cifrati (Unencrypted_Data) ci sono in coda a quelli cifrati
                int Lenght_E = (Len_E_Bit) ? packet.ReadUByte() : 0;

                int Counter_size = CounterSize(CONFIGURATION_FIELD);
                byte[] app = packet.ReadBytes(Counter_size);
                Array.Resize<byte>(ref app, 4);
                Message_counter = app.Reverse().ToArray();

                int TailSize = Lenght_E + 4;
                if (Auth_TAG2)
                    TailSize += 5;
                Encrypted_Data = packet.ReadAllRemainingBytes(TailSize);

                if (Len_E_Bit)
                    Unencrypted_Data = packet.ReadBytes(Lenght_E);

                TAG1 = packet.ReadBytes(4);
                if (Auth_TAG2)
                {
                    Timestamp = packet.ReadBytes(3);
                    byte[] TAG2 = packet.ReadBytes(2);
                }
                DefaultIV = syst.Concat(Message_counter).Concat(Enumerable.Repeat<byte>(0, 4)).ToArray();
            }

            private static bool Check_Auth_TAG2(ushort configurationField)
            {
                return (configurationField & 0x40) != 0;
            }

            private static bool Check_Len_E_Bit(ushort configurationField)
            {
                return (configurationField & 0x80) != 0;
            }

            private static bool Check_CFE(ushort configurationField)
            {
                return (configurationField & 0x8000) != 0;
            }

            private static byte CounterSize(ushort configurationField)
            {
                switch ((byte)((configurationField & 0x30) >> 4))
                {
                    case 1:
                        return 2;
                    case 2:
                        return 3;
                    case 3:
                        return 4;
                    default:
                        return 0; // dovrebbe garantire un'eccezione quando provo a leggere lo stream di dati
                }
            }


            public override bool Decrypter()
            {
                if (IV == null)
                    return false;
                try
                {
                    Decrypted_Data = AESCryptoHelper.AesCtrTransform(Encrypted_Data, Key, IV);
                    return (Decrypted_Data != null);

                    ////La funzione CreateEncryptor "sporca" IV e quindi fornisco una copia perchè l'IV lo uso anche per l'autenticazione
                    //byte[] IV_c = IV.Select(t => t).ToArray();
                    //AesCounterMode acm = new AesCounterMode(IV_c);
                    //ICryptoTransform ict = acm.CreateEncryptor(Key, null);
                    //Decrypted_Data = new byte[Encrypted_Data.Length];
                    //ict.TransformBlock(Encrypted_Data, 0, Encrypted_Data.Length, Decrypted_Data, 0);
                    //return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }

            public override bool Authentication()
            {
                //Calcolo del TAG1
                byte[] input = IV.Concat(Encrypted_Data).ToArray();
                byte[] TagCalcolato = AES_CMAC.Calcola(input, Key);
                return TAG1.SequenceEqual(TagCalcolato.Take(4));
            }
        }

        public class Mode8_MAD : Mode8
        {
            //Contiene tutti i campi perchè servono per l'autenticazione, mettendoli qui li estraggo una volta sola
            readonly byte[] HeaderAndPayload; //Sarebbe opportuno un immutable

            /// <summary>
            /// Costruttore per messaggio Maddalena
            /// </summary>
            /// <param name="message"></param>
            /// <param name="port">La porta sulla quale si è ricevuto l'uplink, viene usato nell'autenticazione</param>
            /// <param name="syst"></param>
            public Mode8_MAD(PushMessage message, byte port, byte[] syst)
            {
                int Counter_size = 0;
                byte Config = 0;
                using (PacketStream packet = new PacketStream(message.Payload))
                {
                    Config = packet.ReadUByte();
                    Key_ID = (byte)(Config & 0x0F);
                    if ((Config & 0x10) != 0)   //StatusIsPresent
                    {
                        _ = packet.ReadUByte();
                    }
                    // Nel caso sia 0 vuol dire che c'è il timestamp
                    Counter_size = ((Config & 0x20) == 0) ? 2 : 0;
                    if (Counter_size == 0)
                    {
                        Timestamp = packet.ReadBytes(4);
                    }
                    else
                    {
                        Message_counter = packet.ReadBytes(Counter_size);//Potrebbe essere necessario invertirli
                    }
                    //Check AuthIsPresent
                    if ((Config & 0x40) != 0)
                    {
                        Encrypted_Data = packet.ReadAllRemainingBytes(4);
                        //Preparo Header + parte cifrata da usare per l'autenticazione
                        HeaderAndPayload = message.Payload.Take(message.Payload.Length - 4).ToArray();
                        TAG1 = packet.ReadBytes(4);
                    }
                    else
                    {
                        Encrypted_Data = packet.ReadAllRemainingBytes();
                    }
                }
                //Costruzione del Vettore d'Inizializzazione una volta per tutte
                DefaultIV = BuildVI((Counter_size == 0) ? Timestamp : Message_counter, port, Config, syst);
            }

            private static byte[] BuildVI(byte[] appoggio, byte port, byte config, byte[] syst)
            {
                try
                {
                    byte[] id = syst;
                    Array.Reverse(id);
                    byte[] Result = new byte[16] { 0, 0, 0, 0, 0, 0, 0, 0, port, config, 0, 0, 0, 0, 0, 0 };
                    Array.Copy(id, 0, Result, 0, 8);
                    Array.Copy(appoggio, 0, Result, 10, appoggio.Length);
                    return Result;
                }
                catch (Exception)
                {
                    return new byte[0];
                }
            }

            public override bool Authentication()
            {
                //Calcolo il IV in modo diverso per l'autenticazione, devo ripulire gli ultimi 7 bit: IV_Auth
                //L'oggetto da cifrare è IV_Auth + Header + Payload
                //Calcolo del TAG1
                if (TAG1.Length > 0)
                {

                    byte[] IV_Auth = new byte[16] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                    Array.Copy(IV, 0, IV_Auth, 0, 9);
                    byte[] input = IV_Auth.Concat(HeaderAndPayload).ToArray();

                    byte[] TAG1_Calcolato = AES_CMAC.Calcola(input, Key);
                    return TAG1.SequenceEqual(TAG1_Calcolato.Take(4));
                }
                else
                    return true;
            }
        }


        #endregion

        #region Costruttore

        public En13757Protocol(IBaseDevice baseDev) : base(baseDev)
        {
            inizializza();
        }

        public En13757Protocol(IBaseDevice baseDev, StrategyRegistryEnhanced anagrafica) : base(baseDev)
        {
            base.anagrafica = anagrafica;
            inizializza();
        }

        protected void inizializza()
        {
            base.IDTLT = anagrafica.IDTLT;
            _device.sHeaderLog = _device.RemoteAddress;
            protoc = Protocolli.UNI_13757;
            cmod = StrategyMode.GSM_Outbound;
        }

        #endregion

        #region Invio Comandi

        public MemoryStream packetCreate(MbusStructure mbStruct)
        {
            if (string.IsNullOrEmpty(anagrafica.IDTLT))
                throw new ArgumentException("Missing receiver address");
            if (mbStruct == null)
                throw new ArgumentException("Missing protocol struct");

            MemoryStream packetMem = new MemoryStream();
            packetMem.WriteByte(mbStruct.OptionField);
            packetMem.WriteByte((byte)mbStruct.ControlField);
            packetMem.WriteByte((byte)mbStruct.ControlInfo);
            byte[] ReverseMAC = En13757Helper.GetScrabledSysT(mbStruct.SystTitle);
            packetMem.Write(ReverseMAC, 0, ReverseMAC.Length);
            packetMem.WriteByte((byte)mbStruct.FrameCounter);
            packetMem.WriteByte(mbStruct.Status);
            return ManucturedStructuredPacket(packetMem, mbStruct);
        }

        public bool SendStruct(MbusStructure mbStruct)
        {
            try
            {
                MemoryStream packet = packetCreate(mbStruct);
                byte[] packetBytes = packet.ToArray();
                LoggerManager.Debug($"ID {_device.sHeaderLog} - Sending a {packetBytes.Length} bytes long packet: {LogHelper.HexFormat(packetBytes)}");
                _device.Send(packetBytes);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {_device.sHeaderLog} -  Error on Sending a bytes long packet: {ex.Message}");
                return false;
            }
        }

        protected virtual MemoryStream ManucturedStructuredPacket(MemoryStream packetMem, MbusStructure mbusStructure)
        {
            return null;
        }

        public override void EndSession(bool waitForAnswer)
        {
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            LoggerManager.Debug("ID {0} - Dummy identification process returns success", IDTLT);
            identifData = new IdentifyData(IDTLT); //, Costruttore.ELCON);
            _device.sHeaderLog = IDTLT;
            return SharedDataStore.MeterCommunicationResult.OK_OK;
        }

        #endregion

        #region Struttura Base

        public abstract class MbusStructure
        {
            public En13757Helper.ControlFieldID ControlField { get; set; }
            public En13757Helper.ControlInformationID ControlInfo { get; set; }
            public En13757Helper.ConfigWordID ConfigWord { get; set; }
            public byte OptionField { get; set; }
            public string MReceiver { get; set; }
            public int? FrameCounter { get; set; }
            public byte Status { get; set; }
            public byte[] EncodePacket { get; set; }
            public byte[] KEY { get; set; }
            public byte[] IV { get; set; }
            public byte[] SystTitle { get; set; }

            protected MbusStructure(StrategyRegistryEnhanced anagrafica)
            {
                OptionField = 0x01;
                Status = 0x00;
                FrameCounter = anagrafica.Parameters.parameters.FCON;
                KEY = StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT);
                SystTitle = DlmsProtocol.GetSysT(anagrafica.IDTLT);
            }
        }

        #endregion
    }
}





