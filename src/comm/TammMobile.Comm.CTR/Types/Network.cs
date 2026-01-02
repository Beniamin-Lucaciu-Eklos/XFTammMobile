using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Types
{
    #region Strutture dati per la gestione della rete


    public class MacAddress
    {
        public MacAddress()
        {
            Indirizzo = null;
        }
        public MacAddress(byte[] array)
        {
            Indirizzo = new byte[array.Length];
            Array.Copy(array, Indirizzo, array.Length);
        }
        public MacAddress(string LDN)
        {
            Indirizzo = ConvertLDN2MAC(LDN);
        }
        ////Non usato
        //public MacAddress(string hex)
        //{
        //    //!!!!!! NOTA: COPIATO DA StringByteHelper per evitare riferimento circolare!!!!!!!
        //    int NumberChars = hex.Length;
        //    byte[] bytes = new byte[NumberChars / 2];
        //    for (int i = 0; i < NumberChars; i += 2)
        //        bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
        //    Indirizzo = new byte[bytes.Length];
        //    Array.Copy(bytes, Indirizzo, bytes.Length);
        //}
        public byte[] Indirizzo { get; set; }

        public string AsLDN
        {
            get { return ConvertToLDN(this); }
            private set { }                         //Questa set dovrebbe eservire per protobuf
        }

        public override string ToString()
        {
            StringBuilder hex = new StringBuilder(Indirizzo.Count() * 2);
            foreach (byte b in Indirizzo)
                hex.AppendFormat("{0:X2}", b);
            return hex.ToString();
        }

        public override int GetHashCode()
        {
            int hash = 0;
            foreach (byte item in Indirizzo)
            {
                hash ^= item.GetHashCode();
            }
            return hash;
        }

        public override bool Equals(object other)
        {
            return this == (other as MacAddress);
        }

        public static bool operator ==(MacAddress a, MacAddress b)
        {
            // If both are null, or both are same instance, return true.
            if (System.Object.ReferenceEquals(a, b))
                return true;

            // If one is null, but not both, return false.
            if (((object)a == null) || ((object)b == null))
                return false;

            // Return true if the fields match:
            return Enumerable.SequenceEqual(a.Indirizzo, b.Indirizzo);
        }

        public static bool operator !=(MacAddress a, MacAddress b)
        {
            return !(a == b);
        }

        public static string ConvertToLDN(MacAddress SysT)
        {
            char[] LDN = new char[16];
            int mid = (SysT.Indirizzo[1] << 8) | (SysT.Indirizzo[0]);
            LDN[0] = (char)(((mid >> 10) & 0x1F) + 64);
            LDN[1] = (char)(((mid >> 5) & 0x1F) + 64);
            LDN[2] = (char)((mid & 0x1F) + 64);
            LDN[3] = 'R';
            LDN[4] = (char)((SysT.Indirizzo[7] >> 4) + 48);
            LDN[5] = (char)((SysT.Indirizzo[7] & 0xF) + 48);
            LDN[6] = (char)((SysT.Indirizzo[6] >> 4) + 48);
            LDN[7] = (char)((SysT.Indirizzo[6] & 0xF) + 48);
            LDN[8] = (char)((SysT.Indirizzo[5] >> 4) + 48);
            LDN[9] = (char)((SysT.Indirizzo[5] & 0xF) + 48);
            LDN[10] = (char)((SysT.Indirizzo[4] >> 4) + 48);
            LDN[11] = (char)((SysT.Indirizzo[4] & 0xF) + 48);
            LDN[12] = (char)((SysT.Indirizzo[3] >> 4) + 48);
            LDN[13] = (char)((SysT.Indirizzo[3] & 0xF) + 48);
            LDN[14] = (char)((SysT.Indirizzo[2] >> 4) + 48);
            LDN[15] = (char)((SysT.Indirizzo[2] & 0xF) + 48);
            return new String(LDN);

        }
        private static byte[] ConvertLDN2MAC(string LDN)
        {
            if (LDN == null || LDN.Length != 16)
                return null;
            byte[] __s = Encoding.ASCII.GetBytes(LDN);
            byte[] __d = new byte[8];
            UInt16 __mid = (UInt16)(((((__s[0] - 64) << 5) | (__s[1] - 64)) << 5) | (__s[2] - 64));
            __d[0] = (byte)(__mid);
            __d[1] = (byte)(__mid >> 8);
            __d[2] = (byte)(((__s[14] - 48) << 4) | (__s[15] - 48));
            __d[3] = (byte)(((__s[12] - 48) << 4) | (__s[13] - 48));
            __d[4] = (byte)(((__s[10] - 48) << 4) | (__s[11] - 48));
            __d[5] = (byte)(((__s[8] - 48) << 4) | (__s[9] - 48));
            __d[6] = (byte)(((__s[6] - 48) << 4) | (__s[7] - 48));
            __d[7] = (byte)(((__s[4] - 48) << 4) | (__s[5] - 48));
            return __d;
        }
        //public static MacAddress ConvertFromLDN(string LDN)
        //{
        //    if (LDN == null || LDN.Length != 16)
        //        return new MacAddress();
        //    byte[] __s = Encoding.ASCII.GetBytes(LDN);
        //    byte[] __d = new byte[8];
        //    UInt16 __mid = (UInt16)(((((__s[0]-64)<<5)|(__s[1]-64))<<5)|(__s[2]-64));
        //        __d[0] = (byte) (__mid);
        //        __d[1] = (byte) (__mid>>8);
        //        __d[2] = (byte)(((__s[14] - 48) << 4) | (__s[15] - 48));
        //        __d[3] = (byte)(((__s[12] - 48) << 4) | (__s[13] - 48));
        //        __d[4] = (byte)(((__s[10] - 48) << 4) | (__s[11] - 48));
        //        __d[5] = (byte)(((__s[8] - 48) << 4) | (__s[9] - 48));
        //        __d[6] = (byte)(((__s[6] - 48) << 4) | (__s[7] - 48));
        //        __d[7] = (byte)(((__s[4] - 48) << 4) | (__s[5] - 48));
        //    return new MacAddress(__d);
        //}
    }


    /// <summary>
    /// I pochi essenziali elementi per caratterizzare un GW per le politiche di arruolamento
    /// </summary>
    public class Concentratore
    {
        public string cID;
        public int GdM_Capacity;
        public DateTime LastConnectionToSAC;
        public List<MacAddress> Arruolamenti;
        public Dictionary<MacAddress, SignalQuality> DetectionList = new Dictionary<MacAddress, SignalQuality>();
        public Concentratore(string ID, int Capacity)
        {
            cID = ID;
            GdM_Capacity = Capacity;
            Arruolamenti = new List<MacAddress>();
        }
    }

    /// <summary>
    /// Classe di aiuto per la valutazione della qualità del segnale tenendo presenti vari fattori.
    /// (10/04/2014) si basa sul livello medio di RSSI e sul numero di giorni trscorsi dall'ultimo contatto
    /// (24/10/2014) il valore lineare viene trasformato in una esponenziale per rendere più simili due valori altri rispetto a due alori bassi
    /// </summary>
    public class SignalQuality
    {
        public double Rssi;
        public DateTime LastContact;
        /// <summary>
        /// Degradazione della qualità del segnale con il passare dei giorni
        /// Perdita del 25% ogni giorno oltre il primo
        /// </summary>
        /// <param name="timestamp">Data alla quale calcolare il livello di segnale</param>
        /// <returns></returns>
        public double QualityAt(DateTime timestamp)
        {
            double attenuazione = 1;
            for (int i = 0; i < (timestamp - LastContact).Days; i++)
                attenuazione *= 0.75;
            //return attenuazione * ExpTransform(Rssi);
            return attenuazione * Rssi;
        }
        //La seguente trasformazione serve per dare più peso ai valori bassi ed a rendere più simili i valori alti 
        /*
         * 0.000    00.0000000 %
         * 0.125    27.0184885 %
         * 0.250    47.5480991 %
         * 0.375    63.1472229 %
         * 0.500    75.0000004 %
         * 0.625    84.0061649 %
         * 0.750    90.8449367 %
         * 0.875    96.0490758 %
         * 1.000   100.0000000 %
         */
        const double KAPP = 2.197225;
        const double NORM = 0.888889; //  1 - Math.Exp(-KAPP);
        public double ExpTransform(double RSSI)
        {
            return (1 - Math.Exp(-RSSI * KAPP)) / NORM;
        }
    }


    //public class NetworkRilevations
    //{




    //}
    //public class NetworkDetections: NetworkRilevations
    //{
    //    public char FSA;                //flag stato associazione (V = Visibile, A = Arruolato)
    //    public DateTime LastUpdate;     //data lettura da NM (network manager)
    //    public DateTime FirstDetection; //data primo rilevamento
    //    public UInt32 RSSICnt;          //count RSSI
    //    public double RSSIMax;          //valore massimo
    //    public double RSSIMin;          //valore minimo
    //    public int STATW;               //Status Word
    //    public int CFGW;                //Configuration Word
    //    public int RFOF;                //RF Offset (in ppm)
    //    public int DES;                 //Detected Entry Status
    //}

    //public static class Helper
    //{
    //    public static string ByteArrayToHexStringConverter(byte[] mID)
    //    {
    //        StringBuilder hex = new StringBuilder(mID.Count() * 2);
    //        foreach (byte b in mID)
    //            hex.AppendFormat("{0:X2}", b);
    //        return hex.ToString();
    //    }
    //}

    public class StatusCommand
    {

        public string CNCID { get; set; }

        public string IDTLT
        {
            get { return MacAddress.ConvertToLDN(mID); }
            //set { mID = MacAddress.ConvertFromLDN(value); }
            set { mID = new MacAddress(value); }
        }
        public MacAddress mID { get; set; }


        public DateTime DTC { get; set; }

        public FSAType FSA { get; set; }           //flag stato associazione (V = Visibile, A = Arruolato, B = Blacklisted)

        public StatoComando FST
        {
            get { return (Success ? StatoComando.Ok : StatoComando.Ko); }
            set { Success = (value == StatoComando.Ok ? true : false); }
        }
        public bool Success { get; set; }


        public bool SENT { get; set; }
    }

    //public class NetworkDetections: NetworkRilevations
    //{
    //    public char FSA;                //flag stato associazione (V = Visibile, A = Arruolato)
    //    public DateTime LastUpdate;     //data lettura da NM (network manager)
    //    public DateTime FirstDetection; //data primo rilevamento
    //    public UInt32 RSSICnt;          //count RSSI
    //    public double RSSIMax;          //valore massimo
    //    public double RSSIMin;          //valore minimo
    //    public int STATW;               //Status Word
    //    public int CFGW;                //Configuration Word
    //    public int RFOF;                //RF Offset (in ppm)
    //    public int DES;                 //Detected Entry Status
    //}
    //public class AssociationCommand
    //{
    //    public string gwID;
    //    public byte[] MACAddr;
    //    public DateTime Timestamp;
    //    public char Status;         //V = Visibile, A = Arruolato, B = Blacklisted
    //    public bool Success;
    //}
    public class AlgorithmDecisions
    {


        public DateTime DTD { get; set; }


        public string IDTLT
        {
            get { return MacAddress.ConvertToLDN(mID); }
            //set { mID = MacAddress.ConvertFromLDN(value); }
            set { mID = new MacAddress(value); }
        }
        public MacAddress mID { get; set; }


        //////////public string IDTLT
        //////////{
        //////////    get
        //////////    {
        //////////        return MACAddr.ToString();
        //////////        //StringBuilder hex = new StringBuilder(MACAddr.Count() * 2);
        //////////        //foreach (byte b in MACAddr)
        //////////        //    hex.AppendFormat("{0:X2}", b);
        //////////        //return hex.ToString();
        //////////    }
        //////////    set
        //////////    {
        //////////        int NumberChars = value.Length;
        //////////        byte[] tmpMACAddr = new byte[NumberChars / 2];
        //////////        for (int i = 0; i < NumberChars; i += 2)
        //////////            tmpMACAddr[i / 2] = Convert.ToByte(value.Substring(i, 2), 16);
        //////////        MACAddr = new MacAddress(tmpMACAddr);
        //////////    }
        //////////}

        //////////public MacAddress MACAddr;
        ////////////{
        ////////////    get
        ////////////    {                
        ////////////        int NumberChars = MACADDR.Length;
        ////////////        byte[] bytes = new byte[NumberChars / 2];
        ////////////        for (int i = 0; i < NumberChars; i += 2)
        ////////////            bytes[i / 2] = Convert.ToByte(MACADDR.Substring(i, 2), 16);
        ////////////        return bytes;
        ////////////    }
        ////////////    set
        ////////////    {
        ////////////        StringBuilder hex = new StringBuilder(value.Count() * 2);
        ////////////        foreach (byte b in value)
        ////////////            hex.AppendFormat("{0:X2}", b);
        ////////////        MACADDR = hex.ToString();
        ////////////    }
        ////////////}

        public string CNCIDO { get; set; }

        public string CNCIDN { get; set; }

        public string NTCO { get; set; }

        public string NTCN { get; set; }


        public bool SENT { get; set; }


        public string TKT
        {
            get { return Tckt.ToString(); }
            set
            {
                if (value != null && value != string.Empty)
                    Tckt = new Guid(value);
                else
                    Tckt = Guid.Empty;
            }
        }
        public Guid Tckt;
    }

    public class ChangeDecision
    {
        public string cId;
        public MacAddress mId;
        public char Tip; //§§Convertire in enumerato? X, E, V?????
        public Guid Tckt;
    }

    public class NetworkForcing
    {

        public string TKT { get; set; }

        public string CNCID { get; set; }

        public NTForcingType TYP { get; set; }


        public DateTime DTS { get; set; }


        public DateTime DTE { get; set; }

        public string IDTLT { get; set; }
        public MacAddress mID
        {
            //get { return MacAddress.ConvertFromLDN(IDTLT); }
            get { return new MacAddress(IDTLT); }
            //set { mID = MacAddress.ConvertToLDN(value); }
        }


        public bool VAL { get; set; }

        public string NTE { get; set; }

        public string UPS { get; set; }


        public DateTime? UPD { get; set; }

        public string UAS { get; set; }


        public DateTime? UAD { get; set; }
    }

    #endregion


    public class GdMReports
    {
        public string GW { get; set; }
        public List<PushData> PushedDataQueue { get; set; }
        public List<CommandResponse> CommandsResponses { get; set; }
        public GdMReports()
        {
            PushedDataQueue = new List<PushData>();
            CommandsResponses = new List<CommandResponse>();
        }
    }


    public class CommunicationInfo
    {
        public DateTime DataInizio { get; set; }
        public DateTime DataFine { get; set; }
        public CommunicationResult Esito { get; set; }
    }


    public class NetworkResult
    {
        public string CODUTE { get; set; }
        //public CommunicationInfo Comunicazione { get; set; }
        public DateTime DataInizioComunicazione { get; set; }
        public DateTime DataFineComunicazione { get; set; }
        public CommunicationResult EsitoComunicazione { get; set; }

        public GatewayInfo Info { get; set; }
        public Trafic TraficInfo { get; set; }
        public List<MeterEvent> Eventi { get; set; }
        public List<MeterCommandResult> EsitoComandi { get; set; }
        public List<NetworkDetections> Avvistamenti { get; set; }

        public List<PushData> PushedDataQueue;
        public List<CommandResponse> CommandsResponses;
        public GdMReports GetGdMInfoReports()
        {
            GdMReports result = new GdMReports();
            result.CommandsResponses = this.CommandsResponses; //new List<CommandResponse>(this.CommandsResponses);
            result.PushedDataQueue = this.PushedDataQueue; // new List<PushData>(this.PushedDataQueue);
            result.GW = this.CODUTE;
            return result;
        }

        public NetworkResult()
        {
            //Comunicazione = new CommunicationInfo();
            Info = new GatewayInfo();
            TraficInfo = new Trafic();
            Eventi = new List<MeterEvent>();
            EsitoComandi = new List<MeterCommandResult>();
            PushedDataQueue = new List<PushData>();
            CommandsResponses = new List<CommandResponse>();
            //GdMInfoReports = new GdMReports();
        }
    }




    public class NetworkRilevations
    {
        public string cID { get; set; } 	        //concentratore ID           [Column("CNCID")]

        public string IDTLT
        {
            get { return MacAddress.ConvertToLDN(mID); }
            //set { mID = MacAddress.ConvertFromLDN(value); }
            set { mID = new MacAddress(value); }
        }

        public MacAddress mID { get; set; }
        public double RSSIAVG { get; set; }
        public DateTime LastDetection { get; set; } //data ultimo aggiornamento  [Column("DTUA")]

        #region Metodi per le comparazioni: due rilevazioni sono uguali se sono uguali il Concentratore e il GdM coinvolti e d è uguale la data

        public override int GetHashCode()
        {
            int hash = mID.GetHashCode();
            if (!string.IsNullOrEmpty(cID))
                hash ^= cID.GetHashCode();
            hash ^= LastDetection.GetHashCode();
            return hash;
        }

        public override bool Equals(object other)
        {
            return this == (other as NetworkRilevations);
        }

        public static bool operator ==(NetworkRilevations a, NetworkRilevations b)
        {
            // If both are null, or both are same instance, return true.
            if (System.Object.ReferenceEquals(a, b))
                return true;

            // If one is null, but not both, return false.
            if (((object)a == null) || ((object)b == null))
                return false;
            //if (object.ReferenceEquals(a, null) ||
            //    object.ReferenceEquals(b, null))
            //    return false;

            // Return true if the fields match:
            return a.mID == b.mID && a.cID == b.cID && a.LastDetection == b.LastDetection;
        }

        public static bool operator !=(NetworkRilevations a, NetworkRilevations b)
        {
            return !(a == b);
        }

        #endregion
    }

    public class NetworkDetections : NetworkRilevations
    {

        public FSAType FSA { get; set; }           //flag stato associazione (V = Visibile, A = Arruolato, B = Blacklisted)

        public FSAType FSAC { get; set; }          //flag stato associazione (V = Visibile, A = Arruolato, B = Blacklisted)

        public string TKT
        {
            get { return Tckt.ToString(); }
            set
            {
                if (value != null && value != string.Empty) // utile per debug
                    Tckt = new Guid(value);
                else
                    Tckt = Guid.Empty;
            }
        }
        public Guid Tckt;


        public DateTime LastUpdate { get; set; }   //data lettura da NM (network manager)


        public DateTime FirstDetection { get; set; } //data primo rilevamento

        public UInt32 RSSICNT { get; set; }         //count RSSI

        public double RSSIMAX { get; set; }          //valore massimo

        public double RSSIMIN { get; set; }         //valore minimo

        public int STATW { get; set; }              //Status Word

        public int CFGW { get; set; }               //Configuration Word

        public int RFOF { get; set; }               //RF Offset (in ppm)

        public int DES { get; set; }                //Detected Entry Status


        public bool SENT { get; set; }
    }


    public class Trafic
    {
        public int RxPackets;
        public int TxPackets;
        public int RxBytes;
        public int TxBytes;
    }


    public class GatewayInfo
    {
        public string VersioneFirmware { get; set; }
        public TimeSpan? ResidualBatteryLifeA { get; set; }
        public TimeSpan? ResidualBatteryLifeB { get; set; }
    }




    public class PushData
    {
        public DateTime Timestamp;
        public byte[] Payload;
        public datalink_frame_information Info;
        public byte RSSI;
        public MacAddress MACAddress;
    }


    public class CommandResponse : PushData
    {
        public UInt32 Id;
        //public byte ResponseStatus;
        public StatoComando ResponseStatus;
        //public DateTime Timestamp;
        //public byte[] Payload;
        //public datalink_frame_information Info;
        //public byte RSSI;
        //public byte[] MACAddress;
    }

    //Struttura definite in UNI/TS

    public class datalink_frame_information
    {
        public byte Status;         //-- formattato come descritto nel punto 5.10     della UNI CEI EN 13757-3:2013
        public UInt16 Conf_Word;    //-- formattato come descritto nel punto 5.12.6.2 della UNI CEI EN 13757-3:2013
    }

    #region NetworkMangerCarrier

    /// <summary>
    /// Classe per annotarre i risultati delle operazioni di Insert nelle tabelle coinvolte
    /// </summary>

    public class SendDataNMtoSACRes
    {

        public bool updateNTR { get; set; }

        public bool updateNTALG { get; set; }

        public bool updateNTACM { get; set; }

        public bool updateRDB { get; set; }

        public bool updateEVE { get; set; }

        public bool updateCMD { get; set; }

        public bool updateCMDD { get; set; }

        public SendDataNMtoSACRes(bool _bool)
        {
            updateNTR = _bool;
            updateNTALG = _bool;
            updateNTACM = _bool;
            updateRDB = _bool;
            updateEVE = _bool;
            updateCMD = _bool;
            updateCMDD = _bool;
        }

        public SendDataNMtoSACRes(bool _updateNTR, bool _updateNTALG, bool _updateNTACM, bool _updateRDB, bool _updateEVE, bool _updateCMD, bool _updateCMDD)
        {
            updateNTR = _updateNTR;
            updateNTALG = _updateNTALG;
            updateNTACM = _updateNTACM;
            updateRDB = _updateRDB;
            updateEVE = _updateEVE;
            updateCMD = _updateCMD;
            updateCMDD = _updateCMDD;
        }
    }


    #endregion

}
