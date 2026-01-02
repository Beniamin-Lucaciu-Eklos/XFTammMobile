using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasPressureThresholdsSettingsViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private DeviceActivityBaseViewModel _context;
        public GasPressureThresholdsSettingsViewModel(ITrnNavigationService navigationService,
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

            rules.Add(new TrnValidationRule(propertyName, () => Rules?[0]?.Apply()));
        }

        protected override void AddRules()
        {
            base.AddRules();

            this.AddValidationRulesForPressureThresholdsSettings(Rules, () => _context.Device);
        }

        public void Bind(IDeviceValue<double> minimumPressureThreshold,
            IDeviceValue<double> maximumPressureThreshold,
            IDeviceValue<double> lowPressureThreshold,
            IDeviceValue<double> highPressureThreshold)
        {
            MinimumPressureThreshold = minimumPressureThreshold.Value;
            MaximumPressureThreshold = maximumPressureThreshold.Value;
            LowPressureThreshold = lowPressureThreshold.Value;
            HighPressureThreshold = highPressureThreshold.Value;

            Validate();
        }

        public void OnSetupActivityForWriting(IDeviceValues valuesForWriting)
        {
            valuesForWriting.MinimumPressureThreshold.SetValue(MinimumPressureThreshold.Value);
            valuesForWriting.MaximumPressureThreshold.SetValue(MaximumPressureThreshold.Value);
            valuesForWriting.LowPressureThreshold.SetValue(LowPressureThreshold.Value);
            valuesForWriting.HighPressureThreshold.SetValue(HighPressureThreshold.Value);
        }

        private double? _minimumPressureThreshold;
        public double? MinimumPressureThreshold
        {
            get => _minimumPressureThreshold;
            set
            {
                SetProperty(ref _minimumPressureThreshold, value);
                Validate(nameof(MinimumPressureThreshold));
            }
        }

        private double? _lowPressureThreshold;
        public double? LowPressureThreshold
        {
            get => _lowPressureThreshold;
            set
            {
                SetProperty(ref _lowPressureThreshold, value);
                Validate(nameof(LowPressureThreshold));
            }
        }

        private double? _highPressureThreshold;
        public double? HighPressureThreshold
        {
            get => _highPressureThreshold;
            set
            {
                SetProperty(ref _highPressureThreshold, value);
                Validate(nameof(HighPressureThreshold));
            }
        }

        private double? _maximumPressureThreshold;
        public double? MaximumPressureThreshold
        {
            get => _maximumPressureThreshold;
            set
            {
                SetProperty(ref _maximumPressureThreshold, value);
                Validate(nameof(MaximumPressureThreshold));
            }
        }
    }
}
