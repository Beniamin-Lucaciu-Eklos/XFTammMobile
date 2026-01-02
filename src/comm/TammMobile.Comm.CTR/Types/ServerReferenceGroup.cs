using System.Collections.Generic;

namespace TammMobile.Comm.Ctr.Types
{
    public enum ServRefType
    {
        Nessuno = 0,
        PSTN = 1,
        GsmSms = 2,
        SmsGsmGprs = 3,
        ADSL = 4,
        ISDN = 5,
        Ethernet = 6,
        RouterWireless = 7,
        RouterPLC = 8,
        Dedicata = 9,
        GprsTcpip = 10,
        GsmDati = 11,
        SMS = 12,
        GprsTcpIPV6 = 13,
        SmsGsmGprsIPV6 = 14,
        Riservato = 15
    }

    public class ServerReferenceGroupEntry
    {
        public ServRefType Tipo { get; set; }
        public string IP { get; set; }
        public string Porta { get; set; }
        public string NumTel { get; set; }
    }

    public class ServerReferenceGroup
    {
        public List<ServerReferenceGroupEntry> Entries = new List<ServerReferenceGroupEntry>();
    }
}
