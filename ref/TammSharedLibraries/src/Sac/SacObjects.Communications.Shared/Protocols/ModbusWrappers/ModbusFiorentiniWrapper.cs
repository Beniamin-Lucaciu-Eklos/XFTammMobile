using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols.ModbusWrappers
{
    public class ModbusFiorentiniWrapper : ModbusTCPWrapper
    {
        public enum SecureTalkType
        {
            None,
            AES128ECB,
        }

        public enum AntiReplayType
        {
            None,
            Basic,
        }

        public enum CrcPresence : ushort
        {
            NONE = 0x0000,
            CRC1 = 0x0001,
            CRC2 = 0x0002,
            BOTH = 0x0003,
        }

        public const CrcPresence NORMAL_MESSAGE_CRC = CrcPresence.CRC2;
        public const CrcPresence CUSTOM_MESSAGE_CRC = CrcPresence.BOTH;

        public class SecurityNodeInfo
        {
            public SecureTalkType SecureTalk = SecureTalkType.None;
            public AntiReplayType AntiReplay = AntiReplayType.None;
            public SecurityNodeInfo()
            {
                //Key = new byte[16];
            }

            //E' tutto pubblico. vedi se si puo' migliorare la sicurezza della chiave.
            private byte[] encryptionKey = new byte[16];
            public byte[] Key
            {
                get
                {
                    return encryptionKey;
                }
                set
                {
                    Array.Copy(value, encryptionKey, Math.Min(value.Length, encryptionKey.Length));
                }
            }
        }

        SecurityNodeInfo SecurityNode = new SecurityNodeInfo();

        public ModbusFiorentiniWrapper(IBaseDevice Device, SACObjects.Communications.Protocols.BaseProtocol.TraficMeter traficMeter, MasterSlave masterSlave) : base(Device, traficMeter, masterSlave) { }

        public void SetSecurity(SecureTalkType TalkType, AntiReplayType Antireplay)
        {
            SecurityNode.SecureTalk = TalkType;
            SecurityNode.AntiReplay = Antireplay;
        }

        public void SetSecurityKey(byte[] key)
        {
            SecurityNode.Key = key;
        }

        public override int SendBytes(byte[] data)
        {
            //Simone: antireplay senza cifratura mi pare avere poco senso pratico per cui per ora non lo prevedo
            byte[] message;
            if (SecurityNode.SecureTalk != SecureTalkType.None)
            {
                data = EncryptBody(data);
            }
            if (((data[1] & 0x40) == 0) && (SecurityNode.SecureTalk == SecureTalkType.None))
            {
                message = BuildStandardMessage(data);
            }
            else
            {
                message = BuildCustomMessage(data);
            }
            return SendMessage(message);
        }

        //I messaggi del protocollo con un CRC: standard per lo smartlog.
        protected override byte[] BuildStandardMessage(byte[] data)
        {
            List<byte> messaggio = new List<byte>(data.Length + 6);
            messaggio.AddRange(BitConverter.GetBytes(UintHelper.SwapUshort(PacketCounter)));                 //Transaction identifier
            PacketCounter++;

            ////Non considero la sicurezza nè l'antireply
            //messaggio.AddRange(BitConverter.GetBytes(UintHelper.SwapUshort((ushort)normalMessageCrC)));

            //Considero anche eventiale antireply e sicurezza
            messaggio.AddRange(GetProtocolId(NORMAL_MESSAGE_CRC));

            //Calcolo della size
            ushort size = (ushort)(data.Length + 2);
            //ushort size = (ushort)data.Length;
            //if ((NORMAL_MESSAGE_CRC & CrcPresence.CRC1) == CrcPresence.CRC1)
            //{
            //    size += 2;
            //}
            //if ((NORMAL_MESSAGE_CRC & CrcPresence.CRC2) == CrcPresence.CRC2)
            //{
            //    size += 2;
            //}
            messaggio.AddRange(BitConverter.GetBytes(UintHelper.SwapUshort(size))); //Length

            ////CRC1
            //if ((NORMAL_MESSAGE_CRC & CrcPresence.CRC1) == CrcPresence.CRC1)
            //{
            //    UInt16 crc1 = CRC16_MODBUS_l.Crc.Calculate(messaggio.ToArray());
            //    messaggio.AddRange(BitConverter.GetBytes(crc1));                               
            //}
            messaggio.AddRange(data);
            UInt16 crc2 = CRC16_MODBUS_l.Crc.Calculate(messaggio.ToArray());
            messaggio.AddRange(BitConverter.GetBytes(crc2));

            //if ((NORMAL_MESSAGE_CRC & CrcPresence.CRC2) == CrcPresence.CRC2)
            //{
            //    UInt16 crc2 = CRC16_MODBUS_l.Crc.Calculate(messaggio.ToArray());
            //    messaggio.AddRange(BitConverter.GetBytes(crc2));
            //}
            byte[] result = messaggio.ToArray();
            LoggerManager.Debug("ID {0} - Sending: MBAP header {1}, data frame: {2}", CommunicationDevice.sHeaderLog, LogHelper.HexFormat(result, 0, 6), LogHelper.HexFormat(data));
            return result;
        }

        //I messaggi del protocollo custom
        protected byte[] BuildCustomMessage(byte[] data)
        {
            List<byte> messaggio = new List<byte>(data.Length + 6 + 4);
            messaggio.AddRange(BitConverter.GetBytes(UintHelper.SwapUshort(PacketCounter)));                //Transaction identifier
            PacketCounter++;
            messaggio.AddRange(GetProtocolId(CUSTOM_MESSAGE_CRC));                                          //Protocol identifier (MSB),(LSB)
            messaggio.AddRange(BitConverter.GetBytes(UintHelper.SwapUshort((UInt16)(data.Length + 4))));    //Length: occorre aggiungere la lunghezza dei due CRC (2 byte ciascuno)
            messaggio.Add(data[0]);                                                                         //SlaveAddress
            messaggio.Add(data[1]);                                                                         //FCode
            UInt16 crc1 = CRC16_MODBUS_l.Crc.Calculate(messaggio.ToArray());
            messaggio.AddRange(BitConverter.GetBytes(crc1));                                                //CRC1
            if (data.Length > 2)
                messaggio.AddRange(data.Skip(2));                                                           //Eventuale Payload
            UInt16 crc2 = CRC16_MODBUS_l.Crc.Calculate(messaggio.ToArray());
            messaggio.AddRange(BitConverter.GetBytes(crc2));
            byte[] result = messaggio.ToArray();                                                            //CRC2
            LoggerManager.Debug($"ID {CommunicationDevice.sHeaderLog} - Sending: HEAD {LogHelper.HexFormat(result, 0, 8)}, CRC1 {crc1}, DATA {LogHelper.HexFormat(result, 10, result.Length - 12)} CRC2 {LogHelper.HexFormat(result, result.Length - 2, 2)}");
            return result;
        }

        private byte[] GetProtocolId(CrcPresence crcPresence)
        {
            const byte ANTIREPLAY_BASE = 0x04;
            const byte CIFRATO_AES128 = 0x10;
            byte[] result = BitConverter.GetBytes(UintHelper.SwapUshort((ushort)crcPresence));
            if (SecurityNode.SecureTalk == SecureTalkType.AES128ECB)
                result[1] |= CIFRATO_AES128;
            if (SecurityNode.AntiReplay == AntiReplayType.Basic)
                result[1] |= ANTIREPLAY_BASE;
            return result;
        }

        //Ammetto solo valori che indicano la presenza del CRC, niente cifratura e niente anti reply 
        protected override bool isCorrectProtocolId(ushort protocolId)
        {
            //Ammetto solo valori che indicano la presenza del CRC, niente cifratura e niente anti reply 
            return Enum.IsDefined(typeof(CrcPresence), protocolId);
        }

        private byte[] EncryptBody(byte[] data)
        {
            byte[] cryptedPacket;
            List<byte> messaggio = new List<byte>();
            messaggio.Add(data[0]);
            messaggio.Add(data[1]);
            switch (SecurityNode.AntiReplay)
            {
                case AntiReplayType.None:
                    break;
                case AntiReplayType.Basic:
                    List<byte> newdata = new List<byte>();
                    newdata.AddRange(BitConverter.GetBytes(UintHelper.SwapUshort(PacketCounter)));
                    newdata.AddRange(data);
                    data = newdata.ToArray();
                    break;
                default:
                    throw new Exception("Unknown anti replay mechanism: " + SecurityNode.AntiReplay.ToString());
            }
            switch (SecurityNode.SecureTalk)
            {
                case SecureTalkType.AES128ECB:
                    LoggerManager.Debug("clear packet: {0}", LogHelper.HexFormat(data.Skip(2).ToArray()));
                    //messaggio.AddRange(CryptographyHelper.EncryptAES128ECB(data.Skip(2).ToArray(), SecurityNode.Key));
                    cryptedPacket = AESCryptoHelper.EncryptAes128Ecb(data.Skip(2).ToArray(), SecurityNode.Key);
                    messaggio.AddRange(cryptedPacket);
                    LoggerManager.Debug("crypted packet: {0}", LogHelper.HexFormat(cryptedPacket));
                    break;
                default:
                    throw new Exception("Unknown ciphering mechanism: " + SecurityNode.SecureTalk.ToString());
            }
            return messaggio.ToArray();
        }

        private byte[] PreparePayloadData(ushort usProtocolId, byte[] data)
        {
            byte[] result = null;
            //Estraggo solo la parte relativa ai CRC
            CrcPresence protoIDCrc = (CrcPresence)((int)usProtocolId & (int)CrcPresence.BOTH);

            switch (protoIDCrc)
            {
                case CrcPresence.NONE:
                    result = data;
                    break;

                case CrcPresence.CRC1:
                    result = new byte[data.Length - 2];
                    Array.Copy(data, result, 2);
                    Array.Copy(data, 4, result, 2, data.Length - 2);
                    break;

                case CrcPresence.CRC2:
                    result = new byte[data.Length - 2];
                    Array.Copy(data, result, data.Length - 2);
                    break;

                case CrcPresence.BOTH:
                    result = new byte[data.Length - 4];
                    Array.Copy(data, result, 2);
                    Array.Copy(data, 4, result, 2, data.Length - 6);
                    break;
            }

            //Decidere se scegliere in base a protocolId o a SecurityNode
            switch (SecurityNode.SecureTalk)
            {
                case SecureTalkType.None:
                    break;
                case SecureTalkType.AES128ECB:
                    LoggerManager.Debug("crypted packet: {0}", LogHelper.HexFormat(result));
                    result = AESCryptoHelper.DecryptAes128Ecb(result, SecurityNode.Key);
                    LoggerManager.Debug("decrypted packet: {0}", LogHelper.HexFormat(result));
                    break;
                default:
                    throw new Exception("Unknown ciphering mechanism: " + SecurityNode.SecureTalk.ToString());
            }
            //Decidere se scegliere in base a protocolId o a SecurityNode
            switch (SecurityNode.AntiReplay)
            {
                case AntiReplayType.None:
                    break;
                case AntiReplayType.Basic:
                    if (result == null || result.Length < 2)
                        throw new Exception("Come è possibile?");
                    UInt16 ReceivedSecurePackNumber = (UInt16)(((UInt16)result[0] << 8) + result[1]);
                    if (ReceivedSecurePackNumber != PacketCounter)
                    {
                        LoggerManager.Warn("Failed anti-replay check: received {0} instead of {1}", ReceivedSecurePackNumber, PacketCounter);
                        result = new byte[0];
                    }
                    else
                        result = result.Skip(2).ToArray();
                    break;
                default:
                    throw new Exception("Unknown anti replay mechanism: " + SecurityNode.AntiReplay.ToString());
            }
            return result;
        }

        public override int ReceiveBytes(out byte[] message, int iUnused, int iMillisecondsTimeOut)
        {
            byte[] header;
            int result = base.ReceiveBytes(out header, out message, iUnused, iMillisecondsTimeOut);
            if (result < 0)
            {
                LoggerManager.Warn("ID {0} - error on receiving bytes", base.CommunicationDevice.sHeaderLog);
                return result;
            }
            byte[] completeMessage = new byte[header.Length + message.Length];
            Array.Copy(header, 0, completeMessage, 0, header.Length);
            Array.Copy(message, 0, completeMessage, header.Length, message.Length);
            LoggerManager.Debug("ID {0} - Received {1} bytes for the complete message: {2}", CommunicationDevice.sHeaderLog, completeMessage.Length, LogHelper.HexFormat(completeMessage));

            //Nel protocolId c'è l'informazione della presenza dei CRC
            ushort usProtocolId = (ushort)(header[2] * 256 + header[3]);

            //Estraggo solo la parte relativa ai CRC
            CrcPresence protoIDCrc = (CrcPresence)((int)usProtocolId & (int)CrcPresence.BOTH);

            //Verifica dei CRC. Potrei mettere questa parte in un metodo a se stante.
            bool crcResult = false;
            //Verifico la presenza di CRC1.    
            if ((protoIDCrc & CrcPresence.CRC1) == CrcPresence.CRC1)
            {
                crcResult = checkCrc1(completeMessage);
                if (!crcResult)
                {
                    LoggerManager.Warn("ID {0} - Message rejected: CRC1 fail", CommunicationDevice.sHeaderLog);
                    return -(int)MODBUS_Error_Code.WRONG_FORMAT;
                }
            }

            if ((protoIDCrc & CrcPresence.CRC2) == CrcPresence.CRC2)
            {
                crcResult = checkCrc2(completeMessage);
                if (!crcResult)
                {
                    LoggerManager.Warn("ID {0} - Message rejected: CRC2 fail", CommunicationDevice.sHeaderLog);
                    return -(int)MODBUS_Error_Code.WRONG_FORMAT;
                }
            }

            message = PreparePayloadData(usProtocolId, message);
            return message.Length;
        }

        //private bool crcContinuationCheck(byte[] buffer)
        //{
        //    byte[] crc1 = new byte[2];
        //    crc1[0] = buffer[2];
        //    crc1[1] = buffer[3];
        //    //int crc1Read = crc1[0] * 256 + crc1[1];
        //    int crc1Read = crc1[1] * 256 + crc1[0];

        //    byte[] crc2 = new byte[2];
        //    crc2[0] = buffer[buffer.Length - 2];
        //    crc2[1] = buffer[buffer.Length - 1];
        //    //int crc2Read = crc2[0] * 256 + crc2[1];
        //    int crc2Read = crc2[1] * 256 + crc2[0];

        //    byte[] crcBuffer = new byte[buffer.Length - 4];
        //    Array.Copy(buffer, 2, crcBuffer, 0, buffer.Length - 4);

        //    //Verifica CRC2 sulla base di CRC1
        //    //Nel caso true non puo' funzionare perchè qui il buffer contiene solo la seconda parte del pacchetto: manca la intestazione. 
        //    ushort crcIntermedio = (ushort)crc1Read;
        //    ushort calculatedCrc2 = CRC16_MODBUS_l.Crc.CalculateContinue(crcIntermedio, crcBuffer);
        //    if (crc2Read != calculatedCrc2)
        //        return false;
        //    return true;
        //}

        //private bool crcCompleteCheck(byte[] buffer)
        //{
        //    byte[] crc2 = new byte[2];
        //    crc2[0] = buffer[buffer.Length - 2];
        //    crc2[1] = buffer[buffer.Length - 1];
        //    //int crc2Read = crc2[0] * 256 + crc2[1];
        //    int crc2Read = crc2[1] * 256 + crc2[0];

        //    byte[] crcBuffer = new byte[buffer.Length - 2];
        //    Array.Copy(buffer, 0, crcBuffer, 0, buffer.Length - 2);
        //    ushort calculatedCrc2 = CRC16_MODBUS_l.Crc.Calculate(crcBuffer);
        //    if (crc2Read != calculatedCrc2)
        //        return false;
        //    return true;
        //}

        private bool checkCrc1(byte[] buffer)
        {
            //Il calcolo di CRC1 deve essere calcolato sui primi 8 bytes
            byte[] crcBuffer = new byte[8];
            Array.Copy(buffer, crcBuffer, 8);
            ushort calculatedCrc1 = CRC16_MODBUS_l.Crc.Calculate(crcBuffer);
            ushort readCrc1 = (ushort)(buffer[9] * 256 + buffer[8]);
            return calculatedCrc1 == readCrc1;
        }

        private bool checkCrc2(byte[] buffer)
        {
            //Il calcolo di CRC1 deve essere calcolato sui primi 8 bytes
            byte[] crcBuffer = new byte[buffer.Length - 2];
            Array.Copy(buffer, crcBuffer, buffer.Length - 2);
            ushort calculatedCrc2 = CRC16_MODBUS_l.Crc.Calculate(crcBuffer);
            ushort readCrc2 = (ushort)(buffer[buffer.Length - 1] * 256 + buffer[buffer.Length - 2]);
            return calculatedCrc2 == readCrc2;
        }
    }
}
