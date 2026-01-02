using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalRejectedCommandInfoV1
    {
        public string Hestkt { get; set; }
        public CommandFailureInfoV1 FailureInfo { get; set; }
        public DateTime? Date { get; set; }
        public string ResponseRawContent { get; set; }
    }
}
