using ProtoBuf;
using System.Collections.Generic;

namespace SharedDataStore
{
    public enum Tipo
    {
        Gprs, 
        Sms,
        Gsm,
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class SACReferenceGroupEntry
    {
        public Tipo Tipo { get; set; }
        public string IPPT { get; set; }
        public string IP { get; set; }
        public string Porta { get; set; }
        public string NumTel { get; set; }

        public SACReferenceGroupEntry()
        {
            IPPT = string.Empty;
            IP = string.Empty;
            Porta = string.Empty;
            NumTel = string.Empty;
        }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class SACReferenceGroup
    {
        public List<SACReferenceGroupEntry> Entries = new List<SACReferenceGroupEntry>();
    }
}
