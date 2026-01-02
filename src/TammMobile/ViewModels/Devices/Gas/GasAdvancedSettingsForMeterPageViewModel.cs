using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasAdvancedSettingsForMeterPageViewModel : DeviceActivityBaseViewModel
    {
        public GasAdvancedSettingsForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.AdvancedSettings)
        {
            CreateCommands();
        }

        private void CreateCommands()
        {
            ShowSigilloHWEcorViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWEcorDialogAsync);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                Title = "AdvancedSettingsPageTitle".GetClientResource();

                var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();
                DeviceSecurityKeysAssociation = new GasDeviceSecurityKeysAssociationViewModel(Navigation, uowFactory, this);

                LoadDemographicsData();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void LoadDemographicsData()
        {
            DeviceStatusEntries = new TrnUIObservableCollection<DeviceStatus>();

            OrphanNetworkStatusModes = ItemsSourceHelper.UIOrphanNetworkStatusModes();
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForSelectedDeviceStatus(nameof(SelectedDeviceStatus), () => SelectedDeviceStatus, Device.Status);

            Rules.AddValidationRulesForSelectedOrphanNetworkStatusMode(nameof(SelectedOrphanNetworkStatusMode), () => SelectedOrphanNetworkStatusMode, () => Device);

            Rules.AddValidationForProverPulsesNumber(nameof(ProverPulsesNumber), () => ProverPulsesNumber, () => Device);
            Rules.AddValidationForProverPulseDuration(nameof(ProverPulseDuration), () => ProverPulseDuration, () => Device);
        }

        protected override async Task BindAsync()
        {
            DeviceStatusEntries.Clear();

            await base.BindAsync();

            using (MaskChanges())
            {
                if (Device.Status.Value != DeviceStatus.InError)
                {
                    var model = Device.Model;
                    bool canBeNotConfigured = model.Supports(TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED);
                    bool canBeMaintenance = model.Supports(TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE);
                    bool canBeNormal = model.Supports(TammDeviceFieldModelParam.UNITS_STATUS_NORMAL);

                    if (canBeNotConfigured && Device.Status.Value == DeviceStatus.NotConfigured)
                    {
                        canBeMaintenance = model.Supports(TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_MAINTENANCE);
                        canBeNormal = model.Supports(TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL);
                    }

                    if (canBeMaintenance && Device.Status.Value == DeviceStatus.Maintenance)
                    {
                        canBeNotConfigured = model.Supports(TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED);
                        canBeNormal = model.Supports(TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL);
                    }

                    if (canBeNormal && Device.Status.Value == DeviceStatus.Normal)
                    {
                        canBeNotConfigured = model.Supports(TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED);
                        canBeMaintenance = model.Supports(TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE);
                    }

                    if (canBeNotConfigured)
                        DeviceStatusEntries.Add(DeviceStatus.NotConfigured, ClientResources.GetLocalizedDBDescription(DeviceStatus.NotConfigured));

                    if (canBeMaintenance)
                        DeviceStatusEntries.Add(DeviceStatus.Maintenance, ClientResources.GetLocalizedDBDescription(DeviceStatus.Maintenance));

                    if (canBeNormal)
                        DeviceStatusEntries.Add(DeviceStatus.Normal, ClientResources.GetLocalizedDBDescription(DeviceStatus.Normal));

                    SelectedDeviceStatus = DeviceStatusEntries.FirstOrDefault(x => x.Value == Device.Status.Value);
                }
                else
                {
                    DeviceStatusEntries.Add(DeviceStatus.InError, ClientResources.GetLocalizedDBDescription(DeviceStatus.InError));

                    SelectedDeviceStatus = DeviceStatusEntries.FirstOrDefault(x => x.Value == DeviceStatus.InError);
                }

                if (Device.PM1NetworkStatus.IsValid)
                {
                    var selectedOrphanNetworkStatusMode = Device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano)
                       ? DLMSPM1OrphanNetworkStatusMode.Active : DLMSPM1OrphanNetworkStatusMode.Inactive;
                    SelectedOrphanNetworkStatusMode = OrphanNetworkStatusModes.FirstOrDefault(x => x.Value == selectedOrphanNetworkStatusMode);
                }
                else
                    SelectedOrphanNetworkStatusMode = null;

                ProverPulsesNumber = Device.ProverPulsesNumber.Value;
                ProverPulseDuration = Device.ProverPulseDuration.Value;
            }

            Validate();
        }

        public override void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
            ITMDevice contextDevice = UnitOfWork.Context.Stage.Device;

            bool cancel = false;

            bool isKeyCNeeded = false;

            if (UIDeviceRules.IsDeviceSecurityKeysChangeSupported(contextDevice.Model))
            {
                isKeyCNeeded |= !DeviceSecurityKeysAssociation.InstallerKey.IsNullOrWhiteSpace();
                isKeyCNeeded |= !DeviceSecurityKeysAssociation.ManagementKey.IsNullOrWhiteSpace();
            }

            if (UIDeviceRules.IsProverPulsesNumberOnlyWithKeyCSupported(contextDevice.Model))
            {
                isKeyCNeeded |= ProverPulsesNumber != contextDevice.ProverPulsesNumber.Value;
            }

            if (UIDeviceRules.IsProverPulseDurationOnlyWithKeyCSupported(contextDevice.Model))
            {
                isKeyCNeeded |= ProverPulseDuration != contextDevice.ProverPulseDuration.Value;
            }

            if (isKeyCNeeded && !Activity.Device.Keys.HasKeyC)
            {
                Navigation.ShowErrorAsync(Resources.Comm.Resources.ErrorAssociationKindForCurrentSettingsOperation).ConfigureAwait(false);

                cancel = true;
            }

            e.Cancel = cancel;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            values.Status.SetValue(SelectedDeviceStatus.Value);

            if (UIDeviceRules.IsPM1OrfanoSupported(Device.Model))
            {
                UniTSPM1NetworkStatusModeFlags orphanFlags = new UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode.Orfano, SelectedOrphanNetworkStatusMode.Value == DLMSPM1OrphanNetworkStatusMode.Active);
                values.PM1NetworkStatus.SetValue(orphanFlags);
            }
            else
                values.PM1NetworkStatus.Invalidate();

            if (UIDeviceRules.IsProverPulsesNumberSupported(Device.Model))
                values.ProverPulsesNumber.SetValue(ProverPulsesNumber.Value);

            if (UIDeviceRules.IsProverPulseDurationSupported(Device.Model))
                values.ProverPulseDuration.SetValue(ProverPulseDuration.Value);

            if (UIDeviceRules.IsDeviceSecurityKeysChangeSupported(Device.Model))
                DeviceSecurityKeysAssociation.OnSetupActivityForWriting(values);
        }

        protected async override Task OnDeviceContentChangedAsync()
        {
            try
            {
                await StartInvokeOnMainThreadAsync(BindAsync);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private TrnUIObservableCollection<DeviceStatus> _deviceStatusEntries;
        public TrnUIObservableCollection<DeviceStatus> DeviceStatusEntries
        {
            get => _deviceStatusEntries;
            set => SetProperty(ref _deviceStatusEntries, value);
        }

        private TrnUIValue<DeviceStatus> _selectedDeviceStatus;
        public TrnUIValue<DeviceStatus> SelectedDeviceStatus
        {
            get => _selectedDeviceStatus;
            set => SetProperty(ref _selectedDeviceStatus, value);
        }

        private TrnUIObservableCollection<DLMSPM1OrphanNetworkStatusMode> _orphanNetworkStatusModes;
        public TrnUIObservableCollection<DLMSPM1OrphanNetworkStatusMode> OrphanNetworkStatusModes
        {
            get => _orphanNetworkStatusModes;
            set => SetProperty(ref _orphanNetworkStatusModes, value);
        }

        private TrnUIValue<DLMSPM1OrphanNetworkStatusMode> _selectedOrphanNetworkStatusMode;
        public TrnUIValue<DLMSPM1OrphanNetworkStatusMode> SelectedOrphanNetworkStatusMode
        {
            get => _selectedOrphanNetworkStatusMode;
            set => SetProperty(ref _selectedOrphanNetworkStatusMode, value);
        }

        private ushort? _proverPulsesNumber;
        public ushort? ProverPulsesNumber
        {
            get => _proverPulsesNumber;
            set
            {
                SetProperty(ref _proverPulsesNumber, value);
                Validate(nameof(ProverPulsesNumber));
            }
        }

        private ushort? _proverPulseDuration;
        public ushort? ProverPulseDuration
        {
            get => _proverPulseDuration;
            set
            {
                SetProperty(ref _proverPulseDuration, value);
                Validate(nameof(ProverPulseDuration));
            }
        }

        public GasDeviceSecurityKeysAssociationViewModel DeviceSecurityKeysAssociation { get; set; }

        public TrnTaskDelegateCommand ShowSigilloHWEcorViewCommand { get; protected set; }
        private async Task ShowSigilloHWEcorDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWEcorDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}