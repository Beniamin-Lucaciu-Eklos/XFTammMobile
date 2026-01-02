using PersistentStore;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Devices;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class AXAPProtocol : CoapProtocol
    {
        public AXAPProtocol(IBaseDevice device) : base(device) { }

        protected override PacketIdentifier GetCustomIdentifier() => new PacketIdentifierAxiomaCoap();

        protected override Costruttore? GetCostForIdentificationData() => Costruttore.AXIOMA_QALCOSONIC_NBIOT;
    }
}
