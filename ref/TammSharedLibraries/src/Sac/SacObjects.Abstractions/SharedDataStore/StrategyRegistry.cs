using ProtoBuf;
using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace SharedDataStore
{
    [DataContract]
    [Serializable]
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class StrategyRegistry : ICodeve
    {
        [DataMember]
        public string KPDR { get; set; }
        [DataMember]
        public string USERCODE { get; set; }
        [DataMember]
        public string NFON { get; set; }                        // numero telefono FONIA del misuratore
        [DataMember]
        public string NDAT { get; set; }                        // numero telefono DATI del misuratore
        [DataMember]
        public Costruttore COST { get; set; }
        [DataMember]
        public int CAPACITY { get; set; }
        [DataMember]
        public DateTime DTI { get; set; }
        [DataMember]
        public string CODEVE1 { get; set; }                     /* Coda 1, può essere un ID o una Data nel caso DLMS */
        [DataMember]
        public string CODEVE2 { get; set; }                     /* Coda 2, può essere un ID o una Data nel caso DLMS */
        [DataMember]
        public string CODEVE3 { get; set; }                     /* Coda 3, può essere un ID o una Data nel caso DLMS */
        [DataMember]
        public string CODEVE4 { get; set; }                     /* Coda 4, può essere un ID o una Data nel caso DLMS */
        [DataMember]
        public string CODEVE5 { get; set; }                     /* Coda 5, può essere un ID o una Data nel caso DLMS */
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
        public string VF { get; set; }                          // Versione del firmware
        [DataMember]
        public string CAP { get; set; }                         // Classe apparato (A, B, AA1, AB1, etc.)
        [DataMember]
        public string DLWFST { get; set; }                      // Stato avanzamento (di un eventuale) download
        [DataMember]
        public DateTime DTUPD { get; set; }                     // Data Ultima Lettura Configurazione
        [DataMember]
        public int PUPD { get; set; }                           // Frequenza (in giorni) di aggiornamento della configurazione
        [DataMember]
        public DateTime DTUPP { get; set; }                     // Data Ultima Lettura Configurazione
        [DataMember]
        public int PUPP { get; set; }                           // Frequenza (in giorni) di aggiornamento della configurazione
        [DataMember]
        public string IDTLT { get; set; }                       // ID Telelettura
        [DataMember]
        public int PER { get; set; }                            // PERiodo per le chiamate periodiche (in secondi)
        [DataMember]
        public string IIP { get; set; }                         //IP Statico
        //Aggiunta del 22/10/13 per consentire l'accesso al cmapo ADDR ai FIO
        [DataMember]
        public string ADDR { get; set; }                        //Configurazione indirizzi locali
        [DataMember]
        public int OFGC { get; set; } //Ora Fine Giorno Convenzionale (service-dependent)

        [DataMember]
        public ProfileEntry Profiles { get; set; }
        [DataMember]
        public InboundCommunicationMode MCI { get; set; }
        [DataMember]
        public string NCLK { get; set; }

        public StrategyRegistry DeepCopy()
        {
            MemoryStream mem = new MemoryStream();
            DataContractSerializer ser = new DataContractSerializer(typeof(StrategyRegistry));
            ser.WriteObject(mem, this);
            mem.Flush();
            mem.Position = 0;
            XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(mem, new XmlDictionaryReaderQuotas());
            StrategyRegistry res = (StrategyRegistry)ser.ReadObject(reader, true);
            mem.Close();
            mem.Dispose();

            return res;
        }
    }

    public interface ICodeve
    {
        string IDTLT { get; set; }                       // ID Telelettura
        string CODEVE1 { get; set; }                     /* Coda 1, può essere un ID o una Data nel caso DLMS */
        string CODEVE2 { get; set; }                     /* Coda 2, può essere un ID o una Data nel caso DLMS */
        string CODEVE3 { get; set; }                     /* Coda 3, può essere un ID o una Data nel caso DLMS */
        string CODEVE4 { get; set; }                     /* Coda 4, può essere un ID o una Data nel caso DLMS */
        string CODEVE5 { get; set; }                     /* Coda 5, può essere un ID o una Data nel caso DLMS */
    }

    public class StrategyRegistryForEnroller //Usata dal NM potrebbe essere base di StrategyRegistry
    {
        public DateTime DTI { get; set; }
        public string DISCO { get; set; }
        public ServiceType? SERVIZIO { get; set; }
    }

    public class PrePaidRegistry
    {
        public string IDTLT { get; set; }
        public PrePaidInfo Info { get; set; }
    }

    public class PrePaidInfo
    {
        public DateTime? ExpirationDate { get; set; }
        public int? Threshold { get; set; }
        public string PIN { get; set; }
    }
}
