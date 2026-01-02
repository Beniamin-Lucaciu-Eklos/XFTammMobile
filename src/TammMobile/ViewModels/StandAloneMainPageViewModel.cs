using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Events;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.ViewModels.Devices;
using TammMobile.ViewModels.Devices.Activities;
using TammMobile.ViewModels.Devices.Electric.GME;
using TammMobile.ViewModels.Devices.Gas;
using TammMobile.ViewModels.Devices.Gas.Gateway;
using TammMobile.ViewModels.Devices.Water.Configurator;
using TammMobile.Views.Devices;
using TammMobile.Views.Devices.Electric.SMPR;
using TammMobile.Views.Devices.Gas;
using TammMobile.Views.Devices.Gas.Gateway;
using TammMobile.Views.Devices.Water.Configurator;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.ViewModels
{
    public class StandAloneMainPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public StandAloneMainPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            PendingActivityInfo = new PendingActivityInProgressInfoViewModel(Navigation, uowFactory);

            ShowOperationCommand = new TrnTaskDelegateCommand<StandAloneActivity>(x => ShowOperationAsync(x));
            SelectModelCommand = new TrnTaskDelegateCommand(SelectModelAndIdentifyAsync);
            ProceedCommand = new TrnTaskDelegateCommand(ProceedAsync);
            RefreshDeviceContentCommand = new TrnTaskDelegateCommand(ManageRefreshNeedAsync);

            //TMBL [DataArchive]
            TMContentEvent.ResolveAndSubscribeAsync(async payload =>
            {
                if (payload.TargetContent == TMContentEvent.DataArchiveGroupedByModelAndSerialNumberTargetContent && payload.NavigationRequested)
                    await NavigateToDataArchiveAsync();
            });
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            InitializeDeviceMain(parameters);

            InitializeDeviceReadings(parameters);
        }

        private void InitializeDeviceReadings(ITrnNavigationParameters parameters)
        {
            var newParameters = new TrnViewParameters(parameters);

            var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();

            //TMBL [DATI_ISOLA]: splittare analogamente ai GME in GasCurrentSessionDownloadedDataPageViewModel e GasDataReadingsPageViewModel
            GasDeviceReadings = new GasHistoricalDataPageViewModel(Navigation, uowFactory);
            GasDeviceReadings.Initialize(newParameters);

            GMEDeviceReadings = new GMECurrentSessionDownloadedDataPageViewModel(Navigation, uowFactory);
            GMEDeviceReadings.Initialize(newParameters);

            GatewayDeviceReadings = new GatewayHistoricalDataPageViewModel(Navigation, uowFactory);
            GatewayDeviceReadings.Initialize(newParameters);
        }

        private void InitializeDeviceMain(ITrnNavigationParameters parameters)
        {
            var newParameters = new TrnViewParameters(parameters);

            var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();

            DeviceMain = new DeviceMainContentViewModel(Navigation, uowFactory);
            DeviceMain.Initialize(newParameters);

            DiagnosticGMEMeter = new GMEDiagnosticViewModel(Navigation, uowFactory);
            DiagnosticGMEMeter.Initialize(newParameters);

            DiagnosticWater = new WaterDiagnosticViewModel(Navigation, uowFactory);
            DiagnosticWater.Initialize(newParameters);

            DiagnosticGateway = new GatewayDeviceMainContentViewModel(Navigation, uowFactory);
            DiagnosticGateway.Initialize(newParameters);
        }

        //TMBL Nav MainPage
        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedTo(parameters);

                IsArchiveTabSelected = parameters.TryGetValue<bool>(nameof(IsArchiveTabSelected));

                if (UnitOfWork.Context.Stage.Device.Model.IsDefined
                        && UIDeviceRules.IsPendingActivityCountdownSupported(UnitOfWork.Context.Stage.Device.Model))
                {
                    await PendingActivityInfo.StartPendingCountdownIfNeeded(parameters);
                    RaisePropertyChanged(nameof(PendingActivityInfo));
                }

                await BindAsync();

                Validate();

                if (!UnitOfWork.Context.Stage.Device.Model.IsDefined)
                {
                    await StartInvokeOnMainThreadAsync(() => SelectModelAndIdentifyAsync());
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        protected override void OnNavigatedFrom(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedFrom(parameters);

            if (UnitOfWork.Context.Stage.Device.Model.IsDefined && UIDeviceRules.IsPendingActivityCountdownSupported(UnitOfWork.Context.Stage.Device.Model))
            {
                PendingActivityInfo.AddPendingActivityProgressParamsToNavigationParams(parameters);
            }
        }

        protected Task ManageRefreshNeedAsync()
        {
            return GetDeviceMainViewModelByStage().OnNotifyDeviceRefreshContentRequest();
        }

        //TODO [CR] Add BindByStageAsync
        private async Task BindAsync()
        {
            await GetDeviceMainViewModelByStage().OnBindAsync();

            BindActivityItems();

            await BindDeviceReadingsAsync();
        }

        private void BindActivityItems()
        {
            var operations = new ObservableCollection<StandAloneActivity>();
            var stageKind = UnitOfWork.Context.Stage.Kind;
            var gasDeviceKind = UnitOfWork.Context.Stage.Device.Model.DeviceKind;

            switch (stageKind)
            {
                case TMStageKind.ElectricBTStandalone:
                    {
                        operations = BuildElectricBTStandaloneActivityItems();
                    }
                    break;

                case TMStageKind.WaterConfigurator:
                    {
                        operations = BuildWaterConfiguratorActivityItems();
                    }
                    break;

                case TMStageKind.GMEStandalone:
                    {
                        operations = BuildGMEStandaloneActivityItems();
                    }
                    break;

                case TMStageKind.GasStandalone:
                    {
                        if (gasDeviceKind is not TammMobileDeviceKind.Gateway)
                            operations = BuildGasStandaloneMeterActivityItems();
                        else
                            operations = BuildGasStandaloneGatewayActivityItems();
                    }
                    break;
            }

            Operations = operations;
            RaisePropertyChanged(nameof(Operations));
        }

        private bool IsActivitySupportedAndAllowed(DeviceActivityCode activityCode, string swFeatureForActivity, string mandatoryModuleCode = null)
        {
            var model = UnitOfWork.Context.Stage.Device.Model;
            var companyId = UnitOfWork.Context.User.CompanyId;
            var swFeatures = UnitOfWork.Context.User.SwFeatureCodes;
            var softwareSettings = UnitOfWork.Context.Application.SoftwareOptions;

            if (!mandatoryModuleCode.IsNullOrWhiteSpace() && !softwareSettings.IsEnabled(companyId, mandatoryModuleCode))
                return false;

            return model.SupportsActivityCode(activityCode)
                   && SoftwareFeaturesHelper.IsAuthorized(swFeatureForActivity, companyId, swFeatures, softwareSettings);
        }

        private ObservableCollection<StandAloneActivity> BuildElectricBTStandaloneActivityItems()
        {
            var items = new ObservableCollection<StandAloneActivity>();

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.Installation, TMSwFeatureCodes.StandAloneEnelMeter_Menu_Installation_XMB3))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.Installation,
                            "Devices_Enel_SMPR_InstallationPageTitle".GetClientResource(),
                            nameof(SMPRInstallationPage),
                            TrnIconFont.Star));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.Removal, TMSwFeatureCodes.StandAloneEnelMeter_Menu_Removal_XMB4))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.Removal,
                            "Devices_Enel_SMPR_RemovalPageTitle".GetClientResource(),
                            nameof(SMPRRemovalPage),
                            TrnIconFont.Remove));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.SupplyActivation, TMSwFeatureCodes.StandAloneEnelMeter_Menu_SupplyActivation_XMBB))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.SupplyActivation,
                            "Devices_Enel_SMPR_SupplyActivationPageTitle".GetClientResource(),
                            nameof(SMPRSupplyActivationPage),
                            TrnIconFont.PlayArrow));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.SupplyActivationPostArrearage, TMSwFeatureCodes.StandAloneEnelMeter_Menu_SupplyActivationPostArrearage_XMB6))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.SupplyActivationPostArrearage,
                                "Devices_Enel_SMPR_SupplyActivationPostArrearagePageTitle".GetClientResource(),
                                nameof(SMPRSupplyActivationPostArrearagePage),
                                TrnIconFont.PlayArrow));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.SupplyReductionForArrearage, TMSwFeatureCodes.StandAloneEnelMeter_Menu_SupplyReductionForArrearage_XMB8))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.SupplyReductionForArrearage,
                                "Devices_Enel_SMPR_SupplyReductionForArrearagePageTitle".GetClientResource(),
                                nameof(SMPRSupplyReductionForArrearagePage),
                                TrnIconFont.ArrowDropDown));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.SupplyDisconnection, TMSwFeatureCodes.StandAloneEnelMeter_Menu_SupplyDisconnection_XMB7))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.SupplyDisconnection,
                                "Devices_Enel_SMPR_SupplyDisconnectionPageTitle".GetClientResource(),
                                nameof(SMPRSupplyDisconnectionPage),
                                TrnIconFont.Pause));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.SupplyDisconnectionForArrearage, TMSwFeatureCodes.StandAloneEnelMeter_Menu_SupplyDisconnectionForArrearage_XMB9))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.SupplyDisconnectionForArrearage,
                                "Devices_Enel_SMPR_SupplyDisconnectionForArrearagePageTitle".GetClientResource(),
                                nameof(SMPRSupplyDisconnectionForArrearagePage),
                                TrnIconFont.Pause));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.Reprogramming, TMSwFeatureCodes.StandAloneEnelMeter_Menu_Reprogramming_XMBA))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.Reprogramming,
                                "Devices_Enel_SMPR_ReprogrammingPageTitle".GetClientResource(),
                                nameof(SMPRReprogrammingPage),
                                TrnIconFont.Settings));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.TariffReprogramming, TMSwFeatureCodes.StandAloneEnelMeter_Menu_TariffReprogramming_XMBE))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.TariffReprogramming,
                                "Devices_Enel_SMPR_TariffReprogrammingPageTitle".GetClientResource(),
                                nameof(SMPRTariffReprogrammingPage),
                                TrnIconFont.Settings));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.DisplayReprogramming, TMSwFeatureCodes.StandAloneEnelMeter_Menu_DisplayReprogramming_XMBD))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.DisplayReprogramming,
                                "Devices_Enel_SMPR_DisplayReprogrammingPageTitle".GetClientResource(),
                                nameof(SMPRDisplayReprogrammingPage),
                                TrnIconFont.Settings));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.LanguageReprogramming, TMSwFeatureCodes.StandAloneEnelMeter_Menu_LanguageReprogramming_XMBF))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.LanguageReprogramming,
                                "Devices_Enel_SMPR_LanguageReprogrammingPageTitle".GetClientResource(),
                                nameof(SMPRLanguageReprogrammingPage),
                                TrnIconFont.Settings));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.ContractDataVariations, TMSwFeatureCodes.StandAloneEnelMeter_Menu_ContractDataVariations_XMBC))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.ContractDataVariations,
                                "Devices_Enel_SMPR_ContractDataVariationsPageTitle".GetClientResource(),
                                nameof(SMPRContractDataVariationsPage),
                                TrnIconFont.Settings));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.DiagnosticsReset, TMSwFeatureCodes.StandAloneEnelMeter_Menu_DiagnosticsReset_XMB5))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.DiagnosticsReset,
                                "Devices_Enel_SMPR_DiagnosticsResetPageTitle".GetClientResource(),
                                nameof(SMPRDiagnosticsResetPage),
                                TrnIconFont.Remove));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.AccountTransfer, TMSwFeatureCodes.StandAloneEnelMeter_Menu_AccountTransfer_XMB0))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.AccountTransfer,
                                "Devices_Enel_SMPR_AccountTransferPageTitle".GetClientResource(),
                                nameof(SMPRAccountTransferPage),
                                TrnIconFont.TrendingUp));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.DataReadings, TMSwFeatureCodes.StandAloneEnelMeter_Menu_DataReadings_XMB1))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.DataReadings,
                                "Devices_Enel_SMPR_DataReadingsPageTitle".GetClientResource(),
                                nameof(SMPRDataReadingsPage),
                                TrnIconFont.TrendingUp));
            }

            return items;
        }

        private ObservableCollection<StandAloneActivity> BuildGMEStandaloneActivityItems()
        {
            var items = new ObservableCollection<StandAloneActivity>();

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.Installation, TMSwFeatureCodes.StandAloneGMEMeter_Menu_Installation_XMEI))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.Installation,
                                    "InstallationPageTitle".GetClientResource(),
                                    nameof(Views.Devices.Electric.GME.GMEInstallationPage),
                                    TrnIconFont.ElectricMeter));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.CommunicationManagement, TMSwFeatureCodes.StandAloneGMEMeter_Menu_CommunicationManagement_XMEC))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.CommunicationManagement,
                                    "CommunicationManagementPageTitle".GetClientResource(),
                                    nameof(Views.Devices.Electric.GME.GMECommunicationManagementPage),
                                    TrnIconFont.CellTower));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.DataReadings, TMSwFeatureCodes.StandAloneGMEMeter_Menu_DataReadings_XMEL))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.DataReadings,
                                    "DataReadingsPageTitle".GetClientResource(),
                                    nameof(Views.Devices.Electric.GME.GMEDataReadingsPage),
                                    TrnIconFont.EditNote));
            }

            return items;
        }

        private ObservableCollection<StandAloneActivity> BuildWaterConfiguratorActivityItems()
        {
            var items = new ObservableCollection<StandAloneActivity>();

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.Installation, TMSwFeatureCodes.ConfiguratorWaterMeter_Menu_Installation_XMWI))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.Installation,
                                "InstallationPageTitle".GetClientResource(),
                                nameof(WaterNewInstallationPage),
                                TrnIconFont.SwapDrivingAppsWheel));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.CommunicationManagement, TMSwFeatureCodes.ConfiguratorWaterMeter_Menu_CommunicationManagement_XMWC))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.CommunicationManagement,
                                "CommunicationManagementPageTitle".GetClientResource(),
                                nameof(WaterCommunicationManagementPage),
                                TrnIconFont.CellTower));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.DiagnosticsReset, TMSwFeatureCodes.ConfiguratorWaterMeter_Menu_DiagnosticsReset_XMWR))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.DiagnosticsReset,
                                "DiagnosticsResetPageTitle".GetClientResource(),
                                nameof(WaterDiagnosticsResetPage),
                                TrnIconFont.SyncProblem));
            }

            return items;
        }

        private ObservableCollection<StandAloneActivity> BuildGasStandaloneMeterActivityItems()
        {
            var items = new ObservableCollection<StandAloneActivity>();

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.Installation, TMSwFeatureCodes.StandAloneGasMeter_Menu_Installation_XMGI))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.Installation,
                                "InstallationPageTitle".GetClientResource(),
                                nameof(GasNewInstallationForMeterPage),
                                TrnIconFont.GasMeter));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.CommunicationManagement, TMSwFeatureCodes.StandAloneGasMeter_Menu_CommunicationManagement_XMGC))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.CommunicationManagement,
                                "CommunicationManagementPageTitle".GetClientResource(),
                                nameof(GasCommunicationManagementForMeterPage),
                                TrnIconFont.CellTower));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.ValveManagement, TMSwFeatureCodes.StandAloneGasMeter_Menu_ValveManagement_XMGV))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.ValveManagement,
                                "ValveManagementPageTitle".GetClientResource(),
                                nameof(GasValveConfigurationForMeterPage),
                                TrnIconFont.Valve));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.LeakageTest, TMSwFeatureCodes.StandAloneGasMeter_Menu_LeakageTest_XMGT))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.LeakageTest,
                                "LeakageTestPageTitle".GetClientResource(),
                                nameof(GasValveLeakageTestForMeterPage),
                                TrnIconFont.Destruction));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.DiagnosticsReset, TMSwFeatureCodes.StandAloneGasMeter_Menu_DiagnosticsReset_XMGR))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.DiagnosticsReset,
                                "DiagnosticsResetPageTitle".GetClientResource(),
                                nameof(GasDiagnosticsResetForMeterPage),
                                TrnIconFont.SyncProblem));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.DataReadings, TMSwFeatureCodes.StandAloneGasMeter_Menu_DataReadings_XMGL))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.DataReadings,
                                "DataReadingsPageTitle".GetClientResource(),
                                nameof(GasDataReadingsPage),
                                TrnIconFont.EditNote));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.TotalizersReadings,
                                                TMSwFeatureCodes.StandAloneGasMeter_Menu_TotalizersReading_XMG9,
                                                MdmSwSettingConstants.TammMobileModuleCodeForAcquiringReadings269_2022))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.TotalizersReadings,
                                "TotalizersReadingsPageTitle".GetClientResource(),
                                nameof(GasTotalizersReadingsPage),
                                TrnIconFont.EditNote));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.FirmwareUpdate, TMSwFeatureCodes.StandAloneGasMeter_Menu_FirmwareUpdate_XMGW))
            {
                if (UnitOfWork.Context.Stage.Device.Model.Protocol == TammMobileDeviceProtocolKind.Ctr)
                {
                    items.Add(new StandAloneActivity(DeviceActivityCode.FirmwareUpdate,
                                    "FirmwareUpdatePageTitle".GetClientResource(),
                                     nameof(GasFirmwareUpdateForCtrPage),
                                     TrnIconFont.Memory));
                }
                else
                {
                    items.Add(new StandAloneActivity(DeviceActivityCode.FirmwareUpdate,
                                "FirmwareUpdatePageTitle".GetClientResource(),
                                nameof(GasFirmwareUpdateForMeterPage),
                                TrnIconFont.Memory));
                }
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.AlarmManagement, TMSwFeatureCodes.StandAloneGasMeter_Menu_AlarmManagement_XMGA))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.AlarmManagement,
                                "AlarmManagementPageTitle".GetClientResource(),
                                nameof(GasAlarmMaskConfigurationForMeterPage),
                                TrnIconFont.EditNotifications));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.BatteryChange, TMSwFeatureCodes.StandAloneGasMeter_Menu_BatteryChange_XMGB))
            {
                if (UnitOfWork.Context.Stage.Device.Model.Protocol == TammMobileDeviceProtocolKind.Ctr)
                {
                    items.Add(new StandAloneActivity(DeviceActivityCode.BatteryChange,
                                    "BatteryChangePageTitle".GetClientResource(),
                                     nameof(GasBatteryChangeForCtrMeterPage),
                                     TrnIconFont.BatteryAlert));
                }
                else
                {
                    items.Add(new StandAloneActivity(DeviceActivityCode.BatteryChange,
                                    "BatteryChangePageTitle".GetClientResource(),
                                    nameof(GasBatteryChangeForMeterPage),
                                    TrnIconFont.BatteryAlert));
                }
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.AdvancedSettings, TMSwFeatureCodes.StandAloneGasMeter_Menu_AdvancedSettings_XMGZ))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.AdvancedSettings,
                                "AdvancedSettingsPageTitle".GetClientResource(),
                                nameof(GasAdvancedSettingsForMeterPage),
                                TrnIconFont.Manufacturing));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.VolumesAlignment, TMSwFeatureCodes.StandAloneGasMeter_Menu_VolumesAlignment_XMGU))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.VolumesAlignment,
                                "VolumesAlignmentPageTitle".GetClientResource(),
                                nameof(GasVolumesAlignmentForMeterPage),
                                TrnIconFont.Manufacturing));
            }

            return items;
        }

        private ObservableCollection<StandAloneActivity> BuildGasStandaloneGatewayActivityItems()
        {
            var items = new ObservableCollection<StandAloneActivity>();

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.Installation, TMSwFeatureCodes.StandAloneGasMeter_Menu_Installation_XMGI))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.Installation,
                              "InstallationPageTitle".GetClientResource(),
                              nameof(GasNewInstallationForMeterPage),
                              TrnIconFont.GasMeter));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.CommunicationManagement, TMSwFeatureCodes.StandAloneGasMeter_Menu_CommunicationManagement_XMGC))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.CommunicationManagement,
                              "CommunicationManagementPageTitle".GetClientResource(),
                              nameof(GasCommunicationManagementForMeterPage),
                              TrnIconFont.CellTower));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.DiagnosticsReset, TMSwFeatureCodes.StandAloneGasMeter_Menu_DiagnosticsReset_XMGR))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.DiagnosticsReset,
                              "DiagnosticsResetPageTitle".GetClientResource(),
                              nameof(GasDiagnosticsResetForMeterPage),
                              TrnIconFont.SyncProblem));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.DataReadings, TMSwFeatureCodes.StandAloneGasMeter_Menu_DataReadings_XMGL))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.DataReadings,
                              "DataReadingsPageTitle".GetClientResource(),
                              nameof(GatewayDataReadingsPage),
                              TrnIconFont.EditNote));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.FirmwareUpdate, TMSwFeatureCodes.StandAloneGasMeter_Menu_FirmwareUpdate_XMGW))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.FirmwareUpdate,
                              "FirmwareUpdatePageTitle".GetClientResource(),
                              nameof(GasFirmwareUpdateForMeterPage),
                              TrnIconFont.Memory));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.BatteryChange, TMSwFeatureCodes.StandAloneGasMeter_Menu_BatteryChange_XMGB))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.BatteryChange,
                              "BatteryChangePageTitle".GetClientResource(),
                              nameof(GasBatteryChangeForMeterPage),
                              TrnIconFont.BatteryAlert));
            }

            if (IsActivitySupportedAndAllowed(DeviceActivityCode.AdvancedSettings, TMSwFeatureCodes.StandAloneGasMeter_Menu_AdvancedSettings_XMGZ))
            {
                items.Add(new StandAloneActivity(DeviceActivityCode.AdvancedSettings,
                              "AdvancedSettingsPageTitle".GetClientResource(),
                              nameof(GasAdvancedSettingsForMeterPage),
                              TrnIconFont.Manufacturing));
            }

            return items;
        }

        private Task BindDeviceReadingsAsync()
        {
            var stageKind = UnitOfWork.Context.Stage.Kind;
            var gasDeviceKind = UnitOfWork.Context.Stage.Device.Model.DeviceKind;

            return stageKind switch
            {
                TMStageKind.GMEStandalone => GMEDeviceReadings.OnBindAsync(),

                TMStageKind.GasStandalone => gasDeviceKind is not TammMobileDeviceKind.Gateway ? GasDeviceReadings.OnBindAsync() : GatewayDeviceReadings.OnBindAsync(),

                _ => Task.CompletedTask,
            };
        }

        private void BindTabItemSelections()
        {
            bool isEnelSmprDeviceProtocolKind = UnitOfWork.Context.Stage.Device.Model.Protocol == TammMobileDeviceProtocolKind.EnelSmpr;
            IsDeviceMainTabSelected = !isEnelSmprDeviceProtocolKind;
            IsBuildTabSelected = isEnelSmprDeviceProtocolKind;
            IsRefreshDeviceContentVisible = !isEnelSmprDeviceProtocolKind && IsDeviceMainTabSelected;
        }

        //TMBL Device Select Model And Identify
        private async Task SelectModelAndIdentifyAsync()
        {
            try
            {
                using (MaskNavigation())
                {
                    IDeviceIdentity deviceIdentity = new TMDevice("UnitOfWork.Context.Stage.Device", new DeviceModel(), UnitOfWork.Logger);

                    deviceIdentity.Acquire(UnitOfWork.Context.Stage.Device);

                    var currentIdentificationInfo = new DeviceIdentificationInfo(IdentifyReason.Detect, deviceIdentity);

                    var connectorResult = await Navigation.ShowDeviceConnectorDialogAsync(currentIdentificationInfo);

                    //TMBL Device Identify Select Model Outcome
                    if (connectorResult.Outcome is not null)
                    {
                        if (connectorResult.Outcome.DeviceModel.Kind.GetTrnCategory() == DeviceModelCategory.GME.ToString())
                            DeviceMain = _diagnosticGMEMeter;

                        UnitOfWork.Logger.WriteTrace($"Start new stand alone session with model {connectorResult.Outcome.DeviceModel.Kind}", TMLogTag.DeviceActivity);

                        var outcome = await DeviceTasksHelper.IdentifyAndReadDeviceAsync
                        (
                            connectorResult.Outcome,
                            SequenceModelParam.SEQUENCE_DEFAULT,
                            GetDeviceMainViewModelByStage(),
                            UnitOfWork,
                            Navigation,
                            CancellationToken.None
                        );

                        if (outcome.IsSuccess)
                        {
                            await BindAsync();

                            Validate();

                            RaiseViewShouldRefresh();
                        }

                        BindTabItemSelections();
                    }
                }

#if DEBUG_TEST_FEATURES
                //TMBL Navigation Test Features StandAlone
                DeviceActivityCode? activityCode = null;

                var targets = UnitOfWork.Context.Application.DebugOptions.Targets;
                if (targets.GetFlag(Core.Debugging.TMDebugTarget.Installation))
                {
                    activityCode = DeviceActivityCode.Installation;
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.DataReadings))
                {
                    activityCode = DeviceActivityCode.DataReadings;
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.BatteryChange))
                {
                    activityCode = DeviceActivityCode.BatteryChange;
                }

                StandAloneActivity activityItem = System.Linq.Enumerable.FirstOrDefault(Operations, x => x.Code == activityCode);
                if (activityItem is not null)
                {
                    _ = StartInvokeOnMainThreadAsync(async () => await ShowOperationAsync(activityItem));
                    return;
                }
#endif
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
            finally
            {
                HasDeviceModelConnected = UnitOfWork.Context.Stage.Device.Model.IsDefined;
            }
        }

        private async Task ShowOperationAsync(StandAloneActivity operationItem)
        {
            try
            {
                var parameters = new TrnViewParameters();
                await Navigation.NavigateAsync(operationItem.PageName, parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL [DATI_ISOLA] Navigation
        protected async Task NavigateToDataArchiveAsync()
        {
            try
            {
                await Navigation.NavigateToDataArchiveAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task ProceedAsync()
        {
            try
            {
                await Navigation.NavigateAsync(nameof(DeviceActivityResultPage));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        private bool _isDeviceMainTabSelected = false;
        public bool IsDeviceMainTabSelected
        {
            get => _isDeviceMainTabSelected;
            set => SetProperty(ref _isDeviceMainTabSelected, value);
        }

        private bool _hasDeviceModelConnected;
        public bool HasDeviceModelConnected
        {
            get => _hasDeviceModelConnected;
            set => SetProperty(ref _hasDeviceModelConnected, value);
        }

        private bool _isBuildTabSelected;
        public bool IsBuildTabSelected
        {
            get => _isBuildTabSelected;
            set => SetProperty(ref _isBuildTabSelected, value);
        }

        private bool _isArchiveTabSelected;
        public bool IsArchiveTabSelected
        {
            get => _isArchiveTabSelected;
            set => SetProperty(ref _isArchiveTabSelected, value);
        }

        private bool _isRefreshDeviceContentVisible = false;
        public bool IsRefreshDeviceContentVisible
        {
            get => _isRefreshDeviceContentVisible;
            set => SetProperty(ref _isRefreshDeviceContentVisible, value);
        }

        public DeviceMainContentViewModel GetDeviceMainViewModelByStage()
        {
            var stageKind = UnitOfWork.Context.Stage.Kind;
            var gasDeviceKind = UnitOfWork.Context.Stage.Device.Model.DeviceKind;

            switch (stageKind)
            {
                case TMStageKind.GMEStandalone:
                    return DiagnosticGMEMeter;
                case TMStageKind.WaterConfigurator:
                    return DiagnosticWater;
                default:
                    return gasDeviceKind == TammMobileDeviceKind.Gateway ? DiagnosticGateway : DeviceMain;
            }
        }

        private DeviceMainContentViewModel _deviceMain;
        public DeviceMainContentViewModel DeviceMain
        {
            get => _deviceMain;
            set => SetProperty(ref _deviceMain, value);
        }

        private GatewayDeviceMainContentViewModel _diagnosticGateway;
        public GatewayDeviceMainContentViewModel DiagnosticGateway
        {
            get => _diagnosticGateway;
            set => SetProperty(ref _diagnosticGateway, value);
        }

        private GMEDiagnosticViewModel _diagnosticGMEMeter;
        public GMEDiagnosticViewModel DiagnosticGMEMeter
        {
            get => _diagnosticGMEMeter;
            set => SetProperty(ref _diagnosticGMEMeter, value);
        }

        private WaterDiagnosticViewModel _diagnosticWater;
        public WaterDiagnosticViewModel DiagnosticWater
        {
            get => _diagnosticWater;
            set => SetProperty(ref _diagnosticWater, value);
        }

        private GasHistoricalDataPageViewModel _GasDeviceReadings;
        public GasHistoricalDataPageViewModel GasDeviceReadings
        {
            get => _GasDeviceReadings;
            set => SetProperty(ref _GasDeviceReadings, value);
        }

        private GMECurrentSessionDownloadedDataPageViewModel _GMEDeviceReadings;
        public GMECurrentSessionDownloadedDataPageViewModel GMEDeviceReadings
        {
            get => _GMEDeviceReadings;
            set => SetProperty(ref _GMEDeviceReadings, value);
        }

        private GatewayHistoricalDataPageViewModel _GatewayDeviceReadings;
        public GatewayHistoricalDataPageViewModel GatewayDeviceReadings
        {
            get => _GatewayDeviceReadings;
            set => SetProperty(ref _GatewayDeviceReadings, value);
        }

        public ObservableCollection<StandAloneActivity> Operations { get; private set; }

        public PendingActivityInProgressInfoViewModel PendingActivityInfo { get; protected set; }

        public TrnTaskDelegateCommand SelectModelCommand { get; }

        public TrnTaskDelegateCommand<StandAloneActivity> ShowOperationCommand { get; }

        public TrnTaskDelegateCommand ProceedCommand { get; }

        public TrnTaskDelegateCommand RefreshDeviceContentCommand { get; }
    }
}