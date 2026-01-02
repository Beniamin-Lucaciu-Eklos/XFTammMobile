using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Add device to hes", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AddDeviceToHesElectricCommandContentV1 : AddDeviceToHesCommandContentV1, IAddDeviceToHesElectricCommandContentV1
    {
        /// <summary>
        /// Device id
        /// </summary>
        public string DeviceId { get; set; }

        /// <summary>
        /// Tariff code
        /// </summary>
        public string TariffCode { get; set; }

        /// <summary>
        /// Device Status word
        /// </summary>
        public string StatusWord { get; set; }

        /// <summary>
        /// Device Extended Status word
        /// </summary>
        public string ExtendedStatusWord { get; set; }

        /// <summary>
        /// Device Extended Status word 2
        /// </summary>
        public string ExtendedStatusWord2 { get; set; }

        /// <summary>
        /// Device Extended Status word 3
        /// </summary>
        public string ExtendedStatusWord3 { get; set; }

        /// <summary>
        /// Device Hw version
        /// </summary>
        public string HwVersion { get; set; }

        /// <summary>
        /// Device Sw version
        /// </summary>
        public string SwVersion { get; set; }

        /// <summary>
        /// Device Sw version 2 
        /// </summary>
        public string SwVersion2 { get; set; }

        /// <summary>
        /// Device fixed Sw version
        /// </summary>
        public string FixedSwVersion { get; set; }        

        /// <summary>
        /// Sampling frequency of load profile expressed in minutes
        /// </summary>
        public uint? LoadProfileSamplingFrequency { get; set; }

        /// <summary>
        /// Calendar code
        /// </summary>
        public string CalendarCode { get; set; }

        /// <summary>
        /// Disconnectable supply (true= disconnectable if the requested power is higher than the available power)
        /// </summary>
        public bool? DisconnectableSupply { get; set; }

        /// <summary>
        /// Reading day
        /// </summary>
        public uint? ReadingDay { get; set; }

        /// <summary>
        /// Reading month
        /// </summary>
        public uint? ReadingMonth { get; set; }

        /// <summary>
        /// Reading recurrence
        /// </summary>
        public uint? ReadingRecurrence { get; set; }

        /// <summary>
        /// Requested bidirectional flag (true= bidirectional)
        /// </summary>
        public bool? BidirectionalSupply { get; set; }

        /// <summary>
        /// Geographical Area Code
        /// </summary>
        public string GeographicalAreaCode { get; set; }

        /// <summary>
        /// Execution date
        /// </summary>
        public DateTime? WorkForceExecutionTimestamp { get; set; }

        /// <summary>
        /// Company Code
        /// </summary>
        public string CompanyCode { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Network connection kind
        /// </summary>
        public MdmNetworkConnectionKind? NetworkConnectionKind { get ; set; }

        /// <summary>
        /// Network voltage kind
        /// </summary>
        public MdmNetworkVoltageKind? NetworkVoltageKind { get; set; }

        /// <summary>
        /// Technology code
        /// </summary>
        public string TechnologyCode { get; set; }
    }
}
