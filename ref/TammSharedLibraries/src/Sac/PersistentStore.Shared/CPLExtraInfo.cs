using SharedDataStore;

namespace PersistentStore
{
    public class CPLExtraInfo : TerminaleExtraInfo
    {
        public ushort diagnosticaCorrente { get; set; }
        public byte valueOf81A0Object { get; set; }
        public byte[] valueOfTraceA_h { get; set; }
        public byte[] valueOfTraceA_g { get; set; }
    }
}
