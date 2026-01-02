using ProtoBuf;
using System;
using System.Runtime.Serialization;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    public class CathodicRecord : IGuided
    {
        public Guid ID { get; private set; }
        Guid IGuided.Tkt { get { return ID; } }
        public CathodicRecord()
        {
            ID = Guid.NewGuid();
        }

        public string IDTLT { get; set; }

        [DataMember]
        public DateTime DTV { get; set; }

        [DataMember]
        public DateTime DTLV { get; set; }

        [DataMember]
        public OutType? TYPV { get; set; }

        [DataMember]
        public double? VMED { get; set; }

        [DataMember]
        public double? VMIN { get; set; }

        [DataMember]
        public double? VMAX { get; set; }

        [DataMember]
        public double? VVAR { get; set; }

        [DataMember]
        public double? VNAL { get; set; }

        [DataMember]
        public double? VNAH { get; set; }

        [DataMember]
        public double? VTFL { get; set; }

        [DataMember]
        public double? VTFH { get; set; }

        [DataMember]
        public Int16? VTPMIN { get; set; }

        [DataMember]
        public Int16? VTPMAX { get; set; }

        public override string ToString()
        {
            return $"IDTLT: {IDTLT} - DTV: {DTV} - TYPV {TYPV}";
        }
    }
}
