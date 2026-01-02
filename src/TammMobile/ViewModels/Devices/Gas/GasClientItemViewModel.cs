using System;
using System.ComponentModel;
using System.Linq;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasClientItemViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private TMDeviceValue<RemoteClient> _originalValue;
        private DeviceActivityBaseViewModel _context;
        private string _parentPropertyName;

        public GasClientItemViewModel(ITrnNavigationService navigationService,
                                        ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                        DeviceActivityBaseViewModel context,
                                        string propertyName)
            : base(navigationService, uowFactory)
        {
            try
            {
                _context = context;
                _parentPropertyName = propertyName;
                Initialize();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }
        }

        private void Initialize()
        {
            _originalValue = new TMDeviceValue<RemoteClient>(_parentPropertyName);
            _originalValue.Value = new RemoteClient();

            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            CommunicationTypes = ItemsSourceHelper.UICommunicationTypes();
        }

        private string FormatValidationPropertyWithParentPropertyName(string propertyName)
        {
            return $"{_parentPropertyName}_{propertyName}";
        }

        public void SetupValidations(TrnValidationRuleCollection rules, bool isSupported)
        {
            Rules.AddValidationRulesForClientItemSelectedCommunicationType(this, nameof(SelectedCommunicationType), _originalValue, isSupported);

            Rules.AddValidationRulesForClientItemIPAddress(this, nameof(IPAddress), _originalValue, isSupported);

            Rules.AddValidationRulesForClientItemPort(this, nameof(Port), _originalValue, isSupported);

            Rules.AddValidationRulesForClientItemTelephone(this, nameof(Telephone), _originalValue, isSupported);
        }

        public void Bind(RemoteClient currentValue, RemoteClient originalValue)
        {
            _originalValue.Value.Acquire(originalValue);

            SelectedCommunicationType = CommunicationTypes.FirstOrDefault(x => x.Value == currentValue?.Type);

            IPAddress = currentValue?.IPAddress;
            Port = currentValue?.Port;
            Telephone = currentValue?.Telephone;
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            base.OnPropertyChanged(args);

            if (args.PropertyName == nameof(SelectedCommunicationType))
            {
                ShowGsmView = SelectedCommunicationType?.Value == CommunicationType.GSM;
                ShowGprsView = SelectedCommunicationType?.Value == CommunicationType.GPRS;
            }
        }

        private void RaiseValidationFor(string propertyName)
        {
            //_context.AddChildValidationRules(Rules);
            RaisePropertyChanged(propertyName);
        }

        public RemoteClient GetRemoteClient()
        {
            RemoteClient client = new RemoteClient();
            client.Type = SelectedCommunicationType?.Value ?? CommunicationType.None;
            client.IPAddress = IPAddress;
            client.Port = Port;
            client.Telephone = Telephone;
            return client;
        }

        private TrnUIObservableCollection<CommunicationType> _communicationTypes;
        public TrnUIObservableCollection<CommunicationType> CommunicationTypes
        {
            get => _communicationTypes;
            set => SetProperty(ref _communicationTypes, value);
        }

        private TrnUIValue<CommunicationType> _selectedCommunicationType;
        public TrnUIValue<CommunicationType> SelectedCommunicationType
        {
            get => _selectedCommunicationType;
            set
            {
                SetProperty(ref _selectedCommunicationType, value);
                RaiseValidationFor(nameof(SelectedCommunicationType));
            }
        }

        private bool _showGprsView;
        public bool ShowGprsView
        {
            get => _showGprsView;
            set
            {
                SetProperty(ref _showGprsView, value);
                RaiseValidationFor(nameof(IPAddress));
                RaiseValidationFor(nameof(Port));
            }
        }

        private bool _showGsmView;
        public bool ShowGsmView
        {
            get => _showGsmView;
            set
            {
                SetProperty(ref _showGsmView, value);
                RaiseValidationFor(nameof(Telephone));
            }
        }

        private string _ipAddress;
        public string IPAddress
        {
            get => _ipAddress;
            set
            {
                SetProperty(ref _ipAddress, value);
                RaiseValidationFor(nameof(IPAddress));
            }
        }

        private string _port;
        public string Port
        {
            get => _port;
            set
            {
                SetProperty(ref _port, value);
                RaiseValidationFor(nameof(Port));
            }
        }

        private string _telephone;
        public string Telephone
        {
            get => _telephone;
            set
            {
                SetProperty(ref _telephone, value);
                RaiseValidationFor(nameof(Telephone));
            }
        }
    }
}
