using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins
{
    /// <summary>
    /// Hes plugin filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class HesPluginV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Plugin Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Id { get; set; }

        /// <summary>
        /// Filter Plugin Description: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Description { get; set; }

        /// <summary>
        /// Filter Plugin Kind: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmHesPluginKind> Kind { get; set; }
    }
}
