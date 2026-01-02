using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// A Stand-alone command (web interface)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebStandAloneCommandV1 : StandAloneCommandMainInfoV1
    {
        /// <summary>
        /// Reference to external command (e.g. RETI command Id)
        /// </summary>
        [TrnMap(MdmProperty.ExternalId)]
        public string ExternalId { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        [TrnMap(MdmProperty.CreationDate)]
        public DateTime CreationDate { get; set; }

        /// <summary>
        /// End date
        /// </summary>
        [TrnMap(MdmProperty.EndDate)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmStandAloneCommandStatus> Status { get; set; }

        /// <summary>
        /// Failure infos..
        /// </summary>
        [TrnMap(MdmProperty.FailureInfo)]
        public FailureInfoV1 FailureInfo { get; set; }

        /// <summary>
        /// Code, <see cref="MdmCommandCode"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Command kind, localized description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Supply point id
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointId)]
        public string SupplyPointId { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Service, <see cref="MdmServiceKind"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public MdmServiceKind? Service { get; set; }

        /// <summary>
        /// Requested command Start date
        /// </summary>
        [TrnMap(MdmProperty.StartDate)]
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Command deadline
        /// </summary>
        [TrnMap(MdmProperty.DueDate)]
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Description of operator asking for command
        /// </summary>
        [TrnMap(MdmProperty.OperatorDescription)]
        public string OperatorDescription { get; set; }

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
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Execution date
        /// </summary>
        [TrnMap(MdmProperty.ExecutionDate)]
        public DateTime? ExecutionDate { get; set; }

        /// <summary>
        /// Target of command
        /// </summary>
        [TrnMap(MdmProperty.Target)]
        public CommandTargetV1 Target { get; set; }

        /// <summary>
        /// Erp communication info
        /// </summary>
        [TrnMap(MdmProperty.ErpCommunicationInfo)]
        public StandAloneCommandErpCommunicationInfoV1 ErpCommunicationInfo { get; set; }
    }
}
