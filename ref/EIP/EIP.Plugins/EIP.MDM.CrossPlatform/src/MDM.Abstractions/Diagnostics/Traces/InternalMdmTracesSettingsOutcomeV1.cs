using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class InternalMdmTracesSettingsOutcomeV1 
    {
        public bool Outcome { get; set; }
        public bool OutcomeIsFalseForGenericError { get; set; }
        public bool OutcomeIsFalseForDeserializeError { get; set; }
        public MdmSettingV1 MdmSetting { get; set; }
        public MdmTracesSettings TracesSettings { get; set; }
    }
}
