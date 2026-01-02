using PersistentStore;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public abstract class CoapProtocol : BaseProtocol, IInitialMessage
    {
        public byte[] Datagram { get; private set; }

        public void SetTestDatagram(string datagram)
        {
            Datagram = StringByteHelper.StringToByteArray(datagram);
        }

        public CoapProtocol(IBaseDevice device) : base(device)
        {
            protoc = Protocolli.CCMBUS;
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            identifData = new IdentifyData(PersistentStoreGlobals.UNKNOWN_IDENTIFIER);
            //Non posso prevedere la lunghezza del pacchetto
            int nRxBytes = _device.Receive(out byte[] buffer, 1000);
            Datagram = buffer.Take(nRxBytes).ToArray();
            traficMeter.Rx.Increment(Datagram.Length);
            if (nRxBytes > 0)
            {
                identifData.idtlt = GetCustomIdentifier().GetIdentificationPacket(Datagram).AsIDTLT;
                if (!string.IsNullOrEmpty(identifData.idtlt))
                {
                    identifData.cost = GetCostForIdentificationData();
                    return MeterCommunicationResult.OK_OK;
                }
            }
            return MeterCommunicationResult.KO_UnknownDevice;
        }

        protected abstract PacketIdentifier GetCustomIdentifier();
        protected virtual Costruttore? GetCostForIdentificationData()
        {
            return null;
        }

        public override void EndSession(bool waitForAnswer)
        {
            LoggerManager.Debug("end session");
        }
    }
}
