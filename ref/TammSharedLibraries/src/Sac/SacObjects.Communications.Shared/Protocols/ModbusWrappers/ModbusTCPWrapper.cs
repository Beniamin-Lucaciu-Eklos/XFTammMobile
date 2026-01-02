using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols.ModbusWrappers
{
    public class ModbusTCPWrapper : ModbusWrapper
    {
        protected MasterSlave masterSlave;

        public ModbusTCPWrapper(IBaseDevice Device, BaseProtocol.TraficMeter traficMeter, MasterSlave masterSlave = MasterSlave.Master) : base(Device, traficMeter)
        {
            this.masterSlave = masterSlave;
        }

        public override int SendBytes(byte[] data)
        {
            byte[] message = BuildStandardMessage(data);
            return SendMessage(message);
        }
        protected int SendMessage(byte[] message)
        {
            lock (lockObject)
            {
                try
                {
                    CommunicationDevice.Send(message);
                    traficMeter.Tx.Increment(message.Length);
                }
                catch (TimeoutException)
                {
                    return -(int)MODBUS_Error_Code.TIMEOUT;
                }
                catch (System.Net.Sockets.SocketException se)
                {
                    return -se.ErrorCode;
                }
                return 0;
            }
        }
        protected virtual byte[] BuildStandardMessage(byte[] data)
        {
            List<byte> messaggio = new List<byte>(data.Length + 6);
            messaggio.AddRange(BitConverter.GetBytes(UintHelper.SwapUshort(PacketCounter)));       //Transaction identifier
            if (masterSlave == MasterSlave.Master)
                PacketCounter++;
            messaggio.Add(0);                                                                      //Protocol identifier (MSB)
            messaggio.Add(0);                                                                      //Protocol identifier (LSB)
            messaggio.AddRange(BitConverter.GetBytes(UintHelper.SwapUshort((UInt16)data.Length))); //Length
            messaggio.AddRange(data);
            byte[] result = messaggio.ToArray();
            LoggerManager.Debug($"ID {CommunicationDevice.sHeaderLog} - Sending: MBAP header {LogHelper.HexFormat(result, 0, 6)}, data frame: {LogHelper.HexFormat(data)}");
            return result;
        }

        public override int ReceiveBytes(out byte[] message, int iUnused, int iMillisecondsTimeOut)
        {
            byte[] unused_header;
            return ReceiveBytes(out unused_header, out message, iUnused, iMillisecondsTimeOut);
        }

        private readonly object lockObject = new object();
        protected virtual int ReceiveBytes(out byte[] header, out byte[] message, int iUnused, int iMillisecondsTimeOut)
        {
            lock (lockObject)
            {
                header = null;
                message = null;
                int TransmissionIdentity;
                while (true)    //Ripete l'attesa finché non arriva il messaggio di risposta alla domanda
                {
                    int BodyLength = ReceiveBodyLength(out header, out TransmissionIdentity, iMillisecondsTimeOut);
                    //LoggerManager.Debug("ID {0} - Received message #{1} waiting #{2}", CommunicationDevice.sHeaderLog, TransmissionIdentity, PacketCounter - 1);
                    if (BodyLength <= 0)
                    {
                        CommunicationDevice.DiscardInBuffer(5); //Vale la pena svuotare il buffer?
                        return BodyLength;
                    }
                    //Estrazione dati
                    int result = CommunicationDevice.Receive(out message, BodyLength, 20000); //Il timeout qui potrebbe anche essere nullo? Nel MODBUS TCP ci sono problemi
                    //CommunicationDevice.DiscardInBuffer(); //butto tutti i caratteri in più che il device mi puo' mandare per errore. (Capita con i simulatori)
                    LoggerManager.Debug($"ID {CommunicationDevice.sHeaderLog} - Received {result} bytes: {StringByteHelper.ByteArrayToString(message)}");
                    if (result > 0)
                        traficMeter.Rx.Increment(0, result);
                    if (result < BodyLength)    //Troppi pochi caratteri, lo considero un timeout
                    {
                        LoggerManager.Warn($"ID {CommunicationDevice.sHeaderLog} - TimeOut: {iMillisecondsTimeOut}ms elapsed while waiting for {BodyLength} bytes of PDU");
                        return -(int)MODBUS_Error_Code.TIMEOUT;                                       //TimeOut
                    }
                    if (masterSlave == MasterSlave.Master)
                    {
                        if ((TransmissionIdentity + 1) == PacketCounter)
                            return message.Length;
                        LoggerManager.Debug($"ID {CommunicationDevice.sHeaderLog} - Received message #{TransmissionIdentity} while waiting #{PacketCounter - 1}, continue waiting");
                    }
                    else
                    {
                        PacketCounter = (ushort)TransmissionIdentity;
                        return message.Length;
                    }
                }
            }
        }

        int ReceiveBodyLength(out byte[] header, out int TransmissionIdentity, int iMillisecondsTimeOut)
        {
            //Attendere una risposta con il MBAP Header
            int nPacketLen = 6;
            int result = CommunicationDevice.Receive(out header, nPacketLen, iMillisecondsTimeOut);
            LoggerManager.Debug($"ID {CommunicationDevice.sHeaderLog} - Received {result} bytes for the MBAP Header: {StringByteHelper.ByteArrayToString(header)}");
            if (result > 0)
                traficMeter.Rx.Increment(result);
            if (result < nPacketLen)    //Troppi pochi caratteri, lo considero un timeout
            {
                LoggerManager.Warn($"ID {CommunicationDevice.sHeaderLog} - TimeOut: {iMillisecondsTimeOut}ms elapsed while waiting for {nPacketLen} bytes of MBAP Header");
                TransmissionIdentity = 0;
                return -(int)MODBUS_Error_Code.TIMEOUT;                                       //TimeOut
            }
            return GetBodySize(header, out TransmissionIdentity);
        }

        protected int GetBodySize(byte[] header, out int MessageId)
        {
            MessageId = header[0] * 256 + header[1];
            LoggerManager.Debug($"ID {CommunicationDevice.sHeaderLog} - Receiving message n. {MessageId}");
            ushort ProtocolId = (ushort)(header[2] * 256 + header[3]);
            if (!isCorrectProtocolId(ProtocolId))
            {
                LoggerManager.Warn($"ID {CommunicationDevice.sHeaderLog} - Wrong Protocol Identitifier: 0x{header[2]:X2}{header[3]:X2}");
                return -(int)MODBUS_Error_Code.WRONG_FORMAT;                                       //Wrong Format
            }
            int bodysize = header[4] * 256 + header[5];
            if (bodysize == 0)
            {
                LoggerManager.Warn($"ID {CommunicationDevice.sHeaderLog} - Invalid packet length of 0 byte");
                return -(int)MODBUS_Error_Code.WRONG_FORMAT;                                       //Wrong Format
            }
            return bodysize;
        }

        protected virtual bool isCorrectProtocolId(ushort protocolId)
        {
            return protocolId == 0;
        }
    }
}
