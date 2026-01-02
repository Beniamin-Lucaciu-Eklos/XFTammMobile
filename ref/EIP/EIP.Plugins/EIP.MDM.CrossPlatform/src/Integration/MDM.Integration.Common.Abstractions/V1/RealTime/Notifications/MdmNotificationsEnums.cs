using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum TrnNotificationArea
    {
        [DBValue("C")]
        Credentials,

        [DBValue("E")]
        Export,

        [DBValue("I")]
        Import,
        [DBValue("P")]
        Processing,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum TrnNotificationDetail
    {
        [DBValue("X")]
        CredentialsExpired,

        [DBValue("S")]
        OperationCompletedWithSuccess,

        [DBValue("E")]
        OperationCompletedWithError,
    }
}
