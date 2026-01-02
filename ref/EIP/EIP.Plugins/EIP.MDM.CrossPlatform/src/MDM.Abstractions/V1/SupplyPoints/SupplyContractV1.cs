using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyContractV1 : SupplyContractReducedV1
    {
        /// <summary>
        /// Start date contract
        /// </summary>
        [TrnMap(MdmProperty.ActivationDate)]
        public DateTime? ActivationDate { get; set; }

        /// <summary>
        /// End date contract (null if still in progress)
        /// </summary>
        [TrnMap(MdmProperty.ClosureDate)]
        public DateTime? ClosureDate { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).AddIf(() => nameof(ActivationDate), ActivationDate);
        }
    }
}