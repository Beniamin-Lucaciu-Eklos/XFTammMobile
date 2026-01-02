using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    [Serializable]
    public class OutboundCallEntry
    {
        public DateTime DataOra { get; set; }
        public TipoCall Tipo { get; set; }
    }
}
