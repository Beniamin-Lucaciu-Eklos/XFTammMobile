using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols.ModbusWrappers
{
    #region enumerativi

    public enum Protocol : byte
    {
        //Null = 0x00,
        DataTransfer = 0xE0,
        Test = 0xE1,
        HmLmConmmunication = 0xE2,
    }

    public enum Area : byte
    {
        UpgradeFirmware = 0x01,
        UpgradeCalibrazione = 0x02,
        Configurazione = 0x03,
        PrimoCollaudo = 0x04,
        UpgradeFirmwareMicroL = 0x11,
        FlashInterna = 0x80,
        RamInterna = 0x81,
        RamEsterna = 0x82,
        FlashEsterna = 0x83,
        TraceDiSistema = 0xA0
    }

    public enum Operation : byte
    {
        ClearAllArea = 0x00,
        FlashBlockErase = 0x01,
        WriteFrame = 0x02,
        ReadFrame = 0x04,
        Validate = 0x10,
        ValidateWithTime = 0x11,
        ValidateMulti = 0x12,
        CheckValidation = 0x13
    }

    public enum Result : byte
    {
        Success = 0x00,
        Failure = 0x80,
        UnknownCommand = 0x81,
        InvalidParameter = 0x82,
        InvalidAddress = 0x83,
        InvalidMsgLength = 0x84,
        AccessDenied = 0x85,
        WritingError = 0x86,
        WorkInProgress = 0x87
    }

    #endregion


    public class ModbusFiorentiniDataTransferWrapper : ModbusWrapper
    {
        public int ReceiveTimeout = 10000;
        public ModbusFiorentiniDataTransferWrapper(IBaseDevice Device, SACObjects.Communications.Protocols.BaseProtocol.TraficMeter traficMeter)
            : base(Device, traficMeter)
        {
            PacketCounter = 1;
        }

        #region override metodi

        private static object lockObject = new object();
        public override int SendBytes(byte[] data)
        {
            lock (lockObject)
            {
                try
                {
                    CommunicationDevice.Send(data);
                    traficMeter.Tx.Increment(data.Length);
                }
                catch (TimeoutException)
                {
                    return -(int)MODBUS_Error_Code.TIMEOUT;
                }
                catch (System.Net.Sockets.SocketException se)
                {
                    return -se.ErrorCode;
                }
                return data.Length;
            }
        }

        //Nei log di questa Receive prima usavo StringByteHelper.ByteArrayToString che mostra
        //i bytes compattati. Adesso uso LogHelper.HexFormat che li mostra intervallati da spazi.
        public override int ReceiveBytes(out byte[] message, int iExpectedLen, int iMillisecondsTimeOut)
        {
            lock (lockObject)
            {
                byte[] header;
                byte[] body;
                int receivedPacketId;
                message = null;
                do
                {
                    int nPacketLen = 7;
                    int result = CommunicationDevice.Receive(out header, nPacketLen, iMillisecondsTimeOut);

                    LoggerManager.Debug("ID {0} - Received {1} bytes for the header: {2}", CommunicationDevice.sHeaderLog, result, LogHelper.HexFormat(header));
                    if (result > 0)
                    {
                        traficMeter.Rx.Increment(result);
                    }
                    if (result < nPacketLen)    //Troppi pochi caratteri, lo considero un timeout
                    {
                        LoggerManager.Warn("ID {0} - Timeout: elapsed while waiting for {1} bytes of header", CommunicationDevice.sHeaderLog, nPacketLen);
                        return -(int)MODBUS_Error_Code.TIMEOUT;
                    }
                    int bodyLength = GetMessageSize(header, out receivedPacketId);
                    if (bodyLength <= 0)
                    {
                        CommunicationDevice.DiscardInBuffer(5); //Vale la pena svuotare il buffer?
                        return bodyLength;
                    }
                    //Estrazione dati
                    result = CommunicationDevice.Receive(out body, bodyLength - nPacketLen, 2000); //Il timeout qui potrebbe anche essere nullo? Nel MODBUS TCP ci sono problemi
                    LoggerManager.Debug("ID {0} - Received {1} bytes: {2}", CommunicationDevice.sHeaderLog, result, LogHelper.HexFormat(body));
                    if (result > 0)
                    {
                        traficMeter.Rx.Increment(0, result);
                    }
                    if (result < bodyLength - nPacketLen)    //Troppi pochi caratteri, lo considero un timeout
                    {
                        LoggerManager.Warn("ID {0} - Timeout elapsed while waiting for {2} bytes of message body", CommunicationDevice.sHeaderLog, bodyLength);
                        return -(int)MODBUS_Error_Code.TIMEOUT;
                    }

                    //Ricompongo l'intero messaggio.
                    message = new byte[header.Length + body.Length];
                    Array.Copy(header, message, header.Length);
                    Array.Copy(body, 0, message, header.Length, body.Length);
                }
                while (receivedPacketId < PacketCounter - 1); //Ripete l'attesa finché non arriva il messaggio di risposta alla domanda
                return message.Length;
            }
        }

        protected virtual int GetMessageSize(byte[] header, out int packetId)
        {
            packetId = header[2] * 256 + header[3];
            int bodysize = header[4] * 256 + header[5];
            LoggerManager.Debug("ID {0} - Receiving message n. {1} of length {2}", CommunicationDevice.sHeaderLog, packetId, bodysize);
            if (bodysize == 0)
            {
                LoggerManager.Warn("ID {0} - Invalid packet length of 0 byte", CommunicationDevice.sHeaderLog);
                return -(int)MODBUS_Error_Code.WRONG_FORMAT;
            }
            return bodysize;
        }

        #endregion

        #region invio e ricezione

        public Packet ReceivePacket(int timeoutMs)
        {
            byte[] bytes;
            Packet receivedPacket = null;
            int rxBytes = ReceiveBytes(out bytes, 0, timeoutMs);
            if (rxBytes > 0)
            {
                receivedPacket = new Packet(bytes);
            }
            return receivedPacket;
        }

        public Packet ReceivePacket()
        {
            byte[] bytes;
            Packet receivedPacket = null;
            int rxBytes = ReceiveBytes(out bytes, 0, ReceiveTimeout);
            if (rxBytes > 0)
            {
                receivedPacket = new Packet(bytes);
            }
            return receivedPacket;
        }

        #endregion

        #region azioni

        byte retries = 3;
        public bool ClearAllArea(byte slave, Area area)
        {
            byte attempts = 0;
            bool retVal = false;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildClearAreaMessage(slave, PacketCounter++, area);
                if (retVal = SendBytes(message) > 0)
                {
                    //Packet p = ReceivePacket(10000);
                    Packet p = ReceivePacket();
                    retVal = p == null ? false : checkMessage(p, Operation.ClearAllArea);
                }
                attempts++;
            }
            while (!retVal && attempts < retries);
            return retVal;
        }

        public bool FlashBlockErase(byte slave, Area area, ushort blockNumber)
        {
            byte attempts = 0;
            bool retVal = false;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildFlashBlockEraseaMessage(slave, PacketCounter++, area, blockNumber);
                if (retVal = SendBytes(message) > 0)
                {
                    //Packet p = ReceivePacket(10000);
                    Packet p = ReceivePacket();
                    retVal = p == null ? false : checkMessage(p, Operation.FlashBlockErase);
                }
                attempts++;
            }
            while (!retVal && attempts < retries);
            return retVal;
        }

        //Per aggiornamento firmware e scrittura della configurazione
        public bool WriteFrame(byte slave, Area area, uint startAddress, byte[] frame)
        {
            byte attempts = 0;
            bool retVal = false;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildWriteFrameMessage(slave, PacketCounter++, area, startAddress, frame);
                if (retVal = SendBytes(message) > 0)
                {
                    //Packet p = ReceivePacket(10000);
                    Packet p = ReceivePacket();
                    retVal = p == null ? false : checkMessage(p, Operation.WriteFrame);
                }
                attempts++;
            }
            while (!retVal && attempts < retries);
            return retVal;
        }

        //Per la lettura della configurazione
        public byte[] ReadFrame(byte slave, Area area, uint startAddress, ushort frameLen)
        {
            byte attempts = 0;
            byte[] retVal = null;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildReadFrameMessage(slave, PacketCounter++, area, startAddress, frameLen);
                if (SendBytes(message) > 0)
                {
                    //Packet p = ReceivePacket(10000);
                    Packet p = ReceivePacket();
                    if ((p != null) && checkMessage(p, Operation.ReadFrame))
                    {
                        retVal = p.data;
                    }
                }
                attempts++;
            }
            while (retVal != null && attempts < retries);
            return retVal;
        }

        public bool Validate(byte slave, Area area, uint imgDimension, ushort imgCRC)
        {
            byte attempts = 0;
            bool retVal = false;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildValidateMessage(slave, PacketCounter++, area, imgDimension, imgCRC);
                if (retVal = SendBytes(message) > 0)
                {
                    //Packet p = ReceivePacket(10000);
                    Packet p = ReceivePacket();
                    retVal = p == null ? false : checkMessage(p, Operation.Validate);
                }
                attempts++;
            }
            while (!retVal && attempts < retries);
            return retVal;
        }

        public bool Validate(byte slave, Area area, uint imgDimension, ushort imgCRC, int validationTime)
        {
            byte attempts = 0;
            bool retVal = false;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildValidateMessage(slave, PacketCounter++, area, imgDimension, imgCRC);
                if (retVal = SendBytes(message) > 0)
                {
                    Packet p = ReceivePacket(validationTime + ReceiveTimeout);
                    retVal = p == null ? false : checkMessage(p, Operation.Validate);
                }
                attempts++;
            }
            while (!retVal && attempts < retries);
            return retVal;
        }


        public bool ValidateImmediately(byte slave, Area area, uint imgDimension, ushort imgCRC)
        {
            byte attempts = 0;
            bool retVal = false;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildValidateImmediatelyMessage(slave, PacketCounter++, area, imgDimension, imgCRC);
                if (retVal = SendBytes(message) > 0)
                {
                    //Packet p = ReceivePacket(10000);
                    Packet p = ReceivePacket();
                    retVal = p == null ? false : checkMessage(p, Operation.ValidateWithTime);
                }
                attempts++;
            }
            while (!retVal && attempts < retries);
            return retVal;
        }

        public bool ValidateWithTime(byte slave, Area area, uint imgDimension, ushort imgCRC, DateTime dt)
        {
            byte attempts = 0;
            bool retVal = false;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildValidateWithTimeMessage(slave, PacketCounter++, area, imgDimension, imgCRC, dt);
                if (retVal = SendBytes(message) > 0)
                {
                    //Packet p = ReceivePacket(10000);
                    Packet p = ReceivePacket();
                    retVal = p == null ? false : checkMessage(p, Operation.ValidateWithTime);
                }
                attempts++;
            }
            while (!retVal && attempts < retries);
            return retVal;
        }

        public bool ValidateMulti(byte slave, Area area, uint imgDimension, ushort imgCRC, DateTime dt, byte[] slaves)
        {
            byte attempts = 0;
            bool retVal = false;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildValidateMultiMessage(slave, PacketCounter++, area, imgDimension, imgCRC, dt, slaves);
                if (retVal = SendBytes(message) > 0)
                {
                    //Packet p = ReceivePacket(10000);
                    Packet p = ReceivePacket();
                    retVal = p == null ? false : checkMessage(p, Operation.ValidateMulti);
                }
                attempts++;
            }
            while (!retVal && attempts < retries);
            return retVal;
        }

        public bool CheckValidation(byte slave, byte areaId)
        {
            byte attempts = 0;
            bool retVal = false;
            do
            {
                //Attenzione. Chiamo la buildMessage dentro il do perchè in caso di 
                //ripetizione dell'invio del pacchetto il packet counter deve aumentare.
                byte[] message = buildCheckValidationMessage(slave, PacketCounter++, areaId);
                if (retVal = SendBytes(message) > 0)
                {
                    //Packet p = ReceivePacket(10000);
                    Packet p = ReceivePacket();
                    retVal = p == null ? false : checkMessage(p, Operation.CheckValidation);
                }
                attempts++;
            }
            while (!retVal && attempts < retries);
            return retVal;
        }

        #endregion

        #region check response

        private bool checkOperation(Packet p, Operation sentOp)
        {
            bool retVal = ((((byte)(p.operation)) & 0x7F) == (byte)sentOp);
            if (!retVal)
                LoggerManager.Warn("ID {0} - Mismatching operation. Sent {1} Received {2}", CommunicationDevice.sHeaderLog, p.operation.ToString(), sentOp.ToString());
            return retVal;
        }

        private bool checkResult(Packet p)
        {
            Result r = (Result)p.data[0];
            LoggerManager.Debug("Result: {0} ", r.ToString());
            return r == Result.Success;
        }

        private bool checkMessage(Packet p, Operation sentOp)
        {
            bool retVal = checkOperation(p, sentOp);
            if (retVal)
                retVal = checkResult(p);
            return retVal;
        }

        #endregion

        #region costruzione messaggi

        public byte[] buildGenericMessage(byte slave, Protocol protocol, ushort packetId, Operation operation, byte[] data)
        {
            if (data == null)
                return null;

            Packet p = new Packet((ushort)(data.Length + 9));
            p.slave = slave;
            p.protocol = protocol;
            p.id = packetId;
            p.operation = operation;
            p.data = data;
            p.SetSize();
            p.WriteChecksum();
            return p.bytes;
        }

        public byte[] buildClearAreaMessage(byte slave, ushort packetId, Area area)
        {
            return buildGenericMessage(slave, Protocol.DataTransfer, packetId, Operation.ClearAllArea, new byte[] { (byte)area });
        }

        public byte[] buildFlashBlockEraseaMessage(byte slave, ushort packetId, Area area, ushort blockNumber)
        {
            byte[] data = new byte[3];
            data[0] = (byte)area;
            //Verificare l'ordine
            data[1] = (byte)((blockNumber & 0xFF00) >> 8);
            data[2] = (byte)(blockNumber & 0x00FF);
            return buildGenericMessage(slave, Protocol.DataTransfer, packetId, Operation.FlashBlockErase, data);
        }

        public byte[] buildWriteFrameMessage(byte slave, ushort packetId, Area area, uint startAddress, byte[] frame)
        {
            byte[] data = new byte[frame.Length + 7];
            data[0] = (byte)area;

            //Verificare l'ordine
            for (int i = 0; i < 4; i++)
            {
                data[1 + i] = (byte)((startAddress & (0xFF000000 >> 8 * i)) >> 8 * (3 - i));
            }

            ushort frameLen = (ushort)frame.Length;
            //Verificare l'ordine
            data[5] = (byte)((frameLen & 0xFF00) >> 8);
            data[6] = (byte)(frameLen & 0x00FF);

            Array.Copy(frame, 0, data, 7, frame.Length);

            return buildGenericMessage(slave, Protocol.DataTransfer, packetId, Operation.WriteFrame, data);
        }


        public byte[] buildReadFrameMessage(byte slave, ushort packetId, Area area, uint startAddress, ushort frameLen)
        {
            byte[] data = new byte[7];
            data[0] = (byte)area;

            //Verificare l'ordine
            for (int i = 0; i < 4; i++)
            {
                data[1 + i] = (byte)((startAddress & (0xFF000000 >> 8 * i)) >> 8 * (3 - i));
            }

            //Verificare l'ordine
            data[5] = (byte)((frameLen & 0xFF00) >> 8);
            data[6] = (byte)(frameLen & 0x00FF);

            return buildGenericMessage(slave, Protocol.DataTransfer, packetId, Operation.ReadFrame, data);
        }

        public byte[] buildValidateMessage(byte slave, ushort packetId, Area area, uint imgDimension, ushort imgCRC)
        {
            byte[] data = new byte[7];
            data[0] = (byte)area;

            //Verificare l'ordine
            for (int i = 0; i < 4; i++)
            {
                data[1 + i] = (byte)((imgDimension & (0xFF000000 >> 8 * i)) >> 8 * (3 - i));
            }

            //Verificare l'ordine
            data[5] = (byte)((imgCRC & 0xFF00) >> 8);
            data[6] = (byte)(imgCRC & 0x00FF);

            return buildGenericMessage(slave, Protocol.DataTransfer, packetId, Operation.Validate, data);
        }


        public byte[] buildValidateImmediatelyMessage(byte slave, ushort packetId, Area area, uint imgDimension, ushort imgCRC)
        {
            byte[] data = new byte[12];
            data[0] = (byte)area;

            //Verificare l'ordine
            for (int i = 0; i < 4; i++)
            {
                data[1 + i] = (byte)((imgDimension & (0xFF000000 >> 8 * i)) >> 8 * (3 - i));
            }

            //Verificare l'ordine. Verificato.
            data[5] = (byte)(imgCRC & 0x00FF);
            data[6] = (byte)((imgCRC & 0xFF00) >> 8);

            data[7] = 0;
            data[8] = 1;
            data[9] = 1;
            data[10] = 0;
            data[11] = 0;

            return buildGenericMessage(slave, Protocol.DataTransfer, packetId, Operation.ValidateWithTime, data);
        }


        public byte[] buildValidateWithTimeMessage(byte slave, ushort packetId, Area area, uint imgDimension, ushort imgCRC, DateTime dt)
        {
            byte[] data = new byte[12];
            data[0] = (byte)area;

            //Verificare l'ordine
            for (int i = 0; i < 4; i++)
            {
                data[1 + i] = (byte)((imgDimension & (0xFF000000 >> 8 * i)) >> 8 * (3 - i));
            }

            //Verificare l'ordine. Verificato.
            data[5] = (byte)(imgCRC & 0x00FF);
            data[6] = (byte)((imgCRC & 0xFF00) >> 8);

            data[7] = (byte)(dt.Year - 2000);
            data[8] = (byte)(dt.Month);
            data[9] = (byte)(dt.Day);
            data[10] = (byte)(dt.Hour);
            data[11] = (byte)(dt.Minute);

            return buildGenericMessage(slave, Protocol.DataTransfer, packetId, Operation.ValidateWithTime, data);
        }

        public byte[] buildValidateMultiMessage(byte slave, ushort packetId, Area area, uint imgDimension, ushort imgCRC, DateTime dt, byte[] slaves)
        {
            byte[] data = new byte[slaves.Length + 13];
            data[0] = (byte)area;

            //Verificare l'ordine
            for (int i = 0; i < 4; i++)
            {
                data[1 + i] = (byte)((imgDimension & (0xFF000000 >> 8 * i)) >> 8 * (3 - i));
            }

            //Verificare l'ordine
            data[5] = (byte)((imgCRC & 0xFF00) >> 8);
            data[6] = (byte)(imgCRC & 0x00FF);

            data[7] = (byte)(dt.Year - 2000);
            data[8] = (byte)(dt.Month);
            data[9] = (byte)(dt.Day);
            data[10] = (byte)(dt.Hour);
            data[11] = (byte)(dt.Minute);
            data[12] = (byte)(dt.Second);

            Array.Copy(slaves, 0, data, 13, slaves.Length);

            return buildGenericMessage(slave, Protocol.DataTransfer, packetId, Operation.ValidateMulti, data);
        }

        public byte[] buildCheckValidationMessage(byte slave, ushort packetId, byte areaId)
        {
            return buildGenericMessage(slave, Protocol.DataTransfer, packetId, Operation.CheckValidation, new byte[] { areaId });
        }

        #endregion

        #region Metodi di send message

        //public int sendClearAreaMessage(byte slave, ushort packetId, Area area)
        //{
        //    byte[] message = buildClearAreaMessage(slave, packetId, area);
        //    return SendBytes(message);
        //}

        //public int sendFlashBlockEraseaMessage(byte slave, ushort packetId, Area area, ushort blockNumber)
        //{
        //    byte[] message = buildFlashBlockEraseaMessage(slave, packetId, area, blockNumber);
        //    return SendBytes(message);
        //}

        ////public int sendWriteFrameMessage(byte slave, ushort packetId, Area area, uint startAddress, byte[] frame)
        ////{
        ////    byte[] message = buildWriteFrameMessage(slave, packetId, area, startAddress, frame);
        ////    return SendBytes(message);
        ////}

        ////public int sendReadFrameMessage(byte slave, ushort packetId, Area area, uint startAddress, ushort frameLen)
        ////{
        ////    byte[] message = buildReadFrameMessage(slave, packetId, area, startAddress, frameLen);
        ////    return SendBytes(message);
        ////}

        //public int sendValidateMessage(byte slave, ushort packetId, Area area, uint imgDimension, ushort imgCRC)
        //{
        //    byte[] message = buildValidateMessage(slave, packetId, area, imgDimension, imgCRC);
        //    return SendBytes(message);
        //}

        //public int sendValidateWithTimeMessage(byte slave, ushort packetId, Area area, uint imgDimension, ushort imgCRC, DateTime dt)
        //{
        //    byte[] message = buildValidateWithTimeMessage(slave, packetId, area, imgDimension, imgCRC, dt);
        //    return SendBytes(message);
        //}

        //public int sendValidateMultiMessage(byte slave, ushort packetId, Area area, uint imgDimension, ushort imgCRC, DateTime dt, byte[] slaves)
        //{
        //    byte[] message = buildValidateMultiMessage(slave, packetId, area, imgDimension, imgCRC, dt, slaves);
        //    return SendBytes(message);
        //}

        //public int sendCheckValidationMessage(byte slave, ushort packetId, byte areaId)
        //{
        //    byte[] message = buildCheckValidationMessage(slave, packetId, areaId);
        //    return SendBytes(message);
        //}

        #endregion


        #region pacchetto

        public class Packet
        {
            private byte[] _bytes;
            //private ushort _id;
            //private byte[] _data;

            public Packet(ushort totLen)
            {
                _bytes = new byte[totLen];
            }

            public Packet()
            {
                _bytes = new byte[9];
            }

            //Utile in ricezione.
            public Packet(byte[] bytes)
            {
                _bytes = new byte[bytes.Length];
                Array.Copy(bytes, _bytes, bytes.Length);
            }

            public byte slave
            {
                get
                {
                    return _bytes[0];
                }

                set
                {
                    _bytes[0] = value;
                }
            }

            public Protocol protocol
            {
                get
                {
                    return (Protocol)_bytes[1];
                }

                set
                {
                    _bytes[1] = (byte)value;
                }
            }

            public ushort id
            {
                get
                {
                    //Verificare l'ordine
                    ushort result;
                    result = (ushort)((_bytes[2] << 8) + _bytes[3]);
                    return result;
                }

                set
                {
                    //Verificare l'ordine
                    _bytes[2] = (byte)((value & 0xFF00) >> 8);
                    _bytes[3] = (byte)(value & 0x00FF);
                }
            }

            public Operation operation
            {
                get
                {
                    return (Operation)_bytes[6];
                }

                set
                {
                    _bytes[6] = (byte)value;
                }
            }

            public byte[] data
            {
                get
                {
                    byte[] result = new byte[_bytes.Length - 9];
                    Array.Copy(_bytes, 7, result, 0, _bytes.Length - 9);
                    return result;
                }

                set
                {
                    //Qui potrei mettere un controllo: se le lunghezze non combaciano mi creo un nuovo array bytes e ci ricopio l'header.
                    if (_bytes.Length - 9 != value.Length)
                    {
                        byte[] tmpBytes = new byte[value.Length + 9];
                        Array.Copy(_bytes, tmpBytes, 6);
                        _bytes = tmpBytes;
                        LoggerManager.Warn("Packet lenght is changed");
                    }
                    Array.Copy(value, 0, _bytes, 7, value.Length);
                }
            }

            public void WriteChecksum()
            {
                ushort totCRC = CRC16_MODBUS_l.Crc.Calculate(_bytes, 0, _bytes.Length - 2);
                //Verificare l'ordine. Verificato!
                _bytes[_bytes.Length - 1] = (byte)((totCRC & 0xff00) >> 8);
                _bytes[_bytes.Length - 2] = (byte)(totCRC & 0xff);
            }

            public void SetSize()
            {
                if ((_bytes.Length) > UInt16.MaxValue)
                {
                    //Lancio una eccezione?
                    LoggerManager.Error("Packet too long");
                }
                ushort size = (ushort)(_bytes.Length);
                //Verificare l'ordine
                _bytes[4] = (byte)((size & 0xFF00) >> 8);
                _bytes[5] = (byte)(size & 0x00FF);
            }

            public byte[] bytes
            {
                get
                {
                    byte[] tmpBytes = new byte[_bytes.Length];
                    Array.Copy(_bytes, tmpBytes, _bytes.Length);
                    return tmpBytes;
                }
            }

        }

        #endregion
    }
}
