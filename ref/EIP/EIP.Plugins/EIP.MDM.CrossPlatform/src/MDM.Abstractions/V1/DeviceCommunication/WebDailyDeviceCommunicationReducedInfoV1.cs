using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebDailyDeviceCommunicationReducedInfoV1 : ITrnDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(TrnProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Date
        /// </summary>
        [TrnMap(TrnProperty.Date)]
        public DateTime? Date { get; set; }

        /// <summary>
        /// IsDeviceInstalled
        /// </summary>
        [TrnMap(MdmProperty.IsDeviceInstalled)]
        public bool IsDeviceInstalled { get; set; }

        /// <summary>
        /// ExpectedCommunicationsCount
        /// </summary>
        [TrnMap(MdmProperty.ExpectedCommunicationsCount)]
        public uint ExpectedCommunicationsCount { get; set; }

        /// <summary>
        /// CommunicationsCount
        /// </summary>
        [TrnMap(MdmProperty.CommunicationsCount)]
        public uint? CommunicationsCount { get; set; }

        /// <summary>
        /// CommunicationsCount
        /// </summary>
        [TrnMap(MdmProperty.Outcome)]
        public TrnEnum<MdmDailyDeviceCommunicationOutcome> Outcome { get; set; }

        /// <summary>
        /// Status of supply activation (true for active supply)
        /// </summary>
        [TrnMap(MdmProperty.IsSupplyActive)]
        public bool IsSupplyActive { get; set; }
    }
}