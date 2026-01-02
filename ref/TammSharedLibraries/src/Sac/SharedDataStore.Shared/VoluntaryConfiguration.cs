namespace SharedDataStore
{
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    public class VoluntaryConfiguration
    {
        public int Profile { get; set; }
        public byte StructureToTransmit { get; set; }
        public string ObjectToTransmit { get; set; }
        public byte Period { get; set; } 
    }
}
