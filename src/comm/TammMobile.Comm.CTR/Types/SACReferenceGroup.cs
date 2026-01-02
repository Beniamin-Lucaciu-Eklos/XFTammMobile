using System.Collections.Generic;

namespace TammMobile.Comm.Ctr.Types
{
    public enum Tipo
    {
        Gprs,
        Sms,
        Gsm,
    }

    public class SACReferenceGroupEntry
    {
        public Tipo Tipo { get; set; }
        public string IPPT { get; set; }
        public string IP { get; set; }
        public string Porta { get; set; }
        public string NumTel { get; set; }
    }

    public class SACReferenceGroup
    {
        public List<SACReferenceGroupEntry> Entries = new List<SACReferenceGroupEntry>();
    }
}
