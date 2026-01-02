using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.Services.Web;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMEMDMCommunicationTestDialogViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GMEMDMCommunicationTestDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            StartCommand = new TrnTaskDelegateCommand(ExecuteStartAsyncCommand);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                Title = "CommunicationTest".GetClientResource();

                DialogCanBeCanceled = true;
                LoadDemographicsData();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationForRemoteReadingId(this);
            Rules.AddValidationForSelectedHesPlugin(this);
            Rules.AddValidationForCommunicationTypes(this);
            Rules.AddValidationForMDMCommunicationTestGPRS(this);
            Rules.AddValidationForMDMCommunicationTestGSMOrAccessServer(this);
        }

        private void LoadDemographicsData()
        {
            HesProtocolCodes = new TrnUIObservableCollection<string>();
            HesPlugins = new TrnUIObservableCollection<string>();
            CommunicationTypes = new TrnUIObservableCollection<CommunicationType?>();
        }

        public override async void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnDialogOpened(parameters);

                LoadHesProtocolCodesIfNeeded();

                await LoadHesPluginsAsync(CancellationToken.None);
                LoadCommunicationTypes();

                await StartInvokeOnMainThreadAsync(Bind);
                Validate();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void LoadHesProtocolCodesIfNeeded()
        {
            IsHesProtocolCodesVisible = UnitOfWork.Context.Stage.Device.Model.Kind == DeviceModelKind.LandisGyrZmdDlms;

            if (IsHesProtocolCodesVisible)
            {
                HesProtocolCodes.Add(null, string.Empty);
                HesProtocolCodes.Add(nameof(Costruttore.LANDISGYR), Costruttore.LANDISGYR.ToString());
                HesProtocolCodes.Add(nameof(Costruttore.LANDISGYR_IEC62056), Costruttore.LANDISGYR_IEC62056.ToString());

                SelectedHesProtocolCode = HesProtocolCodes.FirstOrDefault(x => x.Description == Costruttore.LANDISGYR.ToString());
            }
        }

        private async Task LoadHesPluginsAsync(CancellationToken cancellationToken)
        {
            try
            {
                string companyId = UnitOfWork.Context.User.CompanyId;

                IEnumerable<DbHesPlugin> hesPlugins;

                using (UnitOfWork.HoldConnection())
                {
                    hesPlugins = await UnitOfWork.DbService.SearchHesPluginsAsync(companyId, cancellationToken);
                }

                await StartInvokeOnMainThreadAsync(() =>
                {
                    HesPlugins.Add(null, string.Empty);

                    foreach (var hesPlugin in hesPlugins)
                    {
                        HesPlugins.Add(hesPlugin.Id, hesPlugin.Value);
                    }
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void Bind()
        {
            BindRemoteReading();

            var hasSingleHesPlugin = HasItemsSingleItem(HesPlugins);
            if (hasSingleHesPlugin)
                SelectedHesPlugin = HesPlugins.FirstOrDefault(x => !x.Value.IsNullOrWhiteSpace());
            IsHesPluginsEditable = !hasSingleHesPlugin;

            var hasSingleCommunicationType = HasItemsSingleItem(CommunicationTypes);
            if (hasSingleCommunicationType)
                SelectedCommunicationType = CommunicationTypes.FirstOrDefault(x => x.Value is not null);
            IsCommunicationTypesEditable = !hasSingleCommunicationType;
        }

        private void BindRemoteReading()
        {
            var device = UnitOfWork.Context.Stage.Device;

            if (IsHesProtocolCodesVisible
                && SelectedHesProtocolCode?.Description == Costruttore.LANDISGYR_IEC62056.ToString())
            {
                RemoteReadingId = MdmWebApiMappingHelper.LandisGYRZMDSerialNumberToRemoteReadingIdWithLANDISGYR_IEC62056Protocol(device.SerialNumber.Value);
            }
            else
                RemoteReadingId = MdmWebApiMappingHelper.DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(device.SerialNumber.Value,device.SupplyPointCode?.Value, device.Model);
        }

        private bool HasItemsSingleItem<T>(TrnUIObservableCollection<T> items)
        {
            return items.Skip(1).Count() == 1;
        }

        private void LoadCommunicationTypes()
        {
            CommunicationTypes.Add(null, string.Empty);

            IDeviceModel model = UnitOfWork.Context.Stage.Device.Model;

            if (UIDeviceRules.IsMDMCommunicationTestGPRS(model))
                CommunicationTypes.Add(CommunicationType.GPRS, ClientResources.GetLocalizedDBDescription(CommunicationType.GPRS));

            if (UIDeviceRules.IsMDMCommunicationTestGSM(model))
                CommunicationTypes.Add(CommunicationType.GSM, ClientResources.GetLocalizedDBDescription(CommunicationType.GSM));

            if (UIDeviceRules.IsMDMCommunicationTestAccessServer(model))
                CommunicationTypes.Add(CommunicationType.AccessServer, ClientResources.GetLocalizedDBDescription(CommunicationType.AccessServer));
        }

        private async Task ExecuteStartAsyncCommand()
        {
            try
            {
                if (Validate())
                {
                    //await 
                    ITMDevice device = UnitOfWork.Context.Stage.Device;
                    DeviceCommunicationTestRequestV1 request = new DeviceCommunicationTestRequestV1
                    {
                        CompanyId = UnitOfWork.Context.User.CompanyId,
                        HesPluginId = SelectedHesPlugin.Value,
                        HesProtocolCode = IsHesProtocolCodesVisible ? SelectedHesProtocolCode.Description : device.Model.HesProtocolCode,
                        RemoteReadingId = RemoteReadingId,
                        Mode = GetOutboundCallCommunicationMode(SelectedCommunicationType.Value),
                        DeviceNetworkAddress = ShowGprsView ? $"{IpAddress}:{Port}" : null,
                        DevicePhoneNumber = ShowGsmOrAccessServerView ? PhoneNumber : null,
                        DeviceSecurityKey = DeviceSecurityKey,
                        ApplyDeviceClockSynchronizationStrategy = null,
                        PhysicalAddress = PhysicalAddress,
                    };

                    var taskDeviceCommunicationWithMdm = new DeviceCommunicationTestWithMdmServiceTask(Title, UnitOfWork, request);
                    var result = await Navigation.ShowProgressAsync(taskDeviceCommunicationWithMdm, UnitOfWork);

                    if ((!result?.Canceled ?? false) && result?.Exception is not null)
                        throw result.Exception;

                    var outcome = result?.Outcome ?? new DeviceCommunicationTestDetailOutcome(MdmDeviceCommunicationTestStatus.Pending);
                    await ShowDeviceCommunicationTestResultDialogAsync(outcome);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private MdmOutboundCallCommunicationMode GetOutboundCallCommunicationMode(CommunicationType? communicationType)
        {
            return communicationType switch
            {
                CommunicationType.GPRS => MdmOutboundCallCommunicationMode.GPRS,
                CommunicationType.GSM => MdmOutboundCallCommunicationMode.GSM,
                CommunicationType.AccessServer => MdmOutboundCallCommunicationMode.AccessServer,
                _ => throw new ArgumentException(nameof(CommunicationType))
            };
        }

        private async Task ShowDeviceCommunicationTestResultDialogAsync(DeviceCommunicationTestDetailOutcome outcome)
        {
            try
            {
                await Navigation.ShowDeviceCommunicationTestResultDialogAsync(outcome);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private string _remoteReadingId;
        public string RemoteReadingId
        {
            get => _remoteReadingId;
            set => SetProperty(ref _remoteReadingId, value);
        }

        private bool _isHesProtocolCodesVisible = false;
        public bool IsHesProtocolCodesVisible
        {
            get => _isHesProtocolCodesVisible;
            set
            {
                SetProperty(ref _isHesProtocolCodesVisible, value);
                RaisePropertyChanged(nameof(IsHesProtocolCodesVisible));
            }
        }

        private TrnUIObservableCollection<string> _hesProtocolCodes;
        public TrnUIObservableCollection<string> HesProtocolCodes
        {
            get => _hesProtocolCodes;
            set => SetProperty(ref _hesProtocolCodes, value);
        }

        private TrnUIValue<string> _selectedHesProtocolCode;
        public TrnUIValue<string> SelectedHesProtocolCode
        {
            get => _selectedHesProtocolCode;
            set
            {
                SetProperty(ref _selectedHesProtocolCode, value);
                RaisePropertyChanged(nameof(SelectedHesProtocolCode));
                OnSelectedHesProtocolCodeChanged();
            }
        }

        private void OnSelectedHesProtocolCodeChanged()
        {
            BindRemoteReading();
        }

        private bool _isHesPluginsEditable = false;
        public bool IsHesPluginsEditable
        {
            get => _isHesPluginsEditable;
            set
            {
                SetProperty(ref _isHesPluginsEditable, value);
                RaisePropertyChanged(nameof(IsHesPluginsEditable));
            }
        }

        private TrnUIObservableCollection<string> _hesPlugins;
        public TrnUIObservableCollection<string> HesPlugins
        {
            get => _hesPlugins;
            set => SetProperty(ref _hesPlugins, value);
        }

        private TrnUIValue<string> _selectedHesPlugin;
        public TrnUIValue<string> SelectedHesPlugin
        {
            get => _selectedHesPlugin;
            set
            {
                SetProperty(ref _selectedHesPlugin, value);
                RaisePropertyChanged(nameof(SelectedHesPlugin));
            }
        }

        private bool _isCommunicationTypesEditable = false;
        public bool IsCommunicationTypesEditable
        {
            get => _isCommunicationTypesEditable;
            set
            {
                SetProperty(ref _isCommunicationTypesEditable, value);
                RaisePropertyChanged(nameof(IsCommunicationTypesEditable));
            }
        }

        private TrnUIObservableCollection<CommunicationType?> _communicationTypes;
        public TrnUIObservableCollection<CommunicationType?> CommunicationTypes
        {
            get => _communicationTypes;
            set => SetProperty(ref _communicationTypes, value);
        }

        private TrnUIValue<CommunicationType?> _selectedCommunicationType;
        public TrnUIValue<CommunicationType?> SelectedCommunicationType
        {
            get => _selectedCommunicationType;
            set
            {
                SetProperty(ref _selectedCommunicationType, value);
                RaisePropertyChanged(nameof(SelectedCommunicationType));
                OnSelectedCommunicationTypeChanged();
            }
        }

        private void OnSelectedCommunicationTypeChanged()
        {
            ShowGprsView = SelectedCommunicationType?.Value == CommunicationType.GPRS;
            ShowGsmOrAccessServerView = SelectedCommunicationType?.Value == CommunicationType.GSM
                || SelectedCommunicationType?.Value == CommunicationType.AccessServer;
        }

        private bool _showGprsView;
        public bool ShowGprsView
        {
            get => _showGprsView;
            set
            {
                SetProperty(ref _showGprsView, value);
                RaisePropertyChanged(nameof(IpAddress));
                RaisePropertyChanged(nameof(Port));
            }
        }

        private bool _showGsmOrAccessServerView;
        public bool ShowGsmOrAccessServerView
        {
            get => _showGsmOrAccessServerView;
            set
            {
                SetProperty(ref _showGsmOrAccessServerView, value);
                RaisePropertyChanged(nameof(PhoneNumber));
            }
        }

        private string _ipAddress;
        public string IpAddress
        {
            get => _ipAddress;
            set
            {
                SetProperty(ref _ipAddress, value);
                RaisePropertyChanged(nameof(IpAddress));
            }
        }

        private string _port;
        public string Port
        {
            get => _port;
            set
            {
                SetProperty(ref _port, value);
                RaisePropertyChanged(nameof(Port));
            }
        }

        private string _phoneNumber;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                SetProperty(ref _phoneNumber, value);
                RaisePropertyChanged(nameof(PhoneNumber));
            }
        }

        private string _physicalAddress;
        public string PhysicalAddress
        {
            get => _physicalAddress;
            set => SetProperty(ref _physicalAddress, value);
        }

        private string _deviceSecurityKey;
        public string DeviceSecurityKey
        {
            get => _deviceSecurityKey;
            set => SetProperty(ref _deviceSecurityKey, value);
        }

        public TrnTaskDelegateCommand StartCommand { get; private set; }
    }
}
