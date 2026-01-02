using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyBillingSystemReducedV1 : SupplyBillingSystemMainInfoV1
    {
        /// <summary>
        /// Type of payment (pre-paid/post-paid)
        /// </summary>
        [TrnMap(MdmProperty.BillingSystem)]
        public TrnEnum<MdmBillingSystemKind> BillingSystem { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).AddIf(() => nameof(BillingSystem), BillingSystem?.Value);
        }
    }
}