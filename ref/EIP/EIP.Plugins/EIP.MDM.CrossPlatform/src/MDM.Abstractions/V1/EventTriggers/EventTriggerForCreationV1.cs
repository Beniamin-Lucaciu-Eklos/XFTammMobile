using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class EventTriggerForCreationV1 : ITrnDto
    {
        public string SourceId { get; set; }
        public string Type { get; set; }
        public string Action { get; set; }
        public string AdditionalInfo { get; set; }
    }
}
