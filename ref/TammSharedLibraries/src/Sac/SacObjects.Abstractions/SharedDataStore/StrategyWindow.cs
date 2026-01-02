using System.Runtime.Serialization;
using ProtoBuf;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    public class StrategyWindow
    {
        [DataMember]
        public int TimeON { get; set; }
        [DataMember]
        public int TimeOFF { get; set; }
        [DataMember]
        public int HTimeON { get; set; }
        [DataMember]
        public int HTimeOFF { get; set; }
        [DataMember]
        public int DON { get; set; }
        [DataMember]
        public int DOFF { get; set; }
        [DataMember]
        public string ODAY { get; set; }
    }
}
