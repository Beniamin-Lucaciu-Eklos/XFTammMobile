using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualService.HealthItemVirtualService;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Entities
{
    public class CheckVirtualServiceRun
    {
        public string TaskName { get; set; }

        public bool Enabled { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public HealthItemStatus Status { get; set; } = HealthItemStatus.Disabled;
        public bool Completed { get; set; } = false;
    }
}
