using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class PrepaidSupplyPointV1Filters : ITrnFilters
    {
        /// <summary>
        /// Prepaid meter Id. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }

        /// <summary>
        /// Supply Point Code. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }

        /// <summary>
        /// SerialNumber. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SerialNumber { get; set; }

        /// <summary>
        /// External Company Id. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter ExternalCompanyId { get; set; }
    }
}