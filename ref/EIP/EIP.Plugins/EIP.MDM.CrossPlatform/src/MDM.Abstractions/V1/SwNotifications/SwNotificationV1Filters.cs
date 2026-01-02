using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications
{
    /// <summary>
    /// Sw Notification
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwNotificationV1Filters : ITrnFilters
    {
        /// <summary>
        /// Sw notification id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Sw notification timestamp: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is GreaterOrEqual
        /// </summary>
        public TrnDateTimeFilter Timestamp { get; set; }
        /// <summary>
        /// Sw notification message: only Like comparison is supported
        /// </summary>
        public TrnStringFilter Message { get; set; }
        /// <summary>
        /// Sw notification area: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnNotificationArea> Area { get; set; }
        /// <summary>
        /// Sw notification detail: only Equal comparison is supported
        /// </summary>
        public TrnEnumArrayFilter<TrnNotificationDetail> Detail { get; set; }
        /// <summary>
        /// Sw notification read: only Equal comparison is supported
        /// </summary>
        public TrnBooleanFilter Read { get; set; }

        /// <summary>
        /// Sw notification detail: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Plugins { get; set; }
    }
}