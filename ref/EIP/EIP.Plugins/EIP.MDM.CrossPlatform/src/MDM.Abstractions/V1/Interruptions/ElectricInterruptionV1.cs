using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ElectricInterruptionV1 : ITrnDto
    {
        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Device
        /// </summary>
        [TrnMap(MdmProperty.Device)]
        public DeviceMainInfoV1 Device { get; set; }

        /// <summary>
        /// SupplyPoint
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public SupplyPointMainInfoV1 SupplyPoint { get; set; }

        /// <summary>
        /// AcquisitionDate
        /// </summary>
        [TrnMap(MdmProperty.AcquisitionDate)]
        public DateTime? AcquisitionDate { get; set; }

        /// <summary>
        /// Kind
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<MdmElectricInterruptionKind> Kind { get; set; }

        /// <summary>
        /// Phase
        /// </summary>
        [TrnMap(MdmProperty.Phase)]
        public TrnEnum<MdmElectricPowerPhase> Phase { get; set; }

        /// <summary>
        /// StartDate
        /// </summary>
        [TrnMap(MdmProperty.StartDate)]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// DurationSecs
        /// </summary>
        [TrnMap(MdmProperty.DurationSecs)]
        public ulong DurationSecs { get; set; }

        /// <summary>
        /// Statistics
        /// </summary>
        [TrnMap(MdmProperty.Statistics)]
        public ElectricInterruptionStatisticsV1 Statistics { get; set; }
    }
}
