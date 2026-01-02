using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.ViewModels.Devices.DataArchive;
using TammMobile.Views;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.ViewModels
{
    public abstract class HomePageNavigatorViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public HomePageNavigatorViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            DataArchiveSummary = new DataArchiveSummaryViewModel(navigationService, uowFactory, NavigateToDataArchiveAsync);

            CreateCommands();
        }

        private IEnumerable<TrnTaskDelegateCommand> AutomaticExecutableCommands { get; set; }

        private void CreateCommands()
        {
            AutomaticExecutableCommands = new TrnTaskDelegateCommand[]
            {
                ElectricBTStandAloneCommand = new TrnTaskDelegateCommand(NavigateToElectricBTStandAloneAsync, () => IsElectricBTStandAloneVisible),
                ElectricBTBackOfficeCommand = new TrnTaskDelegateCommand(NavigateToElectricBTBackOfficeAsync, () => IsElectricBTBackOfficeVisible),
                ElectricGMEStandAloneCommand = new TrnTaskDelegateCommand(NavigateToElectricGMEStandAloneAsync, () => IsElectricGmeStandAloneVisible),

                GasStandAloneCommand = new TrnTaskDelegateCommand(NavigateToGasStandAloneAsync, () => IsGasStandAloneVisible),

                WaterConfiguratorCommand = new TrnTaskDelegateCommand(NavigateToWaterConfiguratorAsync, () => IsWaterConfiguratorVisible),
                WaterWalkByStandAloneCommand = new TrnTaskDelegateCommand(NavigateToWaterWalkByStandAloneAsync, () => IsWaterWalkByStandAloneVisible),
                WaterWalkByBackOfficeCommand= new TrnTaskDelegateCommand(NavigateToWaterWalkByBackOfficePageAsync, () => IsWaterWalkByBackOfficeVisible),

                DataArchiveSummary.DataArchiveCommand
            };
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            InitializeDataArchiveSummary(parameters);

            AssignUserInformations();
            AssignSectionsVisibility();
        }

        private void InitializeDataArchiveSummary(ITrnNavigationParameters parameters)
        {
            DataArchiveSummary.Initialize(parameters);
        }

        private void AssignUserInformations()
        {
            Company = UnitOfWork.Context.User.Company;
            Name = UnitOfWork.Context.User.Description;
        }

        private void AssignSectionsVisibility()
        {
            var user = UnitOfWork.Context.User;
            var swFeatureCodes = user.SwFeatureCodes;
            var softwareSettings = UnitOfWork.Context.Application.SoftwareOptions;

            bool isWalkByModuleEnabled = softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForRemoteReadingManagementForWalkByDriveByWMBusOMSWaterMeter)
                                                || softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForRemoteReadingOfWMBusOMSWaterMeterInWalkByDriveByOEM);

            IsElectricBTStandAloneVisible = swFeatureCodes.Any(x => x == TMSwFeatureCodes.Main_StandAloneElectricBTMeter_STBS);
            IsElectricGmeStandAloneVisible = swFeatureCodes.Any(x => x == TMSwFeatureCodes.Main_StandAloneElectricGMEMeter_STES);
            IsGasStandAloneVisible = swFeatureCodes.Any(x => x == TMSwFeatureCodes.Main_StandAloneGasMeter_STGS);
            IsElectricBTBackOfficeVisible = swFeatureCodes.Any(x => x == TMSwFeatureCodes.Main_ElectricBTBackOfficeActivity_STWF);
            IsWaterConfiguratorVisible = swFeatureCodes.Any(x => x == TMSwFeatureCodes.Main_ConfiguratorWaterMeter_STHS);
            IsWaterWalkByStandAloneVisible = isWalkByModuleEnabled && swFeatureCodes.Any(x => x == TMSwFeatureCodes.Main_StandAloneWalkByDriveBy_STHW);
            IsWaterWalkByBackOfficeVisible = isWalkByModuleEnabled && false;// swFeatureCodes.Any(x => x == TMSwFeatureCodes.Main_StandAloneWalkByDriveBy_STHW);


            DataArchiveSummary.Enabled = softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForUploadingGasDeviceData)
                || softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForUploadingH2ODeviceData)
                || softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForUploadingEnelDeviceData)
                || softwareSettings.IsEnabled(user.CompanyId, MdmSwSettingConstants.TammMobileModuleCodeForUploadingGmeDeviceData);
        }

        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            if (parameters.ContainsKey(ViewsConstants.CurrentDetailPageKey))
                CurrentPage = (string)parameters[ViewsConstants.CurrentDetailPageKey];

            await StartInvokeOnMainThreadAsync(async () =>
            {
                await DataArchiveSummary.BindAsync();

                var executableCommands = AutomaticExecutableCommands.Where(x => x.CanExecute()).ToList();

                if (executableCommands.Count == 1)
                {
                    executableCommands.First().Execute();
                }
                else
                {
#if DEBUG_TEST_FEATURES
                    //TMBL Navigation Home Debug Target
                    if (Navigation.IsDestinationPage(nameof(HomePage)))
                    {
                        await StartInvokeOnMainThreadAsync(ManageDebugTargetsAsync);
                    }
#endif
                }
            });
        }

#if DEBUG_TEST_FEATURES
        private async Task ManageDebugTargetsAsync()
        {
            var targets = UnitOfWork.Context.Application.DebugOptions.Targets;

            if (targets.Enabled)
            {
                if (targets.GetFlag(Core.Debugging.TMDebugTarget.ElectricBTStandAlone))
                {
                    await NavigateToElectricBTStandAloneAsync();
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.ElectricBTBackOffice))
                {
                    await NavigateToElectricBTBackOfficeAsync();
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.ElectricGMEStandAlone))
                {
                    await NavigateToElectricGMEStandAloneAsync();
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.GasStandAlone))
                {
                    await NavigateToGasStandAloneAsync();
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.WaterConfigurator))
                {
                    await NavigateToWaterConfiguratorAsync();
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.WaterWalkByStandAlone))
                {
                    await NavigateToWaterWalkByStandAloneAsync();
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.WaterWalkByBackOffice))
                {
                    await NavigateToWaterWalkByBackOfficePageAsync();
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.WorkForceActivities))
                {
                    await Navigation.NavigateToWorkForceActivitiesPageAsync();
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.SettingsPage))
                {
                    await Navigation.NavigateToSettingsPageAsync();
                }
                else if (targets.GetFlag(Core.Debugging.TMDebugTarget.DebugPage))
                {
                    await Navigation.NavigateToDebugAppConfigurationPageAsync();
                }
            }
        }
#endif

        private Task NavigateToElectricBTStandAloneAsync()
        {
            UnitOfWork.Context.SwitchStage(TMStageKind.ElectricBTStandalone, TammMobileHandHeldRequestSource.StandAlone);
            return Navigation.NavigateToStandAloneMainPageAsync(true);
        }

        private Task NavigateToElectricBTBackOfficeAsync()
        {
            UnitOfWork.Context.SwitchStage(TMStageKind.ElectricBTBackOffice, TammMobileHandHeldRequestSource.WorkForceOrder);
            return Navigation.NavigateToWorkForceActivitiesPageAsync(true);
        }

        private Task NavigateToElectricGMEStandAloneAsync()
        {
            UnitOfWork.Context.SwitchStage(TMStageKind.GMEStandalone, TammMobileHandHeldRequestSource.StandAlone);
            return Navigation.NavigateToStandAloneMainPageAsync(true);
        }

        private Task NavigateToGasStandAloneAsync()
        {
            UnitOfWork.Context.SwitchStage(TMStageKind.GasStandalone, TammMobileHandHeldRequestSource.StandAlone);
            return Navigation.NavigateToStandAloneMainPageAsync(true);
        }

        protected Task NavigateToWaterConfiguratorAsync()
        {
            UnitOfWork.Context.SwitchStage(TMStageKind.WaterConfigurator, TammMobileHandHeldRequestSource.StandAlone);
            return Navigation.NavigateToStandAloneMainPageAsync(true);
        }

        protected Task NavigateToWaterWalkByStandAloneAsync()
        {
            UnitOfWork.Context.SwitchStage(TMStageKind.WaterWalkByStandalone, TammMobileHandHeldRequestSource.StandAlone);
            return Navigation.NavigateToWaterWalkByStandalonePageAsync(true);
        }

        protected Task NavigateToWaterWalkByBackOfficePageAsync()
        {
            UnitOfWork.Context.SwitchStage(TMStageKind.WaterWalkByBackOffice, TammMobileHandHeldRequestSource.WorkForceOrder);
            return Navigation.NavigateToWaterWalkByBackOfficePageAsync(true);
        }

        //TMBL [DATI_ISOLA] Navigation
        protected abstract Task NavigateToDataArchiveAsync();

        private string _currentPage;
        public string CurrentPage { get => _currentPage; set => SetProperty(ref _currentPage, value); }

        private bool _isMasterPresented;
        public bool IsMasterPresented { get => _isMasterPresented; set => SetProperty(ref _isMasterPresented, value); }

        private string _name;
        public string Name { get => _name; set => SetProperty(ref _name, value); }

        private string _company;
        public string Company { get => _company; set => SetProperty(ref _company, value); }

        public bool IsDeviceGroupElectricalBTVisible
        {
            get => IsElectricBTStandAloneVisible
                || IsElectricBTBackOfficeVisible;
        }

        private bool _isElectricBTStandAloneVisible;
        public bool IsElectricBTStandAloneVisible
        {
            get => _isElectricBTStandAloneVisible;
            set
            {
                SetProperty(ref _isElectricBTStandAloneVisible, value);
                RaisePropertyChanged(nameof(IsDeviceGroupElectricalBTVisible));
                ElectricBTStandAloneCommand?.RaiseCanExecuteChanged();
            }
        }

        private bool _isElectricBTBackOfficeVisible;
        public bool IsElectricBTBackOfficeVisible
        {
            get => _isElectricBTBackOfficeVisible;
            set
            {
                SetProperty(ref _isElectricBTBackOfficeVisible, value);
                RaisePropertyChanged(nameof(IsDeviceGroupElectricalBTVisible));
                ElectricBTBackOfficeCommand?.RaiseCanExecuteChanged();
            }
        }

        private bool _isElectricGmeStandAloneVisible;
        public bool IsElectricGmeStandAloneVisible
        {
            get => _isElectricGmeStandAloneVisible;
            set
            {
                SetProperty(ref _isElectricGmeStandAloneVisible, value);
                ElectricGMEStandAloneCommand?.RaiseCanExecuteChanged();
            }
        }

        private bool _isGasStandAloneVisible;
        public bool IsGasStandAloneVisible
        {
            get => _isGasStandAloneVisible;
            set
            {
                SetProperty(ref _isGasStandAloneVisible, value);
                GasStandAloneCommand?.RaiseCanExecuteChanged();
            }
        }

        public bool IsWaterGroupVisible
        {
            get => _isWaterConfiguratorVisible || _isWaterWalkByStandAloneVisible || _isWaterWalkByBackOfficeVisible;
        }

        private bool _isWaterConfiguratorVisible;
        public bool IsWaterConfiguratorVisible
        {
            get => _isWaterConfiguratorVisible;
            set
            {
                SetProperty(ref _isWaterConfiguratorVisible, value);
                RaisePropertyChanged(nameof(IsWaterGroupVisible));
                WaterConfiguratorCommand?.RaiseCanExecuteChanged();
            }
        }

        private bool _isWaterWalkByStandAloneVisible;
        public bool IsWaterWalkByStandAloneVisible
        {
            get => _isWaterWalkByStandAloneVisible;
            set
            {
                SetProperty(ref _isWaterWalkByStandAloneVisible, value);
                RaisePropertyChanged(nameof(IsWaterGroupVisible));
                WaterWalkByStandAloneCommand?.RaiseCanExecuteChanged();
            }
        }

        private bool _isWaterWalkByBackOfficeVisible;
        public bool IsWaterWalkByBackOfficeVisible
        {
            get => _isWaterWalkByBackOfficeVisible;
            set
            {
                SetProperty(ref _isWaterWalkByBackOfficeVisible, value);
                RaisePropertyChanged(nameof(IsWaterGroupVisible));
                WaterWalkByBackOfficeCommand?.RaiseCanExecuteChanged();
            }
        }

        public DataArchiveSummaryViewModel DataArchiveSummary { get; protected set; }

        public TrnTaskDelegateCommand ElectricBTStandAloneCommand { get; protected set; }
        public TrnTaskDelegateCommand ElectricBTBackOfficeCommand { get; protected set; }
        public TrnTaskDelegateCommand ElectricGMEStandAloneCommand { get; protected set; }
        public TrnTaskDelegateCommand GasStandAloneCommand { get; protected set; }
        public TrnTaskDelegateCommand WaterConfiguratorCommand { get; protected set; }
        public TrnTaskDelegateCommand WaterWalkByStandAloneCommand { get; protected set; }
        public TrnTaskDelegateCommand WaterWalkByBackOfficeCommand { get; protected set; }
    }
}
