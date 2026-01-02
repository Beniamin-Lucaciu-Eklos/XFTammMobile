using DBEnum;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    /// <summary>
    /// Work order action kind
    /// </summary>
    public enum MdmWorkOrderActionKind
    {
        UpdateStatus,
        Finalize
    }

    /// <summary>
    /// Work order execution mode
    /// </summary>
    public enum MdmWorkOrderExecutionMode
    {
        /// <summary>
        /// Remote commands (i.e. to Hes)
        /// </summary>
        [DBValue("R")]
        Remote,
        /// <summary>
        /// Work force, i.e. locally generated
        /// </summary>
        [DBValue("W")]
        WorkForce,
    }

    /// <summary>
    /// Work order execution mode strategy
    /// </summary>
    public enum MdmWorkOrderExecutionModeStrategy
    {
        SwitchToWorkForceIfRemoteExecutionFailed,
    }

    /// <summary>
    /// Work order requested status
    /// </summary>
    public enum MdmWorkOrderRequestedStatus
    {
        [Obsolete("Use Canceled")]
        Cancel,
        Delivered,
        DeliveryFailed,
        DeliveryAccepted,
        Canceled
    }


    /// <summary>
    /// Work order status
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmWorkOrderStatus
    {
        /// <summary>
        /// Request received
        /// </summary>
		[DBValue("N")]
        New,
        /// <summary>
        /// In progress (pending, at least one command has been sent to HES)
        /// </summary>
		[DBValue("P")]
        InProgress,
        /// <summary>
        /// Successfully completed
        /// </summary>
		[DBValue("O")]
        Completed,
        /// <summary>
        /// Failure: could be local (e.g. DB error) or remote (e.g. a Failed outcome was received from HES)
        /// </summary>
		[DBValue("K")]
        Failed,
        /// <summary>
        /// Cancellation in progress
        /// </summary>
        [DBValue("I")]
        InCancellation,
        /// <summary>
        /// Cancellation completed
        /// </summary>
		[DBValue("A")]
        Canceled,
    }

    /// <summary>
    /// Massive work order status
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmMassiveWorkOrderStatus
    {
        [DBValue("P")]
        InProgress,
        [DBValue("F")]
        Finished,
    }

    /// <summary>
    /// Work Order Activity Outcome
    /// </summary>
    public enum MdmWorkOrderActivityOutcome
    {
        [DBValue("O")]
        Ok,

        [DBValue("K")]
        Failed
    }

    /// <summary>
    /// Work order macro - phase kind
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmWorkOrderMacroPhaseKind
    {
        Request,
        Execution,
        Communications,
    }

    /// <summary>
    /// Work order macro - phase status
    /// </summary>
    public enum MdmWorkOrderMacroPhaseStatus
    {
        [DBValue("N")]
        New,
        [DBValue("P")]
        InProgress,
        [DBValue("O")]
        Completed,
        [DBValue("K")]
        Failed,
        [DBValue("C")]
        Disabled
    }

    /// <summary>
    /// Work Orders: micro-phases
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmWorkOrderPhaseKind
    {
        [DBValue("RR")]
        RequestReceived,
        [DBValue("RV")]
        RequestValidated,
        [DBValue("RS")]
        RequestSent,
        [DBValue("AR")]
        AnswerReceived,
        [DBValue("OR")]
        OutcomeReceived,
        [DBValue("OS")]
        OutcomeSent,
        [DBValue("WO")]
        WorkOrderOutcomeComputed,
        [DBValue("CR")]
        CommissioningInfoReceived,
        [DBValue("SK")]
        SecurityKeysGeneration,
        [DBValue("DD")]
        WorkOrderDueDateUpdate,
        [DBValue("AS")]
        AnswerSent,
        [DBValue("LR")]
        CancellationRequestReceived,
        [DBValue("WL")]
        WorkOrderCancellation,
    }

    public enum MdmInternalWorkOrderCode
    {
        [DBValue("SPA")]
        [DBDescription(MdmWorkOrderCode.SupplyActivation)]
        SupplyActivation,
        [DBValue("SPD")]
        [DBDescription(MdmWorkOrderCode.SupplyDisconnection)]
        SupplyDisconnection,
        [DBValue("CDV")]
        [DBDescription(MdmWorkOrderCode.ContractDataVariations)]
        ContractDataVariations,
        [DBValue("ACT")]
        [DBDescription(MdmWorkOrderCode.AccountTransfer)]
        AccountTransfer,
        [DBValue("DPR")]
        [DBDescription(MdmWorkOrderCode.DeviceReprogramming)]
        DeviceReprogramming,
        [DBValue("DPC")]
        [DBDescription(MdmWorkOrderCode.DeviceReprogrammingCustom)]
        DeviceReprogrammingCustom,
        [DBValue("DRE")]
        [DBDescription(MdmWorkOrderCode.DataReading)]
        DataReading,
        [DBValue("DDR")]
        [DBDescription(MdmWorkOrderCode.DeviceDataReading)]
        DeviceDataReading,
        [DBValue("SRA")]
        [DBDescription(MdmWorkOrderCode.SupplyReductionForArrearage)]
        SupplyReductionForArrearage,
        [DBValue("SDA")]
        [DBDescription(MdmWorkOrderCode.SupplyDisconnectionForArrearage)]
        SupplyDisconnectionForArrearage,
        [DBValue("SAA")]
        [DBDescription(MdmWorkOrderCode.SupplyActivationPostArrearage)]
        SupplyActivationPostArrearage,
        [DBValue("INS")]
        [DBDescription(MdmWorkOrderCode.Installation)]
        Installation,
        [DBValue("REM")]
        [DBDescription(MdmWorkOrderCode.Removal)]
        Removal,
        [DBValue("SHF")]
        [DBDescription(MdmWorkOrderCode.Shifting)]
        Shifting,
        [DBValue("SBS")]
        [DBDescription(MdmWorkOrderCode.Substitution)]
        Substitution,
        [DBValue("EMS")]
        [DBDescription(MdmWorkOrderCode.EmergencySubstitution)]
        EmergencySubstitution,
        [DBValue("HUP")]
        [DBDescription(MdmWorkOrderCode.HesUpdate)]
        HesUpdate,
        [DBValue("UNS")]
        [DBDescription(MdmWorkOrderCode.UnplannedSubstitution)]
        UnplannedSubstitution,
        [DBValue("EMI")]
        [DBDescription(MdmWorkOrderCode.EmergencyInstallation)]
        EmergencyInstallation,
        [DBValue("SWR")]
        [DBDescription(MdmWorkOrderCode.SubstitutionWithoutReprogramming)]
        SubstitutionWithoutReprogramming,
        [DBValue("OCC")]
        [DBDescription(MdmWorkOrderCode.OutboundCallingSlotsConfiguration)]
        OutboundCallingSlotsConfiguration,
        [DBValue("EMR")]
        [DBDescription(MdmWorkOrderCode.EmergencyRemoval)]
        EmergencyRemoval, 
        [DBValue("EDC")]
        [DBDescription(MdmWorkOrderCode.EndDeviceConfiguration)]
        EndDeviceConfiguration,

        [DBValue("XXX")]
        [DBDescription("Undefined activity")]
        Undefined,
    }

    /// <summary>
    ///Outcome of work order notification
    /// </summary>
    public enum MdmWorkOrderNotificationResult
    {
        UnableToExecute,
        Success,
        Failed,
        AttemptFailed
    }

    public enum MdmWorkOrderCreationStrategy
    {
        Default = 0,
        RetrieveExistingIfAlreadyCreated = 1,
    }

    public enum MdmWorkForceOrderCreationStrategy
    {
        Default = 0,
        DeviceSecurityKeysIndependent = 1,
    }

    public enum MdmWorkForceOrderSource
    {
        Web = 0,
        Mobile = 1,
    }

    public enum MdmWorkOrderFlow
    {
        Standard = 0,
        ExternalHes = 1,
        Reti = 2,
    }
}