using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class VersionedLoadProfileInfoV1 : ITrnDto
    {
        /// <summary>
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Service (Gas, Water, etc.)
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public TrnEnum<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Version
        /// </summary>       
        [TrnMap(MdmProperty.Version)]
        public uint Version { get; set; }

        /// <summary>
        /// Resource id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Supply Point Code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Cabin Code
        /// </summary>
        [TrnMap(MdmProperty.CabinCode)]
        public string CabinCode { get; set; }

        /// <summary>
        /// Device Serial Number
        /// </summary>
        [TrnMap(MdmProperty.DeviceSerialNumber)]
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Physical Delivery Points Category
        /// </summary>       
        [TrnMap(MdmProperty.PhysicalDeliveryPointsCategory)]
        public TrnEnum<MdmPhysicalDeliveryPointsCategory> PhysicalDeliveryPointsCategory { get; set; }

        /// <summary>
        /// Protocol used by one Hes for the communication (manufacturer)
        /// </summary>
        [TrnMap(MdmProperty.HesProtocol)]
        public DeviceHesProtocolV1 HesProtocol { get; set; } = new DeviceHesProtocolV1();

        /// <summary>
        /// Reading Interval
        /// </summary>       
        [TrnMap(MdmProperty.ReadingInterval)]
        public TrnEnum<MdmReadingInterval> ReadingInterval { get; set; }

        /// <summary>
        /// Is supply active
        /// </summary>       
        [TrnMap(MdmProperty.IsSupplyActive)]
        public bool? IsSupplyActive { get; set; }

        /// <summary>
        /// Available power
        /// </summary>       
        [TrnMap(MdmProperty.AvailablePower)]
        public double? AvailablePower { get; set; }

        /// <summary>
        /// 2G programming date
        /// </summary>       
        [TrnMap(MdmProperty.Programming2GDate)]
        public DateTime? Programming2GDate { get; set; }

        /// <summary>
        /// 2G commissioning date
        /// </summary>       
        [TrnMap(MdmProperty.Commissioning2GDate)]
        public DateTime? Commissioning2GDate { get; set; }

        /// <summary>
        /// Granularity(Q = QuarterHourly, H = Hourly)
        /// </summary>
        [TrnMap(MdmProperty.Granularity)]
        public TrnEnum<MdmLoadProfileGranularity> Granularity { get; set; }

        /// <summary>
        /// Load profile, <see cref="MdmQuarterHourLoadProfileMeasureType"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.PhysicalQuantityCode)]
        public string PhysicalQuantityCode { get; set; }

        /// <summary>
        /// Load profile, localized description
        /// </summary>
        [TrnMap(MdmProperty.PhysicalQuantityDescription)]
        public string PhysicalQuantityDescription { get; set; }

        /// <summary>
        /// Unit Of Measurement
        /// </summary>
        [TrnMap(MdmProperty.UnitOfMeasurement)]
        public TrnEnum<MdmUnitOfMeasurement> UnitOfMeasurement { get; set; }

        /// <summary>
        /// Timestamp
        /// </summary>       
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// DaylightSaving 
        /// </summary>       
        [TrnMap(MdmProperty.DaylightSaving)]
        public TrnEnum<MdmDaylightSaving> DaylightSaving { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public double? Value { get; set; }

        /// <summary>
        /// Number of samples
        /// </summary>       
        [TrnMap(MdmProperty.NumberSamples)]
        public int? NumberSamples { get; set; }

        /// <summary>
        /// Progress Percentage 
        /// </summary>       
        [TrnMap(MdmProperty.ProgressPercentage)]
        public int? ProgressPercentage { get; set; }

        /// <summary>
        /// TAMM acquisition date
        /// </summary>       
        [TrnMap(MdmProperty.TAMMAcquisitionDate)]
        public DateTime? TAMMAcquisitionDate { get; set; }

        /// <summary>
        /// DC acquisition date
        /// </summary>       
        [TrnMap(MdmProperty.DCAcquisitionDate)]
        public DateTime? DCAcquisitionDate { get; set; }

        /// <summary>
        /// Prevalidation result
        /// </summary>       
        [TrnMap(MdmProperty.PrevalidationResult)]
        public TrnEnum<MdmLoadProfilePrevalidationResult> PrevalidationResult { get; set; }
    }
}
