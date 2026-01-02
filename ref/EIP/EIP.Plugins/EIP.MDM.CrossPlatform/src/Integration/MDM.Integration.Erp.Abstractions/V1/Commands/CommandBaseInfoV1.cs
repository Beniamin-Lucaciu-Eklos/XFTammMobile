using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommandBaseInfoV1 : ITrnDto
    {
        /// <summary>
        /// Outcome
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmCommandStatus> Status { get; set; }

        /// <summary>
        /// FailureInfo
        /// </summary>
        [TrnMap(MdmProperty.FailureInfo)]
        public FailureInfoV1 FailureInfo { get; set; }

        /// <summary>
        /// Request date (on hes)
        /// </summary>
        [TrnMap(MdmProperty.RequestDate)]
        public DateTime? RequestDate { get; set; }

        /// <summary>
        /// Execution date
        /// </summary>
        [TrnMap(MdmProperty.ExecutionDate)]
        public DateTime? ExecutionDate { get; set; }

        /// <summary>
        /// Request raw content sent to hes or device
        /// </summary>
        [TrnMap(MdmProperty.RequestRawContent)]
        public string RequestRawContent { get; set; }

        /// <summary>
        /// Response raw content received from hes
        /// </summary>
        [TrnMap(MdmProperty.ResponseRawContent)]
        public string ResponseRawContent { get; set; }

        /// <summary>
        /// Outcome raw content received from hes or device
        /// </summary>
        [TrnMap(MdmProperty.OutcomeRawContent)]
        public string OutcomeRawContent { get; set; }

        /// <summary>
        /// Creation date (on MDM)
        /// </summary>
        [TrnMap(MdmProperty.CreationDate)]
        public DateTime? CreationDate { get; set; }

        /// <summary>
        /// Outcome date
        /// </summary>
        [TrnMap(MdmProperty.OutcomeDate)]
        public DateTime? OutcomeDate { get; set; }
    }
}
