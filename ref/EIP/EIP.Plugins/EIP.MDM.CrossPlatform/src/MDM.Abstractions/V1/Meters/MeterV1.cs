using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MeterV1 : MeterReducedV1
    {
        /// <summary>
        /// Service (Gas, Water, etc.)
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public TrnEnum<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Size class
        /// </summary>
        [TrnMap(MdmProperty.SizeClass)]
        public TrnEnum<MdmExternalSizeClassKind> SizeClass { get; set; }

        ///// <summary>
        ///// Type of reading
        ///// </summary>
        //[TrnMap(MdmProperty.MeasurementConversion)]
        //public TrnEnum<MdmMeasurementConversionKind> MeasurementConversion { get; set; }

        /// <summary>
        /// Number of digits
        /// </summary>
        [TrnMap(MdmProperty.Digits)]
        public int? Digits { get; set; }

        /// <summary>
        /// Minimum size (E service= minimum power, G/H service= minimum flow rate)
        /// </summary>
        [TrnMap(MdmProperty.MinimumSize)]
        public double? MinimumSize { get; set; }

        /// <summary>
        /// Maximum size (E service= maximum power, G/H service= maximum flow rate)
        /// </summary>
        [TrnMap(MdmProperty.MaximumSize)]
        public double? MaximumSize { get; set; }

        /// <summary>
        /// Communication parameters with the meter
        /// </summary>
        [TrnMap(MdmProperty.CommunicationParameters)]
        public DeviceCommunicationParametersV1 CommunicationParameters { get; set; }

        /// <summary>
        /// Communication Mode GPRS, GSM e GPRSAsPrimaryAndGSMAsBackup
        /// </summary>
        [TrnMap(MdmProperty.CommunicationMode)]
        public TrnEnum<MdmCommunicationModeForElectricService> CommunicationMode { get; set; }

        /// <summary>
        /// Only for electric, meter category
        /// </summary>
        [TrnMap(MdmProperty.ElectricMeterCategory)]
        public TrnEnum<MdmMeterCategoryForElectricServiceKind> ElectricMeterCategory { get; set; }
        
    }
}
