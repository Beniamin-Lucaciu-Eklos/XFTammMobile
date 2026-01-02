using System.Runtime.Serialization;

namespace SharedDataStore.Configurations
{
    [DataContract]
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    public class WaterMeterConfiguration : DeviceConfiguration, IFrameCounters
    {
        public WaterMeterConfiguration() { }

        [DataMember]
        public int? FCON { get; set; }
        [DataMember]
        public int? FCOF { get; set; }
    }
}
