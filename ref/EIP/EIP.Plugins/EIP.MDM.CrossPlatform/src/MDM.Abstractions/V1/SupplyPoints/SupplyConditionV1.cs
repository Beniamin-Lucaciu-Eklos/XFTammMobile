using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyConditionV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Start date supply condition
        /// </summary>
        [TrnMap(MdmProperty.ActivationDate)]
        public DateTime? ActivationDate { get; set; }

        /// <summary>
        /// End date supply condition (null if still in progress)
        /// </summary>
        [TrnMap(MdmProperty.ClosureDate)]
        public DateTime? ClosureDate { get; set; }

        /// <summary>
        /// Electric service: classification of the tension supplied (high/medium/low tension)
        /// Water and Gas service: classification of pressure supplied (medium/low pressure)
        /// </summary>
        [TrnMap(MdmProperty.PhysicalQuantityRange)]
        public TrnEnum<MdmPhysicalQuantityRangeKind> PhysicalQuantityRange { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id)
                .AddIf(() => nameof(ActivationDate), ActivationDate)
                .AddIf(() => nameof(PhysicalQuantityRange), PhysicalQuantityRange?.Value);
        }
    }
}