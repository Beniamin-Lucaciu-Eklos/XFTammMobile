using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammNotificationInfoV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Notification)]
        public NotificationInfoV1 Notification { get; set; }

        [TrnMap(MdmProperty.ShowNotification)]
        public bool ShowNotification { get; set; }
    }
}