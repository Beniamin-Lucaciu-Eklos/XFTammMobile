using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Ctr.Types
{
    public class TerminaleExtraInfo : ExtraInfo
    {
        public int? shiftClock { get; set; }
        public GprsDce gprsDce { get; set; }
        public string NSA { get; set; }
        public string Matricola { get; set; }
        public string Classe { get; set; }
        public string disco { get; set; }
        public string PIN { get; set; }
        public string CCID { get; set; }
        public uint? NEM { get; set; }
        public ushort? DiagCorrente { get; set; }
        public ushort? DiagCorrentePrivata { get; set; }
        public List<MeterDiag> listDiagCorrente { get; set; }
        public InboundData inboundData { get; set; }
        public string MatricolaCont { get; internal set; }
        public string MatricolaCorr { get; internal set; }
        public string Calibro { get; internal set; }
    }
}
