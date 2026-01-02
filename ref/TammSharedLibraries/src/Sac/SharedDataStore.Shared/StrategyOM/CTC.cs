using ProtoBuf;
using System;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class CTC : IGuided
    {
        public CTC()
        {
            Tkt = Guid.NewGuid();
        }
        public Guid Tkt { get; private set; }
        public string KPDR { get; set; }
        public DateTime DTL { get; set; }
        public DateTime DTSC { get; set; }
        public OutType TYPC { get; set; }
        public LogMode TYPS { get; set; }
        public DateTime DTIC { get; set; }
        public DateTime DTFC { get; set; }
        public double PERC { get; set; }
        public string BFMT { get; set; }
        public byte[] DAT { get; set; }
        public string SENT { get; set; }
        public string IDTLT { get; set; }

        public override string ToString()
        {
            return $"KPDR: {KPDR} - DTL: {DTL} - DTSC: {DTSC} - TYPC: {TYPC} - TYPS: {TYPS} - DTIC: {DTIC}";
        }

    }
}
