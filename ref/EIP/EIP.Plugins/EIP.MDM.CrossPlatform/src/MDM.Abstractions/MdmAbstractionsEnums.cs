using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public enum MdmHesMeterKeyClientSecurityImplementationKind
    {
        [DBValue("N")]
        None,
        [DBValue("S")]
        EnelTwoBeatSecure,
        [DBValue("H")]
        Https,
        [DBValue("T")]
        EnelTwoBeatSecureWithToken,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmHesPluginTarget
    {
        Primary = 1,
        Secondary = 2,
    }

    public enum MdmElectricInterruptionKind
    {
        [DBValue("V")]
        VoltageInterruption,
        [DBValue("P")]
        PowerFailure,
    }

    public enum MdmElectricPowerPhase
    {
        [DBValue("R")]
        L1,
        [DBValue("S")]
        L2,
        [DBValue("T")]
        L3,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmDeviceWakeUpSchedulerFrequency
    {
        Daily = 1,
        Weekly = 2,
        Monthly = 3,
        Every5DaysBeforeAndAfterTheFirstOfTheMonth = 4,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmDeviceRecoveringDataKind
    {
        CF47 = 1,
        CF48 = 2,
        CF49 = 3,
        CF51 = 4,
        CF97 = 5,
        CF17 = 6,
        CF18 = 7,
        CF20 = 8,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmDeviceAutomaticWakeUpStrategyKind
    {
        MultipleStrategiesWithDataRecovery = 1,
        MonoStrategyWithDataRecovery = 2,
        MultipleStrategiesWithoutDataRecovery = 3,
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmDailyDeviceCommunicationOutcome
    {
        [DBValue("N")]
        NoCommunications = 0,

        [DBValue("O")]
        AllCompletedSuccessfully = 1,

        [DBValue("P")]
        PartiallyCompletedSuccessfully = 2,

        [DBValue("K")]
        AllFailed = 3,
    }

    public enum MdmCommunicationModeForElectricDevices
    {
        [DBValue("1")]
        GPRS,
        [DBValue("2")]
        GSM,
        [DBValue("3")]
        PrimaryGPRSBackupGSM,
        [DBValue("4")]
        AccessServer
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmDailyDeviceCommunicationOutcomeCriteria
    {
        [DBValue("O")]
        InAtLeastOneDay = 0,

        [DBValue("A")]
        AllDays = 1,
    }

    public enum MdmDeviceEventProcessingStatus
    {
        [DBValue("N")]
        New,
        [DBValue("I")]
        Imported,
        [DBValue("F")]
        Final,
    }

    public enum MdmInternalDeviceDataStatus
    {
        [DBValue("N")]
        New,

        [DBValue("I")]
        Imported,

        [DBValue("E")]
        Exported,

        [DBValue("A")]
        ProcessedForAlarmsGeneration,

        [DBValue("F")]
        FinalStatus
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmHesMasterfilesTriggerAlignmentMode
    {
        Skip,
        Process,
        Delete
    }

    public enum MdmWorkOrderAction
    {
        [DBValue("HESUNPRES")]
        HesUnplannedOrderResponse,
    }
}
