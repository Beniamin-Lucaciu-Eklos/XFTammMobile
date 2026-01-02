using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyStatusV1 : ITrnDto
    {
        /// <summary>
        /// Resource id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Beginning state date
        /// </summary>
        [TrnMap(MdmProperty.From)]
        public DateTime? From { get; set; }

        /// <summary>
        /// End date status (if null, is still in progress)
        /// </summary>
        [TrnMap(MdmProperty.To)]
        public DateTime? To { get; set; }

        /// <summary>
        /// Supply status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmSupplyPointStatusKind> Status { get; set; }

        /// <summary>
        /// Causal for supply status of "Closure" type
        /// </summary>
        [TrnMap(MdmProperty.Closure)]
        public TrnEnum<MdmSupplyPointClosureKind> Closure { get; set; }

        /// <summary>
        /// Notes
        /// </summary>
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .AddIf(() => nameof(From), From)
                .AddIf(() => nameof(To), To);
        }
    }
}