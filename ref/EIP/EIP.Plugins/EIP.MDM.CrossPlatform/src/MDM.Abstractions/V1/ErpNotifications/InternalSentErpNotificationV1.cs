using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    [ExcludeFromCodeCoverage]
    public class InternalSentErpNotificationV1
    {
        public string Id { get; set; }
        public DateTime? SendDate { get; set; }
        public string OutcomeReceived { get; set; }
    }
}