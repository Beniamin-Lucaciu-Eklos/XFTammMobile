using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.VoltageVariations
{
    [ExcludeFromCodeCoverage]
    public class InternalElectricVoltageVariationEventV1
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
