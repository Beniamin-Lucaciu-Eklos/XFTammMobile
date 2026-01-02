using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    [ExcludeFromCodeCoverage]
    public class DeviceEventAlarmSettingsV1: AlarmSettingsBaseInfoV1
    {
        [TrnMap(MdmProperty.Category)]
        public MdmAlarmCategory? Category { get; set; }

        [TrnMap(MdmProperty.Events)]
        public List<MdmDeviceEvent> Events  { get; set; }
    }    
}