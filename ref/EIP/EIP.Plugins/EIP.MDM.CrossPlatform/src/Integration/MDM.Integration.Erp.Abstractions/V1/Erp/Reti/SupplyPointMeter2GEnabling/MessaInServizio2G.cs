using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.SupplyPointMeter2GEnabling
{
    [ExcludeFromCodeCoverage]
    public class MessaInServizio2G
    {
        public string CODUTE { get; set; }
        public string CODMSE { get; set; }
        public DateTime? DataMessaInServizio2G { get; set; }
        public LetturaMessaInServizio2G LetturaMessaInServizio2G { get; set; }
        public LetturaMessaInServizio2G LetturaImmessoMessaInServizio2G { get; set; }
    }
}