using TammMobile.Comm.Shared.Types.Valve;

namespace TammMobile.Comm.Ctr.Types
{
    public class ParametriGestioneValvola
    {
        public int Tipo { get; set; }
        public int? GiorniNc { get; set; }
        public long? TentFr { get; set; }
        public short PercBatt { get; set; }
        public short TpsBatt { get; set; }
        public short T { get; set; }
        public short? Ql { get; set; }
        public int Tent { get; set; }
        public int TentPssw { get; set; }
        public ValveConfigurationPGV ValveConfigurationPGV { get; set; }
    }
}