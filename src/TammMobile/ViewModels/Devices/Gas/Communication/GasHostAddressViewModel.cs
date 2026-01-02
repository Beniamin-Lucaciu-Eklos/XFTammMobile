using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas.Communication
{
    public class GasHostAddressViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private DeviceActivityBaseViewModel _context;
        public GasHostAddressViewModel(ITrnNavigationService navigationService,
                                        ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                        DeviceActivityBaseViewModel context)
            : base(navigationService, uowFactory)
        {
            _context = context;
            Initialize();
        }

        private void Initialize()
        {
        }

        public void SetupValidation(string propertyName, TrnValidationRuleCollection rules)
        {
            AddRules();

            rules.Add(new TrnValidationRule($"{propertyName}_{nameof(IPAddress)}", () => Rules?[0]?.Apply()));
            rules.Add(new TrnValidationRule($"{propertyName}_{nameof(Port)}", () => Rules?[2]?.Apply()));
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForHostAddress(nameof(IPAddress), nameof(Port), () => IPAddress, () => Port, () => _context.Stage.Device);
        }

        private string _ipAddress;
        public string IPAddress
        {
            get => _ipAddress;
            set
            {
                SetProperty(ref _ipAddress, value);
                Validate(nameof(Port));
                Validate(nameof(IPAddress));
            }
        }

        private int? _port;
        public int? Port
        {
            get => _port;
            set
            {
                SetProperty(ref _port, value);
                Validate(nameof(IPAddress));
                Validate(nameof(Port));
            }
        }

        public void NotifyValidation()
        {
            RaisePropertyChanged(nameof(IPAddress));
            RaisePropertyChanged(nameof(Port));
        }
    }
}
