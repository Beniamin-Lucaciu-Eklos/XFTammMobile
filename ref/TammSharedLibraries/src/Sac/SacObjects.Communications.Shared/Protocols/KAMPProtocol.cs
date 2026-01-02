using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class KAMPProtocol : CoapProtocol
    {
        public KAMPProtocol(IBaseDevice device) : base(device) { }

        protected override PacketIdentifier GetCustomIdentifier() => new PacketIdentifierKamstrupCoap();

        public bool SendResponse(byte[] buffer)
        {
            return SendRecv(buffer);
        }

        public bool SendRecv(byte[] buffer)
        {
            try
            {
                _device.Send(buffer);
                traficMeter.Tx.Increment(buffer.Length);
                return true; // Non mi aspetto nessuna risposta dal meter
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error when sending an Ack To Meter. {ex.Message}");
                return false;
            }
        }

    }
}
