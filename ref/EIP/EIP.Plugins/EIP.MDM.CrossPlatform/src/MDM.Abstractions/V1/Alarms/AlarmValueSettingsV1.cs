using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [ExcludeFromCodeCoverage]
    public class AlarmValueSettingsV1
    {
        public AlarmValueSettingsV1(IEnumerable<MdmAlarmCategory> categories, IEnumerable<MdmServiceKind> services)
        {
            Categories = categories != null ? categories.ToList() : new List<MdmAlarmCategory>();
            Services = services != null ? services.ToList() : new List<MdmServiceKind>();
        }

        public IReadOnlyList<MdmAlarmCategory> Categories { get; }

        public IReadOnlyList<MdmServiceKind> Services { get; }
    }
}
