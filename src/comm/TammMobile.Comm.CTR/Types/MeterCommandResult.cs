using System;

namespace TammMobile.Comm.Ctr.Types
{
    public class MeterCommandResult
    {
        public Guid Ticket { get; set; }
        public StatoComando Esito { get; set; }
    }
}
