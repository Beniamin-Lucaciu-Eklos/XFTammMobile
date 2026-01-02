using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat
{
    [ExcludeFromCodeCoverage]
    public class EnelTwoBeatEnterMeterRequestContentV1
    {
        public string SupplyPointCode { get; set; }

        public bool? DisconnectableSupply { get; set; }

        public string DeviceSerialNumber { get; set; }

        public string DeviceId { get; set; }

        public string StatusWord { get; set; }

        public string ExtendedStatus { get; set; }

        public string HwVersion { get; set; }

        public string SwVersion { get; set; }

        public string FixedSwVersion { get; set; }

        public string CalendarCode { get; set; }

        public uint? ReadingDay { get; set; }

        public uint? ReadingMonth { get; set; }

        public uint? ReadingRecurrence { get; set; }
    }
}
