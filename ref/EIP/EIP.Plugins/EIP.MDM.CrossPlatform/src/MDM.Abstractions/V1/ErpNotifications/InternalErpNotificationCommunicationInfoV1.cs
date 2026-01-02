using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    [ExcludeFromCodeCoverage]
    public class InternalErpNotificationCommunicationInfoV1
    {
        public string RequestSent { get; set; }

        public InternalErpNotificationCommunicationOutcomeV1 CommunicationOutcome { get; set; }
    }
}
