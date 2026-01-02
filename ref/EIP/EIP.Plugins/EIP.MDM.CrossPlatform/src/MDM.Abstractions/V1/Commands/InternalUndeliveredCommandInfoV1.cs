using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalUndeliveredCommandInfoV1 : ISentCommandMainInfoV1
    {
        public string Id { get; set; }
        public CommandFailureInfoV1 FailureInfo { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ResponseDate { get; set; }
        public CommandRequestContentV1 RequestContent { get; set; }
        public CommandAnswerContentV1 ResponseContent { get; set; }
    }
}
