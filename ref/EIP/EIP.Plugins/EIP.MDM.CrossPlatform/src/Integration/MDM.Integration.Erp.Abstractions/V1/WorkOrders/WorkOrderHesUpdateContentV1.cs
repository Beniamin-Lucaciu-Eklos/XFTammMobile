using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public abstract class WorkOrderHesUpdateContentV1
    {
        public CommandContentV1 Command { get; set; }
    }
}
