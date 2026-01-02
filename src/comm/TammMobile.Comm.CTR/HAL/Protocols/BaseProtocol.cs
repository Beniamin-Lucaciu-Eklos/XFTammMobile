using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Devices;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.Protocols
{
    public abstract class BaseProtocol
    {
        public Protocolli protoc;
        public StrategyMode cmod;
        public bool bInitMsg { get { return _device == null ? false : _device.HasInitMessage(); } }
        protected const string UnknownIdentification = "Unknown";
        public IdentifyData identifData;
        public StrategyRegistry anagrafica;

        public int MessageSentCounter { get { return traficMeter.Tx.iCnt; } }
        public int ByeSentCounter { get { return (int)traficMeter.Tx.lByteSize; } }
        public int MessageReceivedCounter { get { return traficMeter.Rx.iCnt; } }
        public int ByteReceivedCounter { get { return (int)traficMeter.Rx.lByteSize; } }

        public void IncrementMessageSentCounter(int nBytes)
        {
            traficMeter.Tx.Increment(nBytes);
            //MessageSentCounter++;
        }

        public void IncrementMessageReceivedCounter(int nBytes)
        {
            traficMeter.Rx.Increment(nBytes);
            //MessageReceivedCounter++;
        }

        // funzioni astratte per la richiesta di identificazione del Server e la chiusura sessione
        //public abstract CommunicationResult Identification(out string sResult);
        public abstract CommunicationResult Identification(IdentifyData identifData);
        public abstract void EndSession(bool waitForAnswer);

        /// <summary>
        /// Metodo helper che ritorna una stringa contenente i byte dell'array
        /// passato come parametro formattati in esadecimale
        /// </summary>
        /// <param name="data">array di byte da formattare</param>
        /// <returns>risultato della formattazione</returns>
        public string HexFormat(byte[] data)
        {
            return LogHelper.HexFormat(data);
        }

        public string RemoteID
        {
            get
            {
                return (_device == null) ? null : _device.sHeaderLog;
            }
        }
        public string RemoteAddress //Utile pubblico per stampe da parte del SessionManager
        {
            get
            {
                return (_device == null) ? "unknown" : _device.RemoteAddress;
            }
        }

        public string LocalAddress //Utile pubblico per stampe da parte del SessionManager
        {
            get
            {
                return (_device == null) ? null : _device.LocalAddress;
            }
        }

        protected BaseDevice _device;
        public void CloseCommunication()
        {
            if (_device != null)
                _device.CloseComm();
        }

        public class TraficMeter
        {
            public class IOMeter
            {
                public int iCnt { get; protected set; }
                public long lByteSize { get; protected set; }
                public void Increment(int iSize)
                {
                    iCnt++;
                    lByteSize += iSize;
                }
                public void Increment(int n, int iSize)
                {
                    iCnt += n;
                    lByteSize += iSize;
                }
                public override string ToString()
                {
                    return string.Format("{0} ({1} byte)", iCnt, lByteSize);
                }
            }
            public IOMeter Tx = new IOMeter();
            public IOMeter Rx = new IOMeter();
        }
        public TraficMeter traficMeter = new TraficMeter();
    }
}
