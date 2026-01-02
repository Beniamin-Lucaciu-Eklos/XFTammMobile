using ProtoBuf;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class SIMDataGroup
    {
        public string APN { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string TelephoneNumber { get; set; }
        //Nel comando RILT la lettura del PIN è commentata. Qui lascio il campo per il terminale. 
        public string PIN { get; set; }

        /// <summary>
        /// Integrated Circuit Card Identifier (ICCID) for the SIM.
        /// </summary>
        public string ICCID { get; set; }
    }

    public enum ServRefType : byte
    {
        Nessuno = 0,
        PSTN = 1,
        GSM_SMS = 2,
        SMS_GSM_GPRS = 3,
        ADSL = 4,
        ISDN = 5,
        Ethernet = 6,
        RouterWireless = 7,
        RouterPLC = 8,
        Dedicata = 9,
        GPRS_TCPIP = 10,
        GSM_Dati = 11,
        SMS = 12,
        GPRS_TCPIPV6 = 13,
        SMS_GSM_GPRSIPV6 = 14,
        Riservato = 15
    }
}
