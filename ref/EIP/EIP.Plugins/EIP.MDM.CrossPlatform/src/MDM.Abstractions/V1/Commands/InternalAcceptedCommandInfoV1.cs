using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalAcceptedCommandInfoV1
    {
        public string Hestkt { get; set; }
        public DateTime? Date { get; set; }
        public string ResponseRawContent { get; set; }
    }
}
