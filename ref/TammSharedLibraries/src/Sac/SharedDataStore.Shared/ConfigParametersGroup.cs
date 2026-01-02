namespace SharedDataStore
{
    [ProtoBuf.ProtoContract(ImplicitFields = ProtoBuf.ImplicitFields.AllPublic)]
    public class ConfigParametersGroup
    {
        public double? Imp_Vm { get; set; } //PesoImpulsi_Vm
        public double? Imp_Vbs { get; set; } //PesoImpulsi_Vbs

        //Pressioni di riferimento
        public double? Pb { get; set; } //PresRifConvVol
        //public double? PresRifPCS { get; set; }
        //public double? PresRifMassVol { get; set; }
        public double? Pris { get; set; } //PresRifRiserva
        //public double? PresRifPreset { get; set; }
        
        //Temperature di riferimento
        public double? Tb { get; set; } //TempRifConvVol
        //public double? TempRifPCS { get; set; }
        //public double? TempCombPCS { get; set; }
        //public double? TempRifMassVol { get; set; }
        public double? Tris { get; set; } //TempRifRiserva
        //public double? TempRifPreset { get; set; }
    }
}
