using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalStandAloneCommandExtendedV1 : InternalStandAloneCommandV1, ITrnAcquireService<IInternalStandAloneCommandV1, InternalStandAloneCommandExtendedV1>
    {
        public CommandOutcomeDataV1 OutcomeData { get; set; }

        public virtual new InternalStandAloneCommandExtendedV1 Acquire(IInternalStandAloneCommandV1 other)
        {
            if (other != null && other != this)
            {
                base.Acquire(other);
            }

            return this;
        }
    }
}