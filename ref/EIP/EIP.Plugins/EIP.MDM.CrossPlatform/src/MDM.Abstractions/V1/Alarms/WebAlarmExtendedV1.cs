using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebAlarmExtendedV1 : WebAlarmV1
    {
        /// <summary>
        /// Alarm status changes
        /// </summary>
        [TrnMap(MdmProperty.StatusChanges)]
        public List<WebAlarmStatusInfoV1> StatusChanges { get; set; }
        
        /// <summary>
        /// Detected occurrences of the alarm
        /// </summary>
        [TrnMap(MdmProperty.Occurrences)]
        public List<WebAlarmOccurrenceInfoV1> Occurrences { get; set; }
    }
}