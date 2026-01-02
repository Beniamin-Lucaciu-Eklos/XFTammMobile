using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommandV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Status: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmCommandStatus> Status { get; set; }

        /// <summary>
        /// Filter Code: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringFilter Code { get; set; }

        /// <summary>
        /// Hes Ticket: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter HesTicket { get; set; }

        /// <summary>
        /// Filter Marker For Processing: for MDM internal use only.
        /// </summary>
        public TrnStringFilter ProcessingTag { get; set; }

        /// <summary>
        /// Filter Marker For Processing: for MDM internal use only.
        /// </summary>
        public TrnBooleanFilter MarkedForProcessing { get; set; }
    }
}
