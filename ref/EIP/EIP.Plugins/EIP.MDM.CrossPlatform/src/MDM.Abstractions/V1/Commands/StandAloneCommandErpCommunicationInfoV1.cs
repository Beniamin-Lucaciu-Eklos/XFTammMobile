using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// A Stand-alone command communication to erp infos
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class StandAloneCommandErpCommunicationInfoV1 : ITrnDto
    {
        /// <summary>
        /// Failure infos..
        /// </summary>
        [TrnMap(MdmProperty.FailureInfo)]
        public FailureInfoV1 FailureInfo { get; set; }

        /// <summary>
        /// Communication date
        /// </summary>
        [TrnMap(MdmProperty.Date)]
        public DateTime? Date { get; set; }

        /// <summary>
        /// Communication status (e.g. meter, see <see cref="MdmCommandErpCommunicationStatus"/> for managed items)
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmCommandErpCommunicationStatus> Status { get; set; }

    }
}
