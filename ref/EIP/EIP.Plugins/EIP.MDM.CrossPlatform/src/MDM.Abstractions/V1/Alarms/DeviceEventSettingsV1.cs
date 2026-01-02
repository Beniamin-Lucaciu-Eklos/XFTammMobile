using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class DeviceEventSettingsV1
    {
        public DeviceEventSettingsV1(MdmAlarmCategory category, List<MdmServiceKind> service)
        {
            Category = category;
            Service = service;         
        }

        public MdmAlarmCategory Category { get; set; }
        public List<MdmServiceKind> Service{ get; set; }
}
}
