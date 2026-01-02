using PersistentStore;
using PersistentStore.FileStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    //Protocollo usato nella comunicazione con il NetworkManager Terranova
    public class TerranovaNetworkSocketProtocol : BaseProtocol
    {
        System.Net.Sockets.TcpClient tcpC;
        protected System.Net.Sockets.NetworkStream netStream;
        bool deleteTcpClient;

        /// <summary>
        /// Protocollo base che si occupa di spedire e ricevere pacchetti (di byte) con il dispositivo.
        /// </summary>
        /// <param name="bd">Device di comunicazione aperto in precedenza</param>
        /// <param name="connector">Parametri per la configurazione delle comunicazioni</param>
        public TerranovaNetworkSocketProtocol(ISocketDevice bd) : base(bd)                  //Usata dal SAC standard
        {
            if (bd == null) //Il protocollo può essere invocato senza Device per test: inutile instanziare il wrapper.
                return;
            tcpC = new System.Net.Sockets.TcpClient();
            tcpC.Client = bd.Sock;
            deleteTcpClient = true;
            netStream = tcpC.GetStream();
            protoc = Protocolli.TerranovaNetworkManager;
        }

        public TerranovaNetworkSocketProtocol(System.Net.Sockets.TcpClient bd)
            : base((bd == null) ? null : SacApplication.Current.CreateSocketDevice(bd.Client))  //Usata dal NMS
        {
            if (bd == null) //Il protocollo può essere invocato senza Device per test: inutile instanziare il wrapper.
                return;
            tcpC = bd;
            deleteTcpClient = false;
            netStream = tcpC.GetStream();
            protoc = Protocolli.TerranovaNetworkManager;
        }

        /// <summary>
        /// Terminazione della sessione e rilascio delle connessioni stabilite
        /// </summary>
        /// <param name="waitForAnswer">Richiesta di attesa che la disconnessione sia riconosciuta del device remoto</param>
        public override void EndSession(bool waitForAnswer)
        {
            if (waitForAnswer)
            {
                WaitBuffer(TimeSpan.FromSeconds(240)); //Ridotto da 400 a 240 il 08/03/2024
            }
            LoggerManager.Info($"ID {_device.sHeaderLog} - Closing TCP connection: {traficMeter.Tx} packet sent, {traficMeter.Rx} packet received");
            CloseCommunication();
            if (deleteTcpClient)
            {
                tcpC.Close();
                tcpC.Dispose();
                tcpC = null;
            }
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);
            SendByte('I');      //Richiesta dell'identificativo del NetworkManager (con la 'i' si richiede l'identificativo del Concentratore

            //Attenzione, è uno stream non posso essere sicuro di avere ricevuto tutto ma sono talmente pochi byte che ho fiducia non vengano spezzati
            byte[] byteResult = WaitBuffer(TimeSpan.FromSeconds(20));  //§DEBUG
            if (byteResult == null)
            {
                LoggerManager.Warn($"ID at {_device.RemoteAddress} - Device NOT identified for timeout");
                return MeterCommunicationResult.KO_HostNotResponding;
            }
            //Mi aspetto che l'identificativo del NM sia di soli caratteri alfanumerici e non più lunga di un IDTLT
            if (byteResult.Length > 80 || byteResult.Any(b => b < 32 || b > 127))
            {
                LoggerManager.Warn($"ID at {_device.RemoteAddress} - Detected invalid data during identification process");
                return MeterCommunicationResult.KO_MalformedPacket;
            }

            identifData.idtlt = Encoding.ASCII.GetString(byteResult, 0, byteResult.Length);

            base._device.sHeaderLog = identifData.idtlt;
            LoggerManager.Debug($"[ID {identifData.idtlt}] - Device at {_device.RemoteAddress} identified");
            return MeterCommunicationResult.OK_OK;
        }

        //public bool SendResult(GdMReports nr)
        //{
        //    //Occorre operare qui in caso sia richiesta Comression/Cifratura
        //    //Serializzazione su Memorystream, Compressione/cifratura, scrittura su Networkstream
        //    return (PersistentStore.FileStore.BinarySerialization.SerializeObject(nr, netStream));
        //}
        public bool SendGenericResult<T>(T nr) where T : class, new()
        {
            //Occorre operare qui in caso sia richiesta Comression/Cifratura
            //Serializzazione su Memorystream, Compressione/cifratura, scrittura su Networkstream
            return new StreamSerializationProtoBuffer().SerializeObject(netStream, nr);
        }

        public T GetGenericResult<T>(TimeSpan timeout) where T : class, new()
        {
            /* Per semplificare il codice è stato usato il Networkstream offerto dal TCPClient
             * Questo però comporta che il termine della connessione è determinato tramite eccezione, il che potrebbe ritardare troppo l'esecuzione del codice
             * In caso si potrebbe leggere direttamente il socket e riversare i dati su di un memorystream che poi sarà usato per la deserializzazione (e magari anche decifratura)
             * Leggendo da socket la chiusura da parte del remoto è semplicemente indicata dal ritorno della read senza avere letto nulla.  */
            netStream.ReadTimeout = (int)timeout.TotalMilliseconds;
            T result = default;
            try
            {
                StreamSerializationProtoBuffer ss = new StreamSerializationProtoBuffer();
                ss.DeserializeObject(netStream, out result);
                traficMeter.Rx.Increment(ss.LastReceivedSize);
                LoggerManager.Info($"ID {_device.sHeaderLog} - Received complete data ({ss.LastReceivedSize} bytes)");
            }
            catch (IOException ex)
            {
                LoggerManager.Info("Exception: " + ex.Message); //Perché questa gestione particolare?
            }
            catch (System.Threading.ThreadAbortException)
            {
                LoggerManager.Info("Thread aborted");
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex);
            }
            return result;
        }

        //const byte ACK = 0x06;
        //public void SendAck()
        //{
        //    //base._device.Send(new byte[] { ACK });
        //    SendData(new byte[] { ACK });
        //    LoggerManager.Debug("ACK!");
        //}
        //public bool WaitAck(TimeSpan timeout)
        //{
        //    //netStream.ReadTimeout = (int)timeout.TotalMilliseconds;
        //    //byte[] byteResult = new byte[1];
        //    //int size = netStream.Read(byteResult, 0, 1);
        //    //traficMeter.Rx.Increment(1);
        //    //return (size == 1 && byteResult[0] == ACK);
        //    return (WaitByte(timeout) == ACK);
        //}

        public void SendByte(char value)
        {
            SendData(new byte[] { (byte)value });
        }
        public void SendByte(byte value)
        {
            SendData(new byte[] { value });
        }
        public int WaitByte(TimeSpan timeout)
        {
            netStream.ReadTimeout = (int)timeout.TotalMilliseconds;
            byte[] byteResult = new byte[1];
            int size = netStream.Read(byteResult, 0, 1);
            if (size == 0)
            {
                LoggerManager.Info($"ID {_device.sHeaderLog} - Received nothing");
                return -1;
            }
            else
            {
                traficMeter.Rx.Increment(1);
                LoggerManager.Info($"ID {_device.sHeaderLog} - Received the byte: 0x{byteResult[0]:X2} ['{Encoding.ASCII.GetString(byteResult)}']");
                return byteResult[0];
            }
        }
        public void SendData(byte[] buffer)
        {
            netStream.Write(buffer, 0, buffer.Length);
            if (buffer.Length == 1 && char.IsLetterOrDigit((char)buffer[0]))
                LoggerManager.Info($"ID {_device.sHeaderLog} - Sent the byte: 0x{buffer[0]:X2} ['{(char)buffer[0]}']");
            else
                LoggerManager.Info($"ID {_device.sHeaderLog} - Sent the {buffer.Length} byte packet: {HexFormat(buffer)}");
            traficMeter.Tx.Increment(buffer.Length);
        }

        public byte[] WaitBuffer(TimeSpan timeout)
        {
            const int MAX_SIZE = 256;
            netStream.ReadTimeout = (int)timeout.TotalMilliseconds;
            byte[] byteResult = new byte[MAX_SIZE];
            int size = netStream.Read(byteResult, 0, MAX_SIZE);
            if (size == 0)
            {
                LoggerManager.Info($"ID {_device.sHeaderLog} - Received nothing");
                return null;
            }
            traficMeter.Rx.Increment(size);
            byte[] result = byteResult.Take(size).ToArray();
            LoggerManager.Info($"ID {_device.sHeaderLog} - Received the {size} byte chunk: {HexFormat(result)}");
            return result;
        }
    }
}
