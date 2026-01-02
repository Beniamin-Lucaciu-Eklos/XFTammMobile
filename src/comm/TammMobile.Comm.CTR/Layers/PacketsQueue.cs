using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using System.Collections.Generic;

namespace TammMobile.Comm.Ctr
{
    public class PacketsQueue : Queue<CtrPacket>
    {
        public new void Clear()
        {
            WasFilled = false;
            base.Clear();
        }

        public void EnqueueRange(IEnumerable<CtrPacket> items)
        {
            foreach (var item in items)
                Enqueue(item);
        }

        public new void Enqueue(CtrPacket item)
        {
            WasFilled = true;
            base.Enqueue(item);
        }

        public CtrPacket DequeueOrNull()
        {
            return Count > 0 ? Dequeue() : null;
        }

        public bool WasFilled { get; private set; }

        public bool Consumed { get { return WasFilled && Count == 0; } }
    }
}