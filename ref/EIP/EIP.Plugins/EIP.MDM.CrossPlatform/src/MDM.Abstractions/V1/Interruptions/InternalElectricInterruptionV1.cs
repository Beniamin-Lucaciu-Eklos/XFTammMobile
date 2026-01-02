using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    [ExcludeFromCodeCoverage]
    public class InternalElectricInterruptionV1
    {
        public ElectricInterruptionRawDataV1 RawData { get; set; }
        public DateTime ReceivingDate { get; set; }
        public string CommandId { get; set; }
        public string SupplyPointId { get; set; }
        public string DeviceId { get; set; }
        public string CompanyId { get; set; }
        public string Id { get; set; }
    }
}
