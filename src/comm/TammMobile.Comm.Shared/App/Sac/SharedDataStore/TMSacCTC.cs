using SharedDataStore;
using System;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacCTC : IGuided
{
    public TMSacCTC()
    {
        ID_CTC = Guid.NewGuid();
    }

    public Guid ID_CTC { get; private set; }

    Guid IGuided.Tkt { get { return ID_CTC; } }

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
