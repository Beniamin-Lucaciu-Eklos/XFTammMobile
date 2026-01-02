using System;

namespace TammMobile.Comm.Ctr.Types
{
    public class CallResult
    {
        public DateTime InizioUltimaSessione { get; set; }
        public DateTime FineUltimaSessione { get; set; }
        public bool InCorso { get; set; }
        public int Esito { get; set; }
    }
}
