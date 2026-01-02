using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences
{
    /// <summary>
    /// Sw Preference filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwPreferenceV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Sw Preference Id: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }
        /// <summary>
        /// Filter Sw Preference Key: only Equal comparison is supported
        /// </summary>
        public TrnStringArrayFilter Key { get; set; }
    }
}