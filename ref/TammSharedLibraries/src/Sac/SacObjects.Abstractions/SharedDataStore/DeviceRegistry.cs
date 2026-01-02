using ProtoBuf;
using System;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [DataContract]
    [Serializable]
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class DeviceRegistry
    {
        [DataMember]
        public string KPDR { get; set; }
        [DataMember]
        public string USERCODE { get; set; }
        [DataMember]
        public string NFON { get; set; }                        // numero telefono FONIA del misuratore
        [DataMember]
        public Costruttore COST { get; set; }
        [DataMember]
        public int CAPACITY { get; set; }
        [DataMember]
        public DateTime DTI { get; set; }
        [DataMember]
        public int CODSLA { get; set; }
        [DataMember]
        public int CODSLABK { get; set; }
        [DataMember]
        public Classe CLA { get; set; }
        [DataMember]
        public string DISCO { get; set; }
        [DataMember]
        public StrategyWindow WINDOW { get; set; }
        [DataMember]
        public OutboundPolicyMode OUTPOLICY { get; set; }
        [DataMember]
        public byte TMZ { get; set; }                           // offset da Greenwich, ignorando l'ora legale
        [DataMember]
        public DSTValue DST { get; set; }                       //DST         
        [DataMember]
        public int PUPD { get; set; }                           // Frequenza (in giorni) di aggiornamento della configurazione       
        [DataMember]
        public int PUPP { get; set; }                           // Frequenza (in giorni) di aggiornamento della configurazione
        [DataMember]
        public string IDTLT { get; set; }                       // ID Telelettura
        [DataMember]
        public int PER { get; set; }                            // PERiodo per le chiamate periodiche (in secondi)
        [DataMember]
        public string IIP { get; set; }                         //IP Statico
        [DataMember]
        public ProfileEntry Profile { get; set; }
        [DataMember]
        public InboundCommunicationMode MCI { get; set; }
        [DataMember]
        public string NCLK { get; set; }
        [DataMember]
        public int OFGC { get; set; } //Ora Fine Giorno Convenzionale (service-dependent)
        [DataMember]
        public ushort? PHYSICALADDRESS;  //Indirizzo fisico da usare per i GME in Multidrop
    }
}