using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public class CommandContentExt
    {
        public string CommandCode { get; set; }
        public ICommandContent CommandContent { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class StandAloneCommandRequestInfo
    {
        public string SupplyPointCode { get; set; }
        public string TargetExternalId { get; set; }
        public MdmServiceKind ServiceKind { get; set; }

        public CommandContentExt ContentExtended { get; set; }
    }
}
