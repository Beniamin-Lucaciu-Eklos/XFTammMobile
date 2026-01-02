using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UserAccessLogV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Username: Only equal comparison is supported. See <see cref="TrnStringFilter"/>. 
        /// </summary>
        public TrnStringFilter Username { get; set; }

        /// <summary>
        /// Filter Reading Timestamp: GreaterOrEqual or LesserOrEqual or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter LoginDate { get; set; }

        /// <summary>
        /// Tamm Resource Login Result: only Equal comparison is supported. See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        public TrnEnumFilter<TrnLoginResult> LoginResult { get; set; }

        /// <summary>
        /// Filter Ip: Only equal comparison is supported. See <see cref="TrnStringFilter"/>. 
        /// </summary>
        public TrnStringFilter Ip { get; set; }
    }
}
