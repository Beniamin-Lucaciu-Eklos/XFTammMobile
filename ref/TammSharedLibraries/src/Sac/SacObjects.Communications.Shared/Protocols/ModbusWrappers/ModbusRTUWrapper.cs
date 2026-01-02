using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols.ModbusWrappers
{
    public class ModbusRTUWrapper : ModbusWrapper
    {
        public ModbusRTUWrapper(IBaseDevice Device, SACObjects.Communications.Protocols.BaseProtocol.TraficMeter traficMeter) : base(Device, traficMeter) { }

        public override int SendBytes(byte[] data)
        {
            List<byte> pacchetto = new List<byte>(data.Length + 2);
            System.Threading.Thread.Sleep(50);   //Tempo di attesa minimo tra due trasmissioni
            pacchetto.AddRange(data);
            //Calcolo CRC
            UInt16 crc = CRC16_MODBUS_l.Crc.Calculate(data);
            pacchetto.Add((byte)crc);
            pacchetto.Add((byte)(crc >> 8));
            LoggerManager.Debug("ID {0} - Sending RTU frame {1}", CommunicationDevice.sHeaderLog, LogHelper.HexFormat(pacchetto.ToArray()));
            try
            {
                CommunicationDevice.Send(pacchetto.ToArray());
            }
            catch (TimeoutException)
            {
                return -(int)MODBUS_Error_Code.TIMEOUT_WHILE_SENDING_ON_SERIAL_PORT;
            }
            catch (System.Net.Sockets.SocketException se)
            {
                return -se.ErrorCode;
            }
            traficMeter.Tx.Increment(pacchetto.Count);
            System.Threading.Thread.Sleep(50);   //Tempo di attesa minimo tra due trasmissioni
            return 0;
        }
        //TODO (Simone): generalizzare per l'attesa di un pacchetto di dimensione variabile delimitato da intervalli temporali di 'silenzio' (tramite socket?!?!?)
        //Impossibile da realizzare (almeno io non ci riesco)
        //Procedo quindi ipotizzando che un intero pacchetto MODBUS/RTU entri in un datagram IP e quindi con una sola lettura possa riuscire a recuperare un intero pacchetto
        public override int ReceiveBytes(out byte[] message, int iExpectedLen, int iMillisecondsTimeOut)
        {
            message = null;
            byte[] tmpMessage;
            //Attendere una risposta con il CRC in più (2 byte)
            int iLunghezza = iExpectedLen + 2;
            int result = CommunicationDevice.Receive(out tmpMessage, iLunghezza, iMillisecondsTimeOut);
            LoggerManager.Debug("ID {0} - Received {1} bytes: {2}", CommunicationDevice.sHeaderLog, result, StringByteHelper.ByteArrayToString(tmpMessage.Take(result)));
            if (result != 0)
                traficMeter.Rx.Increment(tmpMessage.Length);
            if (result < iLunghezza)    //Troppi pochi caratteri, lo considero un errore
            {
                //Prima verifico che sia una eccezione MODBUS
                if (result == 5)
                {
                    if (!CheckCRC(tmpMessage))
                    {
                        LoggerManager.Info("ID {0} - CRC failed in MODBUS/RTU Exception frame", CommunicationDevice.sHeaderLog);
                        return -(int)MODBUS_Error_Code.CHECK_FAIL;                                      //CRC sbagliato
                    }
                    LoggerManager.Info("ID {0} - Modbus Exception: {1}", CommunicationDevice.sHeaderLog, (MODBUS_Error_Code)(tmpMessage[2] + 0x10));
                    return -(int)(tmpMessage[2] + 0x10);
                }

                //altrimenti lo considero un timeout
                LoggerManager.Warn("ID {0} - TimeOut ({1}ms): while waiting for {2}", CommunicationDevice.sHeaderLog, iMillisecondsTimeOut, iLunghezza);
                return -(int)MODBUS_Error_Code.TIMEOUT;                                       //TimeOut
            }
            ////LoggerManager.Debug("ID {0} - iExpectedLen = {1}", _device.sHeaderLog, iExpectedLen);
            if (!CheckCRC(tmpMessage))
            {
                LoggerManager.Info("ID {0} - CRC failed in MODBUS/RTU frame", CommunicationDevice.sHeaderLog);
                return -(int)MODBUS_Error_Code.CHECK_FAIL;                                      //CRC sbagliato
            }
            message = new byte[iExpectedLen];
            Buffer.BlockCopy(tmpMessage, 0, message, 0, iExpectedLen);
            return message.Length;
        }

        private bool CheckCRC(byte[] packet)
        {
            int size = packet.Length;
            int iLRCcalculated = CRC16_MODBUS_l.Crc.Calculate(packet, 0, size - 2);
            int iLRCreceived = packet[size - 2] + (packet[size - 1] << 8);
            //LoggerManager.Debug("iLRCcalculated = {0}, iLRCreceived = {1}", iLRCcalculated, iLRCreceived);
            return (iLRCcalculated == iLRCreceived);
        }
    }
}
