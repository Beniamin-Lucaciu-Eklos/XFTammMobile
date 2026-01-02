using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols.ModbusWrappers
{
    public class ModbusASCIIWrapper : ModbusWrapper
    {
        public ModbusASCIIWrapper(IBaseDevice Device, SACObjects.Communications.Protocols.BaseProtocol.TraficMeter traficMeter) : base(Device, traficMeter) { }
        public override int SendBytes(byte[] data)
        {
            List<byte> pacchetto = new List<byte>();
            pacchetto.Add(0x3A); //':'
            pacchetto.AddRange(Encoding.ASCII.GetBytes(StringByteHelper.ByteArrayToString(data)));

            byte byLRC = LrcHelper.CalcolaSUM(data);

            pacchetto.AddRange(Encoding.ASCII.GetBytes(byLRC.ToString("X2")));
            LoggerManager.Info("ID {0} - Sending ASCII frame {1}<CR><LF>", CommunicationDevice.sHeaderLog, Encoding.ASCII.GetString(pacchetto.ToArray()));
            pacchetto.Add(0x0D); // <CR>
            pacchetto.Add(0x0A); // <LF>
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
            return 0;
        }

        /// <summary>
        /// Ricezione pacchetto MODBUS
        /// </summary>
        /// <param name="message">Dati ricevuti (payload)</param>
        /// <param name="iExpectedLen">In realta questo parametro non viene usato. Il protocollo si affida ad altri meccanismi per ricavare pacchetti interi</param>
        /// <param name="iMillisecondsTimeOut">Tempo di attesa</param>
        /// <returns>Se positivo è il numero di caratteri di payload ricevuti, altrimenti un codice di errore -1: TimeOut, -2: bad format, -3: lrc failed, -4: generic</returns>
        public override int ReceiveBytes(out byte[] message, int iUnused, int iMillisecondsTimeOut)
        {
            message = null;
            try
            {
                byte[] tmpMessage;
                //Il protocollo ASCII prevede che ...
                //... la trama cominci con un carattere ':' quindi tutto quello che lo precede andrà scartato
                //... la trama termini con la coppia di caratteri <CR><LF> quindi andranno aspettati.
                //Dal momento che attendo una ed una sola risposta per ogni richiesta eventuali altri caratteri che 
                //seguano il <CR><LF> verranno scartati
                bool bResult = CommunicationDevice.Receive(out tmpMessage, (byte)':', (byte)'\n', iMillisecondsTimeOut);
                int iResult = tmpMessage.Length;
                if (iResult > 0)
                    traficMeter.Rx.Increment(tmpMessage.Length);
                if (!bResult)
                {
                    if (CommunicationDevice.ErrorCode == 10060)
                    {
                        //Timeout su socket
                        return -(int)MODBUS_Error_Code.TIMEOUT;
                    }
                    else
                    {
                        //LoggerManager.Warn("Exception while waiting for answer");
                        return -(int)MODBUS_Error_Code.GENERIC_ERROR;
                    }
                }
                if (iResult <= 3)    //Troppi pochi caratteri, lo considero un timeout
                {
                    //LoggerManager.Warn("Too few bytes for a MODBUS frame");
                    return -(int)MODBUS_Error_Code.WRONG_FORMAT;
                }

                if (tmpMessage[0] != ':' ||
                    tmpMessage[tmpMessage.Length - 2] != '\r' ||
                    tmpMessage[tmpMessage.Length - 1] != '\n')
                {
                    return -(int)MODBUS_Error_Code.WRONG_FORMAT;                                      //Formattazione errata
                }
                LoggerManager.Debug("ID {0} - Received {1} chars: {2}<CR><LF>", CommunicationDevice.sHeaderLog, iResult, Encoding.ASCII.GetString(tmpMessage, 0, tmpMessage.Length - 2));
                //Conversione
                string sRx = Encoding.ASCII.GetString(tmpMessage, 1, tmpMessage.Length - 3);    //esclusi  ':' e <CR>, <LF>
                byte[] byRx = StringByteHelper.StringToByteArray(sRx);
                //Verifica LRC
                byte byLRC = 0;
                foreach (byte b in byRx)
                    byLRC += b;
                if (byLRC != 0)
                {
                    LoggerManager.Info("ID {0} - LRC failed in MODBUS/ASCII frame", CommunicationDevice.sHeaderLog);
                    return -(int)MODBUS_Error_Code.CHECK_FAIL;                                      //LRC sbagliato
                }
                message = new byte[byRx.Length - 1]; //Esclusione del valore di controllo 'LRC'
                Buffer.BlockCopy(byRx, 0, message, 0, byRx.Length - 1);
                return message.Length;

            }
            catch (TimeoutException ex)
            {
                //Timeout sulla receive sulla seriale
                LoggerManager.Warn("ID {0} - Timeout exception: {1}", CommunicationDevice.sHeaderLog, ex.Message);
                return -(int)MODBUS_Error_Code.TIMEOUT_WHILE_RECEIVING_ON_SERIAL_PORT;
            }
            catch (Exception ex)    //È capitato di vedere arrivare risposte mal formattate (come se un modulo MODBUS si fosse intromesso in una comunicazione)
            {
                LoggerManager.Error("ID {0} - Exception receiving answer: {1}", ex, CommunicationDevice.sHeaderLog, ex.Message);
                return -(int)MODBUS_Error_Code.GENERIC_ERROR;
            }
        }
    }
}
