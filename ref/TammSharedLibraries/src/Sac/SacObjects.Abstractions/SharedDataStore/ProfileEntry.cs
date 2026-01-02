using System;
using System.Runtime.Serialization;
using ProtoBuf;

namespace SharedDataStore
{
    [DataContract]
    [Serializable]
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class ProfileEntry
    {
        [DataMember]
        public string KEY_INSTALLER { get; set; }
        [DataMember]
        public string KEY_NETWORK { get; set; }
        [DataMember]
        public string KEY_MANAGEMENT { get; set; }
        [DataMember]
        public string KEY_GARANTE { get; set; }
        [DataMember]
        public string KEY_BROADCAST { get; set; }
        [DataMember]
        public int USN0 { get; set; }
        [DataMember]
        public string PSW0 { get; set; }
        [DataMember]
        public int USN1 { get; set; }
        [DataMember]
        public string PSW1 { get; set; }
        //FC non più usati nel codice (sostituiti da Parameters.FCxx), da rimuovere qui e nel DB dopo le opportune verifiche
        [DataMember]
        public int? FCON { get; set; }
        [DataMember]
        public int? FCOFF { get; set; }

        public string PPPASS { get; set; }
    }
}
