using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmHealthBuilder : TrnHealthBuilder<IMdmHealth, MdmHealthSettings, MdmHealthBuilder>
    {
        public MdmHealthBuilder(MdmHealthSettings settings)
            : base(settings)
        {
        }

        public override IMdmHealth Build(bool initializeKnownTasks)
        {
            MdmHealthInfo healthInfo = BuildHealthInfo(initializeKnownTasks);

            var sampleHealth = new MdmHealth(Settings, healthInfo);

            return sampleHealth;
        }

        protected MdmHealthInfo BuildHealthInfo(bool initializeKnownTasks)
        {
            var healthInfo = new MdmHealthInfo(Settings.ExecutionSettings, initializeKnownTasks, Settings.TaskDelayThresholdDeltaSec);

            return healthInfo;
        }
    }
}
