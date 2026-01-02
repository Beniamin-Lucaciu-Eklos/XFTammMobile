namespace TammMobile.Comm.Ctr.Types
{
    public class MeterConfiguration
    {
        public enum TExtension
        {
            Base,
            CTR,
            DLMS,
            FIOECU,
            GNMODBUS
        }

        public ushort? Indirizzo { get; set; }

        public byte? StatoDispositivo { get; set; }

        public StrategyWindow WakeUpConfiguration { get; set; }

        public SACReferenceGroup SacReferences { get; set; }

        public ServerReferenceGroup ServerReferences { get; set; }

        public VolumeConversionGroup VolumeConversion { get; set; }

        public ConfigParametersGroup ConfigParameters { get; set; } //Vedere se puo' essere generico o deve essere usato solo in caso CTR

        public ValveStatusGroup ValveStatus { get; set; }

        public int? OraInizioGiornoGas { get; set; }

        public bool? GestioneAutomaticaDST { get; set; }

        public string CODUTE { get; set; }
    }
}
