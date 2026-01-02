using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class MarkStandAloneCommandV1Filters
    {
        public TrnStringArrayFilter Code { get; set; }
        public TrnEnumArrayFilter<MdmStandAloneCommandStatus> Status { get; set; }
    }
}
