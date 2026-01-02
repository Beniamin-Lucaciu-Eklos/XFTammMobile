using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public abstract class BaseProtocol : IBaseProtocol
    {
        public Protocolli protoc { get; protected set; }
        public StrategyMode cmod { get; set; }
        public bool bInitMsg => _device != null && _device.HasInitMessage();
        //Da verificare che identifData serva davvero (ad es. nella lookup)
        //protected IdentifyData identifData;
        public StrategyRegistryEnhanced anagrafica;
        public StrategyRegistryEnhanced Anagrafica { get => anagrafica; set => anagrafica = value; }

        protected BaseProtocol(IBaseDevice device)
        {
            _device = device;
            if (device != null)
            {   //Alla partenza del Receiving viene invocato con device null solo per testare le informazioni
                //in app.config e quindi non dovrebbe essere usato.
                ConnectionType = _device.ConnectionType;
            }
        }

        public ConnectionType ConnectionType { get; }

        public virtual bool AnagraficaDefault(out StrategyRegistryEnhanced anagrafica)
        {
            anagrafica = null;
            return false;
        }
        // inizializzato quando viene creato il protocollo per comunicare con un apparato,
        // utilizzato per creare una strategy result associata all'apparato anche se l'indentificazione non
        // e' stata possibile (identifData e anagrafica non valorizzate)
        public string IDTLT { get; set; }
        // Serve in caso di fallimento della comunicazione per sapere se terminare o passare in GSM
        public OutboundPolicyMode OutboundMode = OutboundPolicyMode.NoOutbound;

        public int MessageSentCounter { get { return traficMeter.Tx.iCnt; } }
        public int ByeSentCounter { get { return (int)traficMeter.Tx.lByteSize; } }
        public int MessageReceivedCounter { get { return traficMeter.Rx.iCnt; } }
        public int ByteReceivedCounter { get { return (int)traficMeter.Rx.lByteSize; } }

        public void IncrementMessageSentCounter(int nBytes)
        {
            traficMeter.Tx.Increment(nBytes);
        }

        public void IncrementMessageReceivedCounter(int nBytes)
        {
            traficMeter.Rx.Increment(nBytes);
        }

        public MeterCommunicationResult SecureIdentification(out IdentifyData identifData)
        {
            try
            {
                return Identification(out identifData);
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                //se il THREAD è stato interrotto significa che è in corso una chiusura del servizio
                //non serve lo stack dell'eccezione
                LoggerManager.Info($"ID {RemoteAddress} - {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {RemoteAddress} - Identification error: {ex.Message}", ex);
            }
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);
            return MeterCommunicationResult.KO_HostDisconnected;
        }

        // funzioni astratte per la richiesta di identificazione del Server e la chiusura sessione
        public abstract MeterCommunicationResult Identification(out IdentifyData identifData);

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
                return _device?.sHeaderLog;
            }
            set
            {
                if (_device != null)
                    _device.sHeaderLog = value;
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

        public void SetsHeaderLog(string idtlt)
        {
            _device.sHeaderLog = idtlt;
        }

        protected IBaseDevice _device;

        public void DisposeDevice()
        {
            try
            {
                _device?.CloseComm();
            }
            catch (Exception ex)
            {
                _ = ex;
            }
            finally
            {
                _device = null;
            }
        }

        public virtual void CloseCommunication()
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
                    return $"{iCnt} ({lByteSize} byte)";
                }
            }
            public IOMeter Tx = new IOMeter();
            public IOMeter Rx = new IOMeter();
        }
        public TraficMeter traficMeter = new TraficMeter();
    }
}
