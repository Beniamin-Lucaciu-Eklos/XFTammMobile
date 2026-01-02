using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [ExcludeFromCodeCoverage]
    public class AlarmCategorySettingsV1
    {
        public AlarmCategorySettingsV1(IEnumerable<MdmAlarmSource> sources)
        {
            Sources = sources != null ? sources.ToList() : new List<MdmAlarmSource>();
        }

        public IReadOnlyList<MdmAlarmSource> Sources { get; }
    }
}
