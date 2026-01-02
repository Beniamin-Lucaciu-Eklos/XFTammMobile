using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class InternalMdmHealthSettings 
    {
        public MdmSettingV1 MdmSetting { get; set; }
        public MdmHealthSettings HealthSettings { get; set; }
    }
}
