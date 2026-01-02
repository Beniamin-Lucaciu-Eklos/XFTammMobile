using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IUpdateDeviceToHesElectricCommandContentV1 : IDeviceInfoCommandContentV1
    {
        string TariffCode { get; set; }

        string StatusWord { get; set; }

        string ExtendedStatusWord { get; set; }

        string ExtendedStatusWord2 { get; set; }

        string ExtendedStatusWord3 { get; set; }

        string HwVersion { get; set; }

        string SwVersion { get; set; }

        string FixedSwVersion { get; set; }

        uint? LoadProfileSamplingFrequency { get; set; }

        string CalendarCode { get; set; }

        bool? DisconnectableSupply { get; set; }

        uint? ReadingDay { get; set; }

        uint? ReadingMonth { get; set; }

        uint? ReadingRecurrence { get; set; }

        bool? BidirectionalSupply { get; set; }

        DateTime? WorkForceExecutionTimestamp { get; set; }

        string CompanyCode { get; set; }

        string TechnologyCode { get; set; }
    }
}
