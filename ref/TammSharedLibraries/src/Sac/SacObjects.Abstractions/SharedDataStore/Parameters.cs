using ProtoBuf;
using System;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [DataContract]
    [Serializable]
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class Parameters: ICodeve
    {
        public string IDTLT { get; set; }                       //Per ora serve solo perchè richiesta dall'interfaccia ICodeve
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
        public string VF { get; set; }                          // Versione del firmware
        [DataMember]
        public string DLWFST { get; set; }                      // Stato avanzamento (di un eventuale) download
        [DataMember]
        public DateTime DTUPD { get; set; }                     // Data Ultima Lettura Configurazione
        [DataMember]
        public DateTime DTUPP { get; set; }                     // Data Ultima Lettura Configurazione       
        [DataMember]
        public int? FCON { get; set; }
        [DataMember]
        public int? FCOFF { get; set; }
        [DataMember]
        public string AUX { get; set; }                        //Configurazione indirizzi locali
        [DataMember]
        public string TM1 { get; set; }
        [DataMember]
        public string TM2 { get; set; }
        [DataMember]
        public string TM3 { get; set; }
        [DataMember]
        public string TM4 { get; set; }
        [DataMember]
        public string TM5 { get; set; }
        [DataMember]
        public string TM6 { get; set; }
        [DataMember]
        public string TM7 { get; set; }
        [DataMember]
        public string CIA { get; set; }
        [DataMember]
        public string CAP { get; set; }
        [DataMember]
        public string DTSC { get; set; }
        [DataMember]
        public int THRES { get; set; }
        [DataMember]
        public string PPM { get; set; }
        [DataMember]
        public string PPPASS { get; set; }
        [DataMember]
        public string TELD { get; set; }
    }
}
