using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    /// <summary>
    /// A massive workforce data reading order (web interface)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebMassiveWorkForceDataReadingOrderV1 : MassiveWorkForceDataReadingOrderMainInfoV1
    {
        /// <summary>
        /// Service, <see cref="MdmServiceKind"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public TrnEnum<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Work force oeprator
        /// </summary>
        [TrnMap(MdmProperty.WorkForceOperator)]
        public OperatorMainInfoV1 WorkForceOperator { get; set; }

        /// <summary>
        /// Creation Date
        /// </summary>
        [TrnMap(MdmProperty.CreationDate)]
        public DateTime CreationDate { get; set; }

        /// <summary>
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Status, <see cref="MdmMassiveWorkForceDataReadingOrderStatus"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmMassiveWorkForceDataReadingOrderStatus> Status { get; set; }

        /// <summary>
        /// Request operator
        /// </summary>
        [TrnMap(MdmProperty.RequestOperator)]
        public OperatorMainInfoV1 RequestOperator { get; set; }

        /// <summary>
        /// Operator assignment date
        /// </summary>
        [TrnMap(MdmProperty.OperatorAssignmentDate)]
        public DateTime? OperatorAssignmentDate { get; set; }

        /// <summary>
        /// Handheld download date
        /// </summary>
        [TrnMap(MdmProperty.HandheldDownloadDate)]
        public DateTime? HandheldDownloadDate { get; set; }

        /// <summary>
        /// Receiving date
        /// </summary>
        [TrnMap(MdmProperty.ReceivingDate)]
        public DateTime? ReceivingDate { get; set; }

        /// <summary>
        /// Deadline
        /// </summary>
        [TrnMap(MdmProperty.DueDate)]
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Request operator note
        /// </summary>
        [TrnMap(MdmProperty.RequestOperatorNote)]
        public string RequestOperatorNote { get; set; }

        /// <summary>
        /// Work force operator note
        /// </summary>
        [TrnMap(MdmProperty.WorkForceOperatorNote)]
        public string WorkForceOperatorNote { get; set; }

        /// <summary>
        /// Execution Mode, <see cref="MdmMassiveWorkForceDataReadingOrderExecutionMode"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.ExecutionMode)]
        public TrnEnum<MdmMassiveWorkForceDataReadingOrderExecutionMode> ExecutionMode { get; set; }

        /// <summary>
        /// Code of Software making the request, <see cref="MdmErpCode"/> for managed values
        /// </summary>
        [TrnMap(MdmProperty.ErpCode)]
        public string ErpCode { get; set; }

        /// <summary>
        /// Code of Software making the request, localized resource
        /// </summary>
        [TrnMap(MdmProperty.ErpDescription)]
        public string ErpDescription { get; set; }

        /// <summary>
        /// Number of involved devices (measurement points)
        /// </summary>
        [TrnMap(MdmProperty.MeasurementPointsInvolvedCount)]
        public uint MeasurementPointsInvolvedCount { get; set; }

        /// <summary>
        /// Number of readings acquired with succes
        /// </summary>
        [TrnMap(MdmProperty.MeasurementPointsAcquiredWithSuccesCount)]
        public uint MeasurementPointsAcquiredWithSuccesCount { get; set; }

        /// <summary>
        /// Number of readings acquired with error
        /// </summary>
        [TrnMap(MdmProperty.MeasurementPointsAcquiredWithErrorCount)]
        public uint MeasurementPointsAcquiredWithErrorCount { get; set; }

        /// <summary>
        /// Readings acquired with succes (percentage)
        /// </summary>
        [TrnMap(MdmProperty.MeasurementPointsAcquiredWithSuccessPercentage)]
        public float MeasurementPointsAcquiredWithSuccessPercentage { get; set; }

        /// <summary>
        /// Readings acquired with error (percentage)
        /// </summary>
        [TrnMap(MdmProperty.MeasurementPointsAcquiredWithErrorPercentage)]
        public float MeasurementPointsAcquiredWithErrorPercentage { get; set; }
    }
}
