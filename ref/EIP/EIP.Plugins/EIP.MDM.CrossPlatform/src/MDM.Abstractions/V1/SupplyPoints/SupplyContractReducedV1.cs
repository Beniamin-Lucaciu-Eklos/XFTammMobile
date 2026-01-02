using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyContractReducedV1 : SupplyContractMainInfoV1
    {
        /// <summary>
        /// Status of current supply
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmSupplyContractStatusKind> Status { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).AddIf(() => nameof(Status), Status?.Value);
        }
    }
}