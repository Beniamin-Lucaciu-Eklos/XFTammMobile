#if DEBUG_TEST_FEATURES
namespace TammMobile.Core.Debugging
{
    public enum TMDebugTarget
    {
        SettingsPage,
        ElectricBTStandAlone,
        ElectricBTBackOffice,
        ElectricGMEStandAlone,
        GasStandAlone,
        WaterConfigurator,
        WaterWalkByStandAlone,
        WaterWalkByBackOffice,
        DataArchiveSummary,
        IdentifyDevice,
        DownloadKeys,
        Installation,
        BatteryChange,
        DataReadings,
        WorkForceActivities,
        WorkForceDemoInstallationWithTariffConfigurations,
        DebugPage,
        TraceEnergySamplesPage,
        TraceBillingProfileEnergyPage,
        TraceStandardEventLogbookPage
    }
}
#endif