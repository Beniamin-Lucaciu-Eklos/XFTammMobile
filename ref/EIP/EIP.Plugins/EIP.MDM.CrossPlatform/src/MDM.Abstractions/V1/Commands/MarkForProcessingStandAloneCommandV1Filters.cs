using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class MarkForProcessingStandAloneCommandV1Filters
    {
        public TrnStringArrayFilter Code { get; set; }
        public TrnEnumArrayFilter<MdmStandAloneCommandStatus> Status { get; set; }
        public TrnStringArrayFilter ErpCode { get; set; }
        public TrnEnumArrayFilter<MdmCommandErpCommunicationStatus> ErpCommunicationStatus { get; set; }
        public bool LoadHesCommandInfo { get; set; }
    }
}
