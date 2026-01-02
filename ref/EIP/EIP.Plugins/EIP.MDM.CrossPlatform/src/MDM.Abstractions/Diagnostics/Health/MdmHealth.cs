using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmHealth : ITrnHealth
    {
        IMdmHealthInfo HealthInfo { get; }

        new MdmHealthSettings Settings { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmHealth : TrnHealth, IMdmHealth
    {
        public MdmHealth(MdmHealthSettings settings, IMdmHealthInfo healthInfo)
            : base(settings)
        {
            HealthInfo = TrnGuard.ThrowIfNull(healthInfo, nameof(healthInfo));
        }

        public IMdmHealthInfo HealthInfo { get; }

        public new MdmHealthSettings Settings => (MdmHealthSettings)base.Settings;

        public override string ToString()
        {
            return Settings.ToString();
        }
    }
}
