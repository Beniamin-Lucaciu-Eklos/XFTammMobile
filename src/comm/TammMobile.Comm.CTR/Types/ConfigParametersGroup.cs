namespace TammMobile.Comm.Ctr.Types
{
    public class ConfigParametersGroup
    {
        public double? Imp_Vm { get; set; } //PesoImpulsiVm
        public double? Imp_Vbs { get; set; } //PesoImpulsiVbs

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
