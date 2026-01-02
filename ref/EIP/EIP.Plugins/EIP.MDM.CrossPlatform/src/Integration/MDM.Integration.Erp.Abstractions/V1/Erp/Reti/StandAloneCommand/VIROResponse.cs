using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand
{
    [ExcludeFromCodeCoverage]
    public class VIROResponse
    {
        public string SupplyPointCode { get; set; }

        public List<VIROPeriod> Periods { get; set; }
    }
}
