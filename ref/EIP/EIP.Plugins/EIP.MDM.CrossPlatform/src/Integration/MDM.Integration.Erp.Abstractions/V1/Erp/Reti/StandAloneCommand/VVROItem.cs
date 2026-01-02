using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand
{
    public class VVROItem
    {
        public int? Ok { get; set; }

        public int? Ko { get; set; }

        public int? VMin { get; set; }

        public int? VMax { get; set; }

        public DateTime? DateRef { get; set; }

        public VIROPhase Phase { get; set; }
    }
}
