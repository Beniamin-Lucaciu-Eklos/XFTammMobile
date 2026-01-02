using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammResourceV1Filters : ITrnFilters
    {
        /// <summary>
        /// Tamm Resource Kind: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<TammResourceSetKind> Kind { get; set; }
        /// <summary>
        /// Tamm Resource Services: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmServiceKind> Services { get; set; }
        /// <summary>
        /// Tamm Resource Parent Kind: only Equal comparison is supported. See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        public TrnEnumFilter<TammResourceSetKind> ParentKind { get; set; }
        /// <summary>
        /// Tamm Resource Parent Value: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter ParentValue { get; set; }
        /// <summary>
        /// Categories
        /// </summary>
        public TrnStringArrayFilter Categories { get; set; }
    }
}