using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class EventTriggerV1 : ITrnDto
    {
        public string Id { get; set; }
        public string SourceTable { get; set; }
        public string SourceId { get; set; }
        public string Type { get; set; }
        public DateTime TriggerDate { get; set; }
        public string Action { get; set; }
        public string AdditionalInfo { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(SourceTable), SourceTable)
                .Add(nameof(SourceId), SourceId)
                .Add(nameof(Type), Type)
                .Add(nameof(TriggerDate), TriggerDate)
                .Add(nameof(Action), Action)
                .Add(nameof(AdditionalInfo), AdditionalInfo);
        }
    }
}
