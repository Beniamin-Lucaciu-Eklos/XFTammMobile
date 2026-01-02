using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Work Force Order overall status
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmWorkForceOrderStatus
    {
        /// <summary>
        /// Draft
        /// </summary>
        [DBValue("D")]
        Draft = 0,
        /// <summary>
        /// Assigned
        /// </summary>
        [DBValue("A")]
        Assigned = 1,
        /// <summary>
        /// Downloaded on handheld
        /// </summary>
        [DBValue("W")]
        DownloadedOnHandheld = 2,
        /// <summary>
        /// Outcome Received (to be processed)
        /// </summary>
        [DBValue("R")]
        OutcomeReceived = 3,
        /// <summary>
        /// Waiting for linked order outcome
        /// </summary>
        [DBValue("L")]
        WaitingForLinkedOrderOutcome = 9,
        /// <summary>
        /// Hes command to be sent
        /// </summary>
        [DBValue("H")]
        HesCommandToBeSent = 4,
        /// <summary>
        /// Hes command sent
        /// </summary>
        [DBValue("S")]
        HesCommandSent = 5,
        /// <summary>
        /// Ok (final status)
        /// </summary>
        [DBValue("O")]
        Completed = 6,
        /// <summary>
        /// Ko (final status)
        /// </summary>
        [DBValue("K")]
        Failed = 7,
        /// <summary>
        /// Canceled (final status)
        /// </summary>
        [DBValue("C")]
        Canceled = 8,
    }

    /// <summary>
    /// Work Force Order phase status (Execution or Hes Communication)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmWorkForceOrderPhaseResult
    {
        /// <summary>
        /// Outcome Received (to be processed)
        /// </summary>
        [DBValue("R")]
        Received,
        /// <summary>
        /// Ok
        /// </summary>
        [DBValue("O")]
        Completed,
        /// <summary>
        /// Ko
        /// </summary>
        [DBValue("K")]
        Failed
    }

    /// <summary>
    /// Mdm Workforce phase kind
    /// </summary>
    public enum MdmWorkForceOrderPhaseKind
    {
        Configuration,
        Assignment,
        HandheldDownload,
        WorkForceOutcomeReceived,
        WorkForceExecution,
        HesCommunicationSent,
        HesOutcomeReceived
    }

    /// <summary>
    /// Mdm Workforce action kind
    /// </summary>
    public enum MdmWorkForceOrderActionKind
    {
        UpdateStatus,
        Finalize
    }

    /// <summary>
    /// Mdm workforce order requested status
    /// </summary>
    public enum MdmWorkForceOrderRequestedStatus
    {
        Cancel,
        DownloadedOnHandheld,
        HesCommandToBeSent,
    }

    public enum MdmWorkForceDataReadingOrderImportDataFileProperty
    {
        DeviceSerialNumber = 0,
        DeviceSecurityKey = 1,
        SupplyPointCode = 2,
        PositionAddress = 3,
        PositionMunicipality = 4,
    }

    public enum MdmWorkForceOrderImportDataFileProperty
    {
        Code = 0,
        Command = 1,
        SupplyPointCode = 2,
        DeviceSerialNumber = 3,
        WorkForceOperatorEmail = 4,
        DueDate = 5,
        RequestOperatorNote = 6,
        NumberOfTokenValidityDays = 7,
        ReadingType = 8,
        Criteria = 9,
        BillingPeriod = 10,
        NetworkConnectionKind = 11, 
        PrimaryElementRatioTransformer = 12, 
        SecondaryElementRatioTransformer = 13,
        EngagedPowerT1 = 14,
        EngagedPowerT2 = 15,
        EngagedPowerT3 = 16,
        EngagedPowerT4 = 17,
        EngagedPowerT5 = 18,
        EngagedPowerT6 = 19,
        AvailablePowerT1 = 20,
        AvailablePowerT2 = 21,
        AvailablePowerT3 = 22,
        AvailablePowerT4 = 23,
        AvailablePowerT5 = 24,
        AvailablePowerT6 = 25,
        DisconnectableSupply = 26,
        TariffCode = 27,
        BidirectionalSupply = 28,
        MaximumProducedPower = 29,
        SupplyStartDate = 30,
        SupplyEndDate = 31,
        DeviceDisplayCode = 32,
        PegiCode = 33,
        DeviceDisplayTraderDescription = 34,
        DeviceDisplayTraderPhoneNumber = 35,
        DeviceDisplayCustomerCode = 36,
        DeviceDisplaySupplyContractStartDate = 37,
        DeviceDisplayCustomMessage1 = 38,
        DeviceDisplayCustomMessage2 = 39,
        DeviceDisplayCustomMessage3 = 40,
        DeviceDisplayCustomMessage4 = 41,
        DeviceDisplayCustomMessage5 = 42,
        AlternativeSupplyPointCode = 43,
        deviceDisplayLanguage = 44,
        ReductionFactor = 45,
        BillingStartDate = 46,
        SupplyStatus = 47,
        CurrentBidirectionalSupply = 48,
        MondayTariffConfiguration = 49,
        TuesdayTariffConfiguration = 50,
        WednesdayTariffConfiguration = 51,
        ThursdayTariffConfiguration = 52,
        FridayTariffConfiguration = 53,
        SaturdayTariffConfiguration = 54,
        SundayTariffConfiguration = 55,
        HolidayTariffConfiguration = 56,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum OperationSign
    {
        [DBValue("P")]
        InputPositive,

        [DBValue("N")]
        OutputProductionNegative,

        [DBValue("B")]
        OutputExchangeBidirectional
    }
}