using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class InstallationContent
    {
        public bool? ExecutedActivation { get; set; }

        public string MeterCode { get; set; }

        public uint? PrimaryElementRatioTransformer { get; set; }

        public uint? SecondaryElementRatioTransformer { get; set; }

        public List<ExecutedReadingV1> Readings { get; set; }
    }
}
