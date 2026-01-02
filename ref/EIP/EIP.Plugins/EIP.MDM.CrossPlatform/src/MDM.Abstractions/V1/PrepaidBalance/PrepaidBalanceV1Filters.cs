using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class PrepaidBalanceV1Filters : ITrnFilters
    {
        /// <summary>
        /// Supply Point Code. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SerialNumber { get; set; }

        /// <summary>
        /// SerialNumber. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }
    }
}