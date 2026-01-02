using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebDeviceCommunicationPeriodInfoV1 : ITrnDto
    {
        /// <summary>
        /// PeriodFrom
        /// </summary>
        [TrnMap(MdmProperty.PeriodFrom)]
        public DateTime? PeriodFrom { get; set; }

        /// <summary>
        /// PeriodTo
        /// </summary>
        [TrnMap(MdmProperty.PeriodTo)]
        public DateTime? PeriodTo { get; set; }

        /// <summary>
        /// Device
        /// </summary>
        [TrnMap(MdmProperty.Device)]
        public WebDeviceReducedV1 Device { get; set; }

        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// SupplyPoint
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public WebSupplyPointReducedV1 SupplyPoint { get; set; }

        /// <summary>
        /// DailyInformations
        /// </summary>
        [TrnMap(MdmProperty.DailyInformations)]
        public List<WebDailyDeviceCommunicationReducedInfoV1> DailyInformations { get; set; }

        /// <summary>
        /// Status of supply activation (true for active supply)
        /// </summary>
        [TrnMap(MdmProperty.IsSupplyActive)]
        public bool IsSupplyActive { get; set; }
    }
}