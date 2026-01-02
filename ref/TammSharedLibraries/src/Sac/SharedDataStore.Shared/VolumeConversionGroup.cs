namespace SharedDataStore
{
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    public class VolumeConversionGroup
    {
        public double? Z_i { get; set; }
        public double? RELDENSITY { get; set; }
        public double? AIRDENSITY { get; set; }
        public double? GASDENSITY { get; set; }
        public double? H2C { get; set; }
        public double? COC { get; set; }
        public double? CH4C { get; set; }
        public double? N2C { get; set; }
        public double? CO2C { get; set; }
        public double? Zb_i { get; set; }
        public double? PCS { get; set; }
    }
}
