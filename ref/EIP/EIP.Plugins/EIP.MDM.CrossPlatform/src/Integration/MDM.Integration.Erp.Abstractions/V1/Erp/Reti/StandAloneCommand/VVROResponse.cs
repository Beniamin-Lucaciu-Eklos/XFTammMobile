using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand
{
    public class VVROResponse
    {
        public string SupplyPointCode { get; set; }

        public List<VVROItem> Items { get; set; }
    }
}
