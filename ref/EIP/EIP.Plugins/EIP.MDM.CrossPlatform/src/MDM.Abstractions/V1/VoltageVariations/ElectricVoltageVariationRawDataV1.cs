using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.VoltageVariations
{
    [ExcludeFromCodeCoverage]
    public class ElectricVoltageVariationRawDataV1
    {
        public string DeviceSerialNumber { get; set; }
        public string RemoteReadingId { get; set; }
        public string SupplyPointCode { get; set; }
        public MdmElectricPowerPhase Phase { get; set; }
        public DateTime? ReferenceDate { get; set; }
        public int? NumberOfVoltageVariationsWithinTheLimit { get; set; }
        public int? NumberOfVoltageVariationsOutOfTheLimit { get; set; }
        public int? MaxVoltage { get; set; }
        public int? MinVoltage { get; set; }
        public int? CurrentVoltage { get; set; }
    }
}
