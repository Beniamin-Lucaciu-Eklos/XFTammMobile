using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    [ExcludeFromCodeCoverage]
    public class InternalErpNotificationCommunicationOutcomeV1
    {
        public string Id { get; set; }
        public MdmErpNotificationCommunicationResult Result { get; set; }
        public string Details { get; set; }
    }
}