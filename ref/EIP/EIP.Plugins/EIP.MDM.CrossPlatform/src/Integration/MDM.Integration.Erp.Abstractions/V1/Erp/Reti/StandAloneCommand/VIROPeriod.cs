using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.StandAloneCommand
{
    [ExcludeFromCodeCoverage]
    public class VIROPeriod
    {
        public DateTime DataInizioInterruzione { get; set; }

        public DateTime DataFineInterruzione { get; set; }

        public VIROPhase Phase { get; set; }
    }
}
