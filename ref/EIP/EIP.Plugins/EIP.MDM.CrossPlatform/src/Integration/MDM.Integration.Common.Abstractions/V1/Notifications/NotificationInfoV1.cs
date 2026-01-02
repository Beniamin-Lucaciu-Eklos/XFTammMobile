using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Notifications
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class NotificationInfoV1 : ITrnDto
    {
        [TrnMap(nameof(PluginCode))]
        public string PluginCode { get; set; }
        [TrnMap(MdmProperty.Area)]
        public TrnEnum<TrnNotificationArea> Area { get; set; }
        [TrnMap(MdmProperty.Detail)]
        public TrnEnum<TrnNotificationDetail> Detail { get; set; }
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime Timestamp { get; set; }
        [TrnMap(MdmProperty.Message)]
        public string Message { get; set; }
        [TrnMap(MdmProperty.ResourceId)]
        public string ResourceId { get; set; }
        [TrnMap(nameof(ResourceUrl))]
        public string ResourceUrl { get; set; }
        [TrnMap(nameof(AttachmentUrl))]
        public string AttachmentUrl { get; set; }
     
    }
}