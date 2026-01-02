using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.GasContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Request of local or remote Work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    [KnownType(typeof(WorkOrderAccountTransferElectricContentV1))]
    [KnownType(typeof(WorkOrderSupplyActivationElectricContentV1))]
    [KnownType(typeof(WorkOrderContractDataVariationsElectricContentV1))]
    [KnownType(typeof(WorkOrderSupplyDisconnectionElectricContentV1))]
    [KnownType(typeof(WorkOrderDeviceReprogrammingElectricContentV1))]
    [KnownType(typeof(WorkOrderSupplyReductionForArrearageElectricContentV1))]
    [KnownType(typeof(WorkOrderSupplyDisconnectionForArrearageElectricContentV1))]
    [KnownType(typeof(WorkOrderSupplyActivationPostArrearageElectricContentV1))]
    [KnownType(typeof(WorkOrderInstallationElectricContentV1))]
    [KnownType(typeof(WorkOrderRemovalElectricContentV1))]
    [KnownType(typeof(WorkOrderShiftingElectricContentV1))]
    [KnownType(typeof(WorkOrderSubstitutionElectricContentV1))]
    [KnownType(typeof(WorkOrderEmergencySubstitutionElectricContentV1))]
    [KnownType(typeof(WorkOrderDeviceReprogrammingGasContentV1))]
    [KnownType(typeof(WorkOrderUnplannedSubstitutionElectricContentV1))]
    [KnownType(typeof(WorkOrderOutboundCallingSlotsConfigurationElectricContentV1))]
    [KnownType(typeof(WorkOrderHesUpdateElectricContentV1))]
    public class WorkOrderRequestV1 : WorkOrderRequestMainInfoV1
    {
        /// <summary>
        /// Linked work order Id: to be used when a work force work order is requested following a failed remote work order
        /// </summary>
        public string LinkedId { get; set; }

        /// <summary>
        /// Reference to external Work order (e.g. RETI Work Order Id)
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Reference to external Work Order Type (e.g. RETI Work order type)
        /// </summary>
        public string ExternalActivityCode { get; set; }

        /// <summary>
        /// Execution mode, <see cref="MdmWorkOrderExecutionMode"/> for managed values 
        /// </summary>
        public MdmWorkOrderExecutionMode? ExecutionMode { get; set; }


        /// <summary>
        /// Execution mode strategy, <see cref="MdmWorkOrderExecutionModeStrategy"/> for managed values 
        /// </summary>
        public MdmWorkOrderExecutionModeStrategy? ExecutionModeStrategy { get; set; }

        /// <summary>
        /// Work order kind, <see cref="MdmWorkOrderCode"/> for managed values 
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Service, <see cref="MdmServiceKind"/> for managed values 
        /// </summary>
        public MdmServiceKind? Service { get; set; }

        /// <summary>
        /// Requested Work order Start date
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Work order deadline
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Description of operator asking for Work order
        /// </summary>
        public string OperatorDescription { get; set; }

        /// <summary>
        /// External company code (e.g. IDN for RETI)
        /// </summary>
        public string ExternalCompanyCode { get; set; }

        /// <summary>
        /// Code of Software making the request, <see cref="MdmErpCode"/> for managed values
        /// </summary>
        public string ErpCode { get; set; }

        /// <summary>
        /// Serialized class content of request, depending on Code property.
        /// <list type="bullet">
        /// <item>Service Electric:
        /// <list type="bullet">
        /// <item>AccountTransfer: WorkOrderAccountTransferElectricContentV1</item>
        /// <item>SupplyActivation: WorkOrderSupplyActivationElectricContentV1</item>
        /// <item>ContractDataVariations: WorkOrderContractDataVariationsElectricContentV1</item>
        /// <item>SupplyDisconnection: WorkOrderSupplyDisconnectionElectricContentV1</item>
        /// <item>DeviceReprogramming: WorkOrderDeviceReprogrammingElectricContentV1</item>
        /// <item>SupplyReductionForArrearage: WorkOrderSupplyReductionForArrearageElectricContentV1</item>
        /// <item>SupplyDisconnectionForArrearage: WorkOrderSupplyDisconnectionForArrearageElectricContentV1</item>
        /// <item>SupplyActivationPostArrearage: WorkOrderSupplyActivationPostArrearageElectricContentV1</item>
        /// <item>Installation: WorkOrderInstallationElectricContentV1</item>
        /// <item>Removal: WorkOrderRemovalElectricContentV1</item>
        /// <item>Shifting: WorkOrderShiftingElectricContentV1</item>
        /// <item>Substitution: WorkOrderSubstitutionElectricContentV1</item>
        /// <item>EmergencySubstitution: WorkOrderEmergencySubstitutionElectricContentV1</item>
        /// <item>UnplannedSubstitution: WorkOrderUnplannedSubstitutionElectricContentV1</item>
        /// <item>HesUpdate: WorkOrderHesUpdateElectricContentV1</item>
        /// <item>OutboundCallingSlotsConfiguration: WorkOrderOutboundCallingSlotsConfigurationElectricContentV1</item>
        /// <item>EndDeviceConfiguration: WorkOrderEndDeviceConfigurationElectricContentV1</item>
        /// </list>
        /// </item>
        /// <item>Service Gas:
        /// <list type="bullet">
        /// <item>DeviceReprogramming: WorkOrderDeviceReprogrammingGasContentV1</item>
        /// </list>
        /// </item>
        /// </list>  
        /// </summary>
        public WorkOrderContentV1 Content { get; set; }

        /// <summary>
        /// For work force order only: setting it to false will not return the work force data
        /// </summary>
        public bool? WorkForceDataRequired { get; set; }

        /// <summary>
        /// Creation strategy, <see cref="MdmWorkOrderCreationStrategy"/> for managed values 
        /// </summary>
        public MdmWorkOrderCreationStrategy? CreationStrategy { get; set; }
        

        public static implicit operator WorkOrderRequestBaseInfoV1(WorkOrderRequestV1 wor)
        {
            if (wor is null)
                return null;

            return new WorkOrderRequestBaseInfoV1
            {
                Code = wor.Code,
                Content = wor.Content,
                ExternalActivityCode = wor.ExternalActivityCode,
                ExternalCompanyCode = wor.ExternalCompanyCode,
                ExternalId = wor.ExternalId,
                DeviceSerialNumber = wor.DeviceSerialNumber,
                ExecutionMode = wor.ExecutionMode,
                Service = wor.Service,
                SupplyPointCode = wor.SupplyPointCode,
            };
        }
    }
}
