using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class MarkForProcessingCommandV1Filters
    {
        public TrnStringArrayFilter Code { get; set; }
        public TrnEnumArrayFilter<MdmCommandStatus> Status { get; set; }
        public TrnEnumArrayFilter<MdmCommandSource> Source { get; set; }
    }
}
