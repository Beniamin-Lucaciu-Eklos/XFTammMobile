using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveAlarmUpdateStatusRequestV1: ITrnDto
    {
        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public MdmAlarmStatus? Status { get; set; }

        /// <summary>
        /// Alarms
        /// </summary>
        [TrnMap(MdmProperty.Alarms)]
        public List<string> Alarms { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }
    }
}
