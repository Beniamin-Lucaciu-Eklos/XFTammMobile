using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebDailyDeviceCommunicationInfoV1 : WebDailyDeviceCommunicationReducedInfoV1
    {
        /// <summary>
        /// CompletedSuccessfullyCount
        /// </summary>
        [TrnMap(MdmProperty.CompletedSuccessfullyCount)]
        public uint CompletedSuccessfullyCount { get; set; }

        /// <summary>
        /// FailedCount
        /// </summary>
        [TrnMap(MdmProperty.FailedCount)]
        public uint? FailedCount { get; set; }

        /// <summary>
        /// ExpectedCommunicationsInfo
        /// </summary>
        [TrnMap(MdmProperty.ExpectedCommunicationsInfo)]
        public List<List<ExpectedDeviceCommunicationInfoV1>> ExpectedCommunicationsInfo { get; set; }
    }
}