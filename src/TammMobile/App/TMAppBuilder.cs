using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TammMobile.Core;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Data.Repositories.MdmWebApi;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Web;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.Services;
using TammMobile.ViewModels;
using TammMobile.ViewModels.Activities;
using TammMobile.ViewModels.Devices;
using TammMobile.ViewModels.Devices.DataArchive;
using TammMobile.ViewModels.Devices.Gas;
using TammMobile.ViewModels.Devices.Gas.DataReadings;
using TammMobile.ViewModels.Devices.MultiService.Historical.Events;
using TammMobile.ViewModels.Devices.Water.WalkBy;
using TammMobile.ViewModels.Devices.Water.WalkBy.MassiveWorkForceActivities;
using TammMobile.Views;
using TammMobile.Views.Cards.Gas;
using TammMobile.Views.Devices;
using TammMobile.Views.Devices.MultiService.Historical.Events;
using TammMobile.Views.Devices.Water.WalkBy;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Security;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;
using Xamarin.Forms;
using DataReadingsMeterViews = TammMobile.Views.Devices.Gas.DataReadings;
using ElectricGMEViewModels = TammMobile.ViewModels.Devices.Electric.GME;
using ElectricSMPRViewModels = TammMobile.ViewModels.Devices.Electric.SMPR;
using ElectricSMPRViews = TammMobile.Views.Devices.Electric.SMPR;
using ElectriGMEViews = TammMobile.Views.Devices.Electric.GME;
using GasViewModels = TammMobile.ViewModels.Devices.Gas;
using GasViews = TammMobile.Views.Devices.Gas;
using WaterViewModels = TammMobile.ViewModels.Devices.Water.Configurator;
using WaterViews = TammMobile.Views.Devices.Water.Configurator;

namespace TammMobile.App;

public abstract class TMAppBuilder : TrnMobileAppBuilder<ITMPlatformService, ITMApplication, TMAppOptions, TMAppBuilder>
{
    public TMAppBuilder(ITMPlatformService platformService, bool isAppToApp)
        : base(platformService, isAppToApp)
    {
    }

    public override ITMApplication Build()
    {
        //TMBL [BOOTSTRAP]
        var xamarinApplication = new TMApplication(PlatformService, IsAppToApp);
        ITMApplication application = base.BuildCore(xamarinApplication);
        return application;
    }

    protected abstract void InitializeTsm();

    protected override void ConfigureServices(ITMApplication application, IServiceCollection services)
    {
        InitializeTsm();

        Services.AddSingleton(typeof(ITMApplication), application);
        Services.AddSingleton(typeof(ITMPlatformService), PlatformService);

        Services.AddTransient(typeof(ITMDI<>), typeof(TMDI<>));

        Configuration.AddSource(TMAppOptions.ApplicationName, new TrnMemoryConfigurationSource());

        Services.AddAppOptions();

        Services.AddFileStorageOptions(Configuration);

        Services.AddDiagnosticsOptions(Configuration);

#if DEBUG_TEST_FEATURES
        Services.AddDebugOptions(Configuration);
#endif

        Services.AddSoftwareOptions(Configuration);

        Services.AddDataSupportOptions(Configuration);

        Services.AddDbService();

        Services.AddTransient<ISecureStorageRepository, SecureStorageRepository>();

        Services.TryAddTransient<TMLogFactory>();

        Services.TryAddSingleton<ITrnLogger>(sp =>
        {
            var factory = sp.GetRequiredService<TMLogFactory>();
            var logger = factory.Create().Value;
            return logger;
        });

        Services.TryAddTransient<ITrnLogMessageBuilder, TrnLogMessageBuilder>();

        Services.TryAddSingleton<ITrnResourcesService>(sp =>
        {
            var resources = new TMResourcesService();
            var messageBuilder = sp.GetRequiredService<ITrnLogMessageBuilder>();
            resources.Use(() => messageBuilder);

            return resources;
        });

        Services.TryAddSingleton<ITrnTextEncryptor>(c => TrnUnsecureClearTextEncryptor.Instance);

        Services.TryAddSingleton<ITMMetricsFactory>(c => TMMetricsFactory.Instance);

        Services.TryAddSingleton<ITMTracesFactory>(c => TMTracesFactory.Instance);

        Services.TryAddSingleton<ITMHealthFactory>(c => TMHealthFactory.Instance);

        Services.TryAddSingleton<ITrnMobileUser>(sp =>
        {
            var user = new TrnMobileUser();
            user.LanguageTag = TMContext.DefaultUserLanguage.ToLanguageTag();
            return user;
        });

        Services.TryAddTransient<ITMContextFactory, TMContextFactory>();
        Services.TryAddTransient<ITrnContextFactory<TMDataSupportOptionsBuilder, TMContextSettings, ITMContext, TMContextBuilder>, TMContextFactory>();
        Services.TryAddSingleton<ITMContext, TMContext>();

        Services.TrnDIRegisterAssemblies
        (
            typeof(TammMobile.IAssemblyMarker),
            typeof(TammMobile.Comm.IAssemblyMarker),
            typeof(TammMobile.Core.IAssemblyMarker),
            this.GetType()
        );

        Services.TryAddTransient(typeof(ITMUnitOfWorkFactory<>), typeof(TMUnitOfWorkFactory<>));

        Services.AddPhysicalLayer();

        Services.AddDeviceCommunication();

        Services.AddTransient<IMdmWebApiRepositoryFactory, MdmWebApiRepositoryFactory>();

        Services.AddTransient<IMdmWebApiService, MdmWebApiService>();

        Services.TryAddTransient<ITrnNavigationService, TrnNavigationService>();

        Services.AddSac(Configuration);
    }

    public override void ConfigureRegistry(ITMApplication application, IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterDialog<TrnMessageBoxDialog, TrnMessageBoxViewModel>();
        containerRegistry.RegisterDialog<TrnProgressDialog, TrnProgressViewModel>();
        containerRegistry.RegisterDialog<AppVersionPage, AppVersionPageViewModel>();
        containerRegistry.RegisterDialog<ConfirmDeviceModelKindDialog, ConfirmDeviceModelKindDialogViewModel>();
        containerRegistry.RegisterDialog<DeviceConnectorDialog, DeviceConnectorDialogViewModel>();
        containerRegistry.RegisterDialog<CommDeviceSelectionDialog, CommDeviceSelectionDialogViewModel>();

        containerRegistry.RegisterDialog<ElectricSMPRViews.WorkForceActivities.SMPRWorkForceActivitiesAddMenu, ElectricSMPRViewModels.WorkForceActivities.SMPRWorkForceActivitiesAddViewModel>();
        containerRegistry.RegisterDialog<ElectricSMPRViews.WorkForceActivities.SMPRWorkForceActivityNoteDialog, ElectricSMPRViewModels.WorkForceActivities.SMPRWorkForceActivityNoteDialogViewModel>();
        containerRegistry.RegisterDialog<ElectricSMPRViews.SMPRActivityWarningDialog, ElectricSMPRViewModels.SMPRActivityWarningDialogViewModel>();

        containerRegistry.RegisterDialog<GasViews.Communication.GasSacCommunicationTestWithCommunicationParametersDialog, GasViewModels.Communication.GasSacCommunicationTestWithCommunicationParametersDialogViewModel>();
        containerRegistry.RegisterDialog<GasViews.Communication.SacCommunicationTestFiorentiniSsmIcon250Dialog, GasViewModels.Communication.GasSacCommunicationTestFiorentiniSsmIcon250LteDialogViewModel>();
        containerRegistry.RegisterDialog<GasViews.Firmware.GasFirmwareOriginChooserDialog, GasViewModels.Firmware.GasFirmwareOriginChooserDialogViewModel>();
        containerRegistry.RegisterDialog<GasViews.Firmware.GasFirmwareFromArchivePickerDialog, GasViewModels.Firmware.GasFirmwareFromArchivePickerDialogViewModel>();
        containerRegistry.RegisterDialog<DeviceOperationsOutcomePage, DeviceOperationsOutcomePageViewModel>();

        containerRegistry.RegisterDialog<ElectriGMEViews.GMEMDMCommunicationTestDialog, ElectricGMEViewModels.GMEMDMCommunicationTestDialogViewModel>();
        containerRegistry.RegisterDialog<ElectriGMEViews.GMEDeviceCommunicationTestResultDialog, ElectricGMEViewModels.GMEDeviceCommunicationTestResultDialogViewModel>();

        containerRegistry.RegisterDialog<WaterViews.Communication.WaterSacCommunicationTestWithCommunicationParametersDialog, WaterViewModels.Communication.WaterSacCommunicationTestWithCommunicationParametersDialogViewModel>();

        containerRegistry.RegisterForNavigation<StartPage, StartPageViewModel>();
        containerRegistry.RegisterForNavigation<SettingsPage, SettingsPageViewModel>();
        containerRegistry.RegisterForNavigation<LoginPage, LoginViewModel>();
        containerRegistry.RegisterForNavigation<AppMasterDetailPage, AppMasterDetailViewModel>();

        containerRegistry.RegisterForNavigation<StandAloneMainPage, StandAloneMainPageViewModel>();
        containerRegistry.RegisterForNavigation<HomePage, HomePageViewModel>();

        //Walk-by pages
        containerRegistry.RegisterForNavigation<WalkByMassiveWorkForceDataReadingOrdersPage, WalkByMassiveWorkForceDataReadingOrdersPageViewModel>();
        containerRegistry.RegisterForNavigation<WalkByMassiveWorkForceDataReadingOrderPage, WalkByMassiveWorkForceDataReadingOrderPageViewModel>();
        containerRegistry.RegisterForNavigation<WalkByWorkForceActivityListPage, WalkByWorkForceActivityListPageViewModel>();

        containerRegistry.RegisterForNavigation<WalkByStandAlonePage, WalkByStandAloneViewModel>();

        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRInstallationPage, ElectricSMPRViewModels.SMPRInstallationPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPREmergencySubstitutionPage, ElectricSMPRViewModels.SMPREmergencySubstitutionPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRSupplyActivationPage, ElectricSMPRViewModels.SMPRSupplyActivationPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRReprogrammingPage, ElectricSMPRViewModels.SMPRReprogrammingPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRTariffReprogrammingPage, ElectricSMPRViewModels.SMPRTariffReprogrammingPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRDisplayReprogrammingPage, ElectricSMPRViewModels.SMPRDisplayReprogrammingPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRLanguageReprogrammingPage, ElectricSMPRViewModels.SMPRLanguageReprogrammingViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRSupplyActivationPostArrearagePage, ElectricSMPRViewModels.SMPRSupplyActivationPostArrearageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRSupplyDisconnectionPage, ElectricSMPRViewModels.SMPRSupplyDisconnectionPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRSupplyDisconnectionForArrearagePage, ElectricSMPRViewModels.SMPRSupplyDisconnectionForArrearageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRContractDataVariationsPage, ElectricSMPRViewModels.SMPRContractDataVariationsPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRSupplyReductionForArrearagePage, ElectricSMPRViewModels.SMPRSupplyReductionForArrearagePageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRRemovalPage, ElectricSMPRViewModels.SMPRRemovalPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRDataReadingsPage, ElectricSMPRViewModels.SMPRDataReadingPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRCurrentPeriodReadingsPage, ElectricSMPRViewModels.SMPRCurrentPeriodReadingsPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRPreviousPeriodReadingsPage, ElectricSMPRViewModels.SMPRPreviousPeriodReadingsPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRAccountTransferPage, ElectricSMPRViewModels.SMPRAccountTransferPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.SMPRDiagnosticsResetPage, ElectricSMPRViewModels.SMPRDiagnosticsResetViewModel>();

        containerRegistry.RegisterForNavigation<GasViews.GasNewInstallationForMeterPage, GasNewInstallationForMeterPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectriGMEViews.GMEInstallationPage, ElectricGMEViewModels.GMEInstallationPageViewModel>();
        containerRegistry.RegisterForNavigation<GasViews.GasCommunicationManagementForMeterPage, GasCommunicationManagementForMeterPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectriGMEViews.GMECommunicationManagementPage, ElectricGMEViewModels.GMECommunicationManagementPageViewModel>();
        containerRegistry.RegisterForNavigation<GasViews.GasFirmwareUpdateForMeterPage, GasFirmwareUpdateForMeterPageViewModel>();
        containerRegistry.RegisterForNavigation<GasViews.GasFirmwareUpdateForCtrPage, GasFirmwareUpdateForCtrPageViewModel>();
        containerRegistry.RegisterForNavigation<Views.Devices.DataArchive.DataArchiveGroupedByModelAndSerialNumberPage, DataArchiveGroupedByModelAndSerialNumberPageViewModel>();
        containerRegistry.RegisterForNavigation<Views.Devices.DataArchive.DataArchiveGroupedByModelAndSerialNumberAndKindPage, DataArchiveGroupedByModelAndSerialNumberAndKindPageViewModel>();
        containerRegistry.RegisterForNavigation<Views.Devices.DataArchive.DataArchiveModelAndSerialNumberAndKindPage, DataArchiveModelAndSerialNumberAndKindPageViewModel>();
        containerRegistry.RegisterForNavigation<GasViews.GasDiagnosticsResetForMeterPage, GasDiagnosticsResetForMeterPageViewModel>();
        containerRegistry.RegisterForNavigation<GasViews.GasAdvancedSettingsForMeterPage, GasAdvancedSettingsForMeterPageViewModel>();
        containerRegistry.RegisterForNavigation<GasViews.GasVolumesAlignmentForMeterPage, GasVolumesAlignmentForMeterPageViewModel>();

        containerRegistry.RegisterForNavigation<GasViews.GasDataReadingsPage, GasHistoricalDataPageViewModel>();

        containerRegistry.RegisterForNavigation<GasViews.GasTotalizersReadingsPage, GasTotalizersReadingsPageViewModel>();

        containerRegistry.RegisterForNavigation<GasViews.GasValveConfigurationForMeterPage, GasValveConfigurationForMeterPageViewModel>();
        containerRegistry.RegisterForNavigation<GasViews.GasValveLeakageTestForMeterPage, GasValveLeakageTestForMeterPageViewModel>();

        containerRegistry.RegisterForNavigation<GasViews.GasBatteryChangeForMeterPage, GasBatteryChangeForMeterPageViewModel>();
        containerRegistry.RegisterForNavigation<GasViews.GasBatteryChangeForCtrMeterPage, GasBatteryChangeForCtrPageViewModel>();

        containerRegistry.RegisterForNavigation<GasViews.GasAlarmMaskConfigurationForMeterPage, GasAlarmMaskConfigurationForMeterPageViewModel>();

        containerRegistry.RegisterForNavigation<MultiServiceEventsPage, MultiServiceEventsPageViewModel>();

        containerRegistry.RegisterForNavigation<DataReadingsMeterViews.GasDailyLoadProfilePage, GasDailyLoadProfilePageViewModel>();
        containerRegistry.RegisterForNavigation<DataReadingsMeterViews.GasDailyTotalizerTemplateFiorentiniSsmIcon250LtePage, GasDailyLoadProfileSSMIcon250LtePageViewModel>();
        containerRegistry.RegisterForNavigation<DataReadingsMeterViews.GasHourlyTracePage, GasHourlyTracePageViewModel>();

        containerRegistry.RegisterForNavigation<ElectriGMEViews.GMEEnergyTracePage, ElectricGMEViewModels.GMEEnergyTracePageViewModel>();
        containerRegistry.RegisterForNavigation<ElectriGMEViews.GMEEnergyBillingPeriodTotalizerPage, ElectricGMEViewModels.GMEEnergyBillingPeriodTotalizerPageViewModel>();

        containerRegistry.RegisterForNavigation<ElectriGMEViews.GMEDataReadingsPage, ElectricGMEViewModels.GMEDataReadingPageViewModel>();

        containerRegistry.RegisterForNavigation<DeviceActivityResultPage, TMDeviceActivityResultPageViewModel>();
        containerRegistry.RegisterForNavigation<ElectricSMPRViews.WorkForceActivities.SMPRWorkForceActivitiesPage, ElectricSMPRViewModels.WorkForceActivities.SMPRWorkForceActivitiesPageViewModel>();

        containerRegistry.RegisterForNavigation<GasViews.GasClockSynchronizationPage, GasClockSynchronizationPageViewModel>();

        containerRegistry.RegisterForNavigation<WaterViews.WaterValveConfigurationPage, WaterViewModels.WaterValveConfigurationPageViewModel>();
        containerRegistry.RegisterForNavigation<WaterViews.WaterNewInstallationPage, WaterViewModels.WaterNewInstallationPageViewModel>();
        containerRegistry.RegisterForNavigation<WaterViews.WaterDiagnosticsResetPage, WaterViewModels.WaterDiagnosticsResetPageViewModel>();
        containerRegistry.RegisterForNavigation<WaterViews.WaterCommunicationManagementPage, WaterViewModels.WaterCommunicationManagementPageViewModel>();

#if DEBUG_TEST_FEATURES
        containerRegistry.RegisterForNavigation<DebugTSMLPage, DebugTSMLPageViewModel>();
        containerRegistry.RegisterForNavigation<DebugAppConfigurationPage, DebugAppConfigurationPageViewModel>();
        containerRegistry.RegisterDialog<ElectricSMPRViews.SMPRSimulationDialog, ElectricSMPRViewModels.Simulation.SMPRSimulationViewModel>();
#endif
        containerRegistry.RegisterDialog<GasBatteryRemainingForItronCorusPage, GasBatteryRemainingForItronCorusPageViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWSwitchProgItronCorusDialog, GasSigilloHWSwitchProgItronCorusDialogViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWSwitch11FiorentiniExplorerMiniDialog, GasSigilloHWSwitch11FiorentiniExplorerMiniDialogViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWSwitchProgFiorentiniExplorerMiniForVmDialog, GasSigilloHWSwitchProgFiorentiniExplorerMiniForVmDialogViewModel>();
        containerRegistry.RegisterDialog<GasViews.Communication.GasSacCommunicationTestForItronCorusDialog, GasViewModels.Communication.GasSacCommunicationTestForItronCorusDialogViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWSwitchProgTecnosystemPitagoraDialog, GasSigilloHWSwitchProgTecnosystemPitagoraDialogViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWSwitch11FiorentiniExplorerPlusDialog, GasSigilloHWSwitch11FiorentiniExplorerPlusDialogViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWSwitchProgFiorentiniExplorerPlusForVmDialog, GasSigilloHWSwitchProgFiorentiniExplorerPlusForVmDialogViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWEcorDialog, GasSigilloHWEcorDialogViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWSwitchServizioCPLEcor3Dialog, GasSigilloHWSwitchServizioCPLEcor3DialogViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWSwitchProgMetrixMX3000Dialog, GasSigilloHWSwitchProgMetrixMX3000DialogViewModel>();
        containerRegistry.RegisterDialog<GasShowSigilloHWSwitchProgFastModusDialog, GasShowSigilloHWSwitchProgFastModusDialogViewModel>();

        containerRegistry.RegisterForNavigation<GasViews.Gateway.GatewayEnrollingDetectedListPage, GasViewModels.Gateway.DataReadings.GatewayEnrollingDetectedListPageViewModel>();
        containerRegistry.RegisterForNavigation<GasViews.Gateway.GatewayDataReadingsPage, GasViewModels.Gateway.GatewayHistoricalDataPageViewModel>();
        containerRegistry.RegisterDialog<GasSigilloHWSwitchProgDedImpFcDialog, GasSigilloHWSwitchProgDedImpFcDialogViewModel>();
    }

    protected override void ConfigureResources(ResourceDictionary resources)
    {
        base.ConfigureResources(resources);

        resources.Add(new Core.ResourceDictionaries.Colors());
        resources.Add(new Core.ResourceDictionaries.Converters());
        resources.Add(new Core.ResourceDictionaries.Styles());
        resources.Add(new ResourceDictionaries.AppStyles());
    }
}