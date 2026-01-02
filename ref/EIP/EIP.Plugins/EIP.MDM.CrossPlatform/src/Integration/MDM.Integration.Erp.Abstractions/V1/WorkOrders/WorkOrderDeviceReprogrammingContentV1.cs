using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public abstract class WorkOrderDeviceReprogrammingContentV1
    {
        public List<CommandContentV1> Commands { get; set; }
    }
}
