using System.Diagnostics.CodeAnalysis;
using System.Net;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    [ExcludeFromCodeCoverage]
    public class InternalErpNotificationErrorV1
    {
        public HttpStatusCode HttpStatusCode { get; set; }
        public TrnDataOutcome<TrnErrorOutcome> ErrorOutcome { get; set; }
    }
}
