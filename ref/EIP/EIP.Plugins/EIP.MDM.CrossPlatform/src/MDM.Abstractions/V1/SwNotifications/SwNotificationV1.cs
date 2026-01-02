using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwNotificationV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(MdmProperty.PluginCode)]
        public string PluginCode { get; set; }

        [TrnMap(MdmProperty.Timestamp)]
        public DateTime Timestamp { get; set; }

        [TrnMap(MdmProperty.Area)]
        public TrnEnum<TrnNotificationArea> Area { get; set; }

        [TrnMap(MdmProperty.Detail)]
        public TrnEnum<TrnNotificationDetail> Detail { get; set; }

        [TrnMap(MdmProperty.Message)]
        public string Message { get; set; }

        [TrnMap(MdmProperty.Read)]
        public bool? Read { get; set; }

        [TrnMap(MdmProperty.ResourceId)]
        public string ResourceId { get; set; }

        [TrnMap(MdmProperty.LinkedFile)]
        public TrnWebApiFileInfo LinkedFile { get; set; }

        public string ResourceRelativeUrl { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id);
        }
    }
}