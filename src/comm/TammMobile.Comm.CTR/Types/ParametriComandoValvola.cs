namespace TammMobile.Comm.Ctr.Types
{
    public class ParametriComandoValvola
    {
        public byte com { get; set; }
        public byte motivo { get; set; }

        public short mm_s { get; set; }
        public short hh_s { get; set; }
        public short GG_s { get; set; }
        public short MM_s { get; set; }
        public short AA_s { get; set; }

        public bool trySwitch { get; set; }
        public byte[] pssw { get; set; }
    }
}
