using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    #region Strutture dati per la gestione della rete

    /// <summary>
    /// I pochi essenziali elementi per caratterizzare un GW per le politiche di arruolamento
    /// </summary>
    public class Concentratore
    {
        public readonly string cID;
        public int GdM_Capacity { get; set; }
        //public DateTime LastConnectionToSAC;        //TODO Utile per svalutare un gw se non si fa vedere molto spesso
        public List<INetworkDetections> DetectionList { get; set; }

        public Concentratore(string ID, int Capacity)
        {
            cID = ID;
            GdM_Capacity = Capacity;
            DetectionList = new List<INetworkDetections>();
        }
        public override string ToString()
        {
            return cID;
        }
    }

    public class ChangeDecision
    {
        public string cId { get; set; }
        public MacAddress mId { get; set; }
        public char Tip { get; set; } //§§Convertire in enumerato? X, E, V?????
        public Guid Tckt { get; set; }
    }

    #endregion

    public static class AnagraficaMeter
    {
        static readonly Dictionary<byte[], MacAddress> Albo;
        static readonly object sync;
        static AnagraficaMeter()
        {
            Albo = new Dictionary<byte[], MacAddress>(new MAC_Comparer());
            //Albo = new Dictionary<byte[], MacAddress>();
            sync = new object();
        }
        public static MacAddress GetOrAdd(byte[] meterMAC)
        {
            lock (sync)
            {
                MacAddress tmp;
                if (!Albo.TryGetValue(meterMAC, out tmp))
                {
                    tmp = new MacAddress(meterMAC);
                    Albo.Add(meterMAC, tmp);
                }
                return tmp;
            }
        }
        public static MacAddress GetOrAdd(string meterLDN)
        {
            MacAddress meterMAC = new MacAddress(meterLDN);
            lock (sync)
            {
                MacAddress tmp;
                if (!Albo.TryGetValue(meterMAC.Indirizzo, out tmp))
                {
                    tmp = meterMAC;
                    Albo.Add(meterMAC.Indirizzo, tmp);
                }
                return tmp;
            }
        }

        public static bool TryGet(string meterLDN, out MacAddress result)
        {
            MacAddress meterMAC = new MacAddress(meterLDN);
            lock (sync)
            {
                return Albo.TryGetValue(meterMAC.Indirizzo, out result);
            }
        }


        class MAC_Comparer : IEqualityComparer<byte[]>
        {
            public bool Equals(byte[] a, byte[] b)
            {
                // If both are null, or both are same instance, return true.
                if (System.Object.ReferenceEquals(a, b))
                    return true;

                // If one is null return false.
                if (((object)a == null) || ((object)b == null))
                    return false;

                // Return true if the fields match:
                return Enumerable.SequenceEqual(a, b);
            }
            public int GetHashCode(byte[] a)
            {
                if (a == null || a.Length == 0)
                    return 0;
                int hash = 0;
                foreach (byte item in a)
                {
                    hash = (hash << 3) | (hash >> (29)) ^ item;
                }
                return hash;
            }
        }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class Trafic
    {
        public int RxPackets { get; set; }
        public int TxPackets { get; set; }
        public int RxBytes { get; set; }
        public int TxBytes { get; set; }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class GatewayInfo
    {
        public string VersioneFirmware { get; set; }
        public TimeSpan? ResidualBatteryLifeA { get; set; }
        public TimeSpan? ResidualBatteryLifeB { get; set; }
    }

    #region Nuove strutture per 169 e NB-IoT
    [KnownType(typeof(PushMessageNoResult))]
    [KnownType(typeof(CommandResponseMessage))]
    [KnownType(typeof(ResponseDirect))]
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [ProtoInclude(100, typeof(CommandResponseMessage))]
    [ProtoInclude(200, typeof(ResponseDirect))]
    [ProtoInclude(300, typeof(PushMessageNoResult))]
    public class PushMessage
    {
        public byte[] Payload { get; set; }
        public DateTime UtcTimestamp { get; set; }
        public string IDTLT { get; set; }        //Sender
        public string Collector { get; set; }    //Receiver
        public RadioInfo Info169 { get; set; }      //Popolato solo se da rete 169MHz
        public IPNetworkInfo InfoIP { get; set; }   //Popolato solo se da rete IP
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class RadioInfo
    {
        public byte RSSI { get; set; }
        public byte Status { get; set; }        //-- formattato come descritto nel punto 5.10     della UNI CEI EN 13757-3:2013
        public UInt16 ConfWord { get; set; }    //-- formattato come descritto nel punto 5.12.6.2 della UNI CEI EN 13757-3:2013
    }

    //Non sono sicuro possa essere utile, mi pare legato solo alla possibilità di inviare risposte ma forse qui è fuori luogo
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class IPNetworkInfo
    {
        [ProtoIgnore]
        public System.Net.IPEndPoint SenderIP { get; set; }
        [ProtoIgnore]
        public System.Net.IPEndPoint ReceiverIP { get; set; }

        public override string ToString()
        {
            return $"Sender: {SenderIP} - Receiver: {ReceiverIP}";
        }

        #region Protobuffer serialization
        [ProtoMember(1)]
        private byte[] SenderIPShim
        {
            get { return SerialTo(SenderIP); }
            set { SenderIP = SerialFrom(value); }
        }
        [ProtoMember(2)]
        private byte[] ReceiverIPShim
        {
            get { return SerialTo(ReceiverIP); }
            set { ReceiverIP = SerialFrom(value); }
        }
        private static byte[] SerialTo(System.Net.IPEndPoint x)
        {
            return (x == null) ? null : BitConverter.GetBytes(x.Port).Concat(x.Address.GetAddressBytes()).ToArray();
        }
        private static System.Net.IPEndPoint SerialFrom(byte[] x)
        {
            try
            {
                if (x == null) { return null; }
                else
                {
                    int port = BitConverter.ToInt32(x, 0);
                    System.Net.IPAddress result = new System.Net.IPAddress(x.Skip(4).ToArray());
                    return new System.Net.IPEndPoint(result, port);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
        #endregion
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class CommandResponseMessage : PushMessage
    {
        public Guid Tkt { get; set; }
        public Int32 FC { get; set; }
        public StatoComando ResponseStatus { get; set; }
        public TipoComando Tipo { get; set; }
        public string CMDK { get; set; }
        public string ARGS { get; set; }
        public bool LastOfTkt { get; set; }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class ResponseDirect : PushMessage
    {
        public byte[] AddInfo;
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class PushMessageNoResult : PushMessage
    {   //Classe che nel ReceivingService NON genererà comandi in base ai dati estratti (set clock, richiesta eventi ecc)
        //public bool AddInfo;
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class NetworkCommunication
    {
        //IDTLT del dispositivo che ha inserito il Timestamp nella DataPush (dovrebbe essere il GW per i 169, il NMRT per gli NB-IoT)
        public List<PushMessage> InfoData { get; set; }
        public NetworkCommunication()
        {
            InfoData = new List<PushMessage>();
            Esito = MeterCommunicationResult.OK_OK;
        }
        public NetworkCommunication(IEnumerable<PushMessage> infoData)
        {
            InfoData = new List<PushMessage>(infoData); //è una nuova lista che contiene gli stessi elementi dell'originale
            Esito = MeterCommunicationResult.OK_OK;
        }
        public MeterCommunicationResult Esito { get; set; }
        public int TxedBytes { get; set; }
        public int TxedPackets { get; set; }

        [ProtoIgnore]
        public string IdReceiver
        {
            get
            {
                string result = InfoData.First().Collector;
                if (InfoData.All(t => t.Collector == result))
                    return result;
                return "MIXED";
            }
        }
        [ProtoIgnore]
        public string IDTLT { get { return InfoData.First().IDTLT; } }
        [ProtoIgnore]
        public int Count
        {
            get
            {
                return InfoData.Count;
            }
        }
        [ProtoIgnore]
        public DateTime CommunicationBeginUtc { get { return InfoData.Min(t => t.UtcTimestamp); } }
        [ProtoIgnore]
        public DateTime CommunicationEndUtc { get { return InfoData.Max(t => t.UtcTimestamp); } }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class DiscoCommunicationsReport
    {
        public string DiscoService { get; set; }
        public NetworkCommunication[] Communications { get; set; }
    }
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class NetworkCommunicationsReport
    {
        public string Sender { get; set; }
        public DateTime UtcTimestamp { get; set; }
        public DiscoCommunicationsReport[] DiscoResults { get; set; }
        [ProtoIgnore]
        public string IdReceiver
        {
            get
            {
                string result = DiscoResults.First().Communications.First().IdReceiver;
                if (DiscoResults.All(t => t.Communications.All(k => k.IdReceiver == result)))
                    return result;
                return "MIXED";
            }
        }
        [ProtoIgnore]
        public string DeviceId
        {
            get
            {
                //Le communications sono ragguppate per DISCO quindi ...
                if (DiscoResults.Length == 1)
                {
                    string result = DiscoResults[0].Communications[0].IDTLT;
                    if (DiscoResults[0].Communications.All(t => t.IDTLT == result))
                        return result;
                }
                return "MIXED";
            }
        }
        [ProtoIgnore]
        public string Id
        {
            get
            {
                string result = DeviceId;
                if (DeviceId == "MIXED")
                    result = IdReceiver;
                return result;
            }
        }
        [ProtoIgnore]
        public int PushCount
        {
            get
            {
                return DiscoResults.Sum(t => t.Communications.Sum(k => k.InfoData.Count));
            }
        }
        [ProtoIgnore]
        public string DiscoList
        {
            get
            {
                //Le communications sono ragguppate per DISCO quindi ...
                return string.Join(",", DiscoResults.Select(t => t.DiscoService));
            }
        }
    }

    #endregion

    #region Vecchie strutture per interfaccia WCF SACServiceExternalNM

    [KnownType(typeof(NetworkResult_169))]
    public abstract class NetworkResult
    {
        public DateTime UtcTimestamp { get; set; }
        public string Id { get; set; }
        abstract public int Count();
        abstract public DateTime TimestampBegin();
        abstract public DateTime TimestampEnd();
    }
    public class NetworkResult_169 : NetworkResult
    {
        //Id contiene il Gateway ID
        //Timestamp contiene l'orario di fine comunicazione
        public List<PushData> InfoData { get; set; }
        public NetworkResult_169()
        {
            InfoData = new List<PushData>();
        }
        public override int Count()
        {
            return InfoData.Count;
        }
        public override DateTime TimestampBegin()
        {
            return InfoData.Min(t => t.UtcTimestamp);
        }
        public override DateTime TimestampEnd()
        {
            return InfoData.Max(t => t.UtcTimestamp);
        }
    }

    [KnownType(typeof(CommandResponse))]
    public class PushData
    {
        public DateTime UtcTimestamp { get; set; }
        public byte[] Payload { get; set; }
        public datalink_frame_information Info { get; set; }
        public byte RSSI { get; set; }
        public MacAddress MACAddress { get; set; }
        public string Sender { get; set; }
    }

    public class CommandResponse : PushData
    {
        public Guid Tkt { get; set; }
        public Int32 FC { get; set; }
        public StatoComando ResponseStatus { get; set; }
        public TipoComando Tipo { get; set; }
        public string CMDK { get; set; }
        public string ARGS { get; set; }
        public bool LastCMDD { get; set; }
    }

    public class datalink_frame_information    //Struttura definita in UNI/TS
    {
        public byte Status { get; set; }         //-- formattato come descritto nel punto 5.10     della UNI CEI EN 13757-3:2013
        public UInt16 Conf_Word { get; set; }    //-- formattato come descritto nel punto 5.12.6.2 della UNI CEI EN 13757-3:2013
    }

    #endregion

    #region Strutture per interfaccia WCF SACServiceExternalNM 2.0


    public class NetworkResult2
    {
        public DateTime UtcTimestamp { get; set; }
        public string Id { get; set; }

        public List<PushData2> InfoData { get; set; }

        public List<PushData2> BackupData { get; set; }

        public NetworkResult2()
        {
            InfoData = new List<PushData2>();
            BackupData = new List<PushData2>();
        }
        public int Count()
        {
            return InfoData.Count;
        }
        public DateTime TimestampBegin()
        {
            return InfoData.Min(t => t.UtcTimestamp);
        }
        public DateTime TimestampEnd()
        {
            return InfoData.Max(t => t.UtcTimestamp);
        }
    }

    [KnownType(typeof(CommandResponse2))]
    public class PushData2
    {
        public DateTime UtcTimestamp;
        public byte[] Payload;
        public datalink_frame_information Info;
        public byte RSSI;
        public byte[] SystemTitle;
    }

    public class CommandResponse2 : PushData2
    {
        public byte[] Sign;
        public Guid TKT;
        public StatoComando ResponseStatus;
        public bool LastCMDD;
    }

    [KnownType(typeof(AcceptanceCommandResult))]
    public class Acceptance
    {
        public AcceptanceResult Result; //Risultato della richiesta
        public string RejectionReason; //Descrizione del motivo del rifiuto
    }

    public class AcceptanceCommandResult : Acceptance
    {
        public Guid Ticket; //Id del comando
    }

    public enum AcceptanceResult
    {
        Ok, //La richiesta è stata presa in carico
        RejectedPermanent, //La richiesta è stata rifiutata
        RejectedTransient, //Richiesta rifiutata per motivi contingenti, può essere riproposta
    }

    #endregion

    #region NetworkMangerCarrier

    /// <summary>
    /// Classe per annotarre i risultati delle operazioni di Insert nelle tabelle coinvolte
    /// </summary>
    [DataContract]
    public class SendDataNMtoSACRes
    {
        [DataMemberAttribute]
        public bool updateNTR { get; set; }
        [DataMemberAttribute]
        public bool updateNTRH { get; set; }
        [DataMemberAttribute]
        public bool updateNTALG { get; set; }
        [DataMemberAttribute]
        public bool updateNTACM { get; set; }
        [DataMemberAttribute]
        public bool updateRDB { get; set; }
        [DataMemberAttribute]
        public bool updateEVE { get; set; }
        [DataMemberAttribute]
        public bool updateCMD { get; set; }
        [DataMemberAttribute]
        public bool updateCMDD { get; set; }

        public SendDataNMtoSACRes(bool _bool)
        {
            updateNTR = _bool;
            updateNTRH = _bool;
            updateNTALG = _bool;
            updateNTACM = _bool;
            updateRDB = _bool;
            updateEVE = _bool;
            updateCMD = _bool;
            updateCMDD = _bool;
        }

        public SendDataNMtoSACRes(bool _updateNTR, bool _updateNTRH, bool _updateNTALG, bool _updateNTACM, bool _updateRDB, bool _updateEVE, bool _updateCMD, bool _updateCMDD)
        {
            updateNTR = _updateNTR;
            updateNTRH = _updateNTRH;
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
