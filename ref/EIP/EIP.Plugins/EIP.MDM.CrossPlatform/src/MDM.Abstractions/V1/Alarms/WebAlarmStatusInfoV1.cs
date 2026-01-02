using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebAlarmStatusInfoV1 : ITrnDto
    {
        /// <summary>
        /// id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Timestamp
        /// </summary>
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmAlarmStatus> Status { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }
    }
}