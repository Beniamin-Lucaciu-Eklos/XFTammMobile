using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyCurrentContractV1 : SupplyContractV1
    {
        /// <summary>
        /// Supply conditions
        /// </summary>
        [TrnMap(MdmProperty.Condition)]
        public SupplyConditionV1 Condition { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).AddIf(() => nameof(Condition), Condition);
        }
    }
}