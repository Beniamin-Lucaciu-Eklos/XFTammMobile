using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.ViewModels.Devices.Gas.Communication;
using TammMobile.ViewModels.Devices.Gas.WakeUp;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMEInstallationPageViewModel : DeviceActivityBaseViewModel
    {
        public GMEInstallationPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.Installation)
        {
            MDMCommunicationTestCommand = new TrnTaskDelegateCommand(ExecuteMDMCommunicationTestCommand);

            HostAddress = new GasHostAddressViewModel(Navigation, uowFactory, this);
            WakeUps = new GasWakeUpsViewModel(Navigation, uowFactory, this);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "InstallationPageTitle".GetClientResource();

                Xamarin.Forms.Device.StartTimer(new TimeSpan(0, 0, 1), () =>
                  {
                      BeginInvokeOnMainThread(() => ClockSynchronization = DateTime.Now.AsFormattedDateTimeString());
                      return true;
                  });

                LoadDemographicsData();

                base.OnInitialize(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void LoadDemographicsData()
        {
            TimeZones = ItemsSourceHelper.UITimezones();
            Modalities = ItemsSourceHelper.UIAffiliationModalities();
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForTimezone(nameof(TimeZone), () => TimeZone, () => Device);

            Rules.AddValidationRulesForDaylightSavingsEnabled(nameof(DaylightSavingsEnabled), () => DaylightSavingsEnabled, () => Device, () => false);

            WakeUps.SetupValidation(nameof(WakeUps), Rules);

            Rules.AddValidationRulesForWakeUpDurationMinutes(nameof(WakeUpDurationMinutes), () => WakeUpDurationMinutes, 1, 240, () => Device);

            Rules.AddValidationRulesForTimeSpan
            (
                nameof(RandomisationStartInterval),
                () => RandomisationStartInterval,
                Device.PM1RandomAwakeningTime,
                new TMDeviceValue<bool>("IsSupported") { Value = UIDeviceRules.IsWakeUpRandomisationStartIntervalSupported(Device.Model) }
            );

            Rules.AddValidationRulesForSelectedPM1AffiliationModality(nameof(SelectedModality), () => SelectedModality, () => Device, () => !UIDeviceRules.IsPM1AffiliationSupported(Device.Model, UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Application.SoftwareOptions));

            Rules.AddValidationRulesForSimTelephoneNumber(nameof(SimTelephoneNumber), () => SimTelephoneNumber, () => Device);

            Rules.AddValidationRulesForPin(nameof(SimPinValue), () => SimPinValue, () => Device.SimPin.Value, Device.SimPin, () => false, () => Device.Model);

            Rules.AddValidationRulesForAPN(nameof(APN), () => APN, true, () => Device);

            Rules.AddValidationRulesForPPPUsernameAndPassword(nameof(Username), nameof(Password), () => Username, () => Password, () => Device);

            HostAddress.SetupValidation(nameof(HostAddress), Rules);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                ClockSynchronization = Device.LocalDateTime.Value.AsFormattedDateTimeString();
                TimeZone = TimeZones.FirstOrDefault(x => x.Value == Device.TimeZone.Value);
                DaylightSavingsEnabled = Device.DaylightSavingsEnabled.Value;

                TimeSpan? startOfConventionalGasDayToBeSelected = Activity.DB.StartOfConventionalGasDay.Value;

                if (startOfConventionalGasDayToBeSelected is null)
                    startOfConventionalGasDayToBeSelected = Device.StartOfConventionalGasDay.Value;

                if (startOfConventionalGasDayToBeSelected is null)
                    startOfConventionalGasDayToBeSelected = UnitOfWork.Context.Application.SoftwareOptions.GetDefaultStartOfConventionalGasDay(UnitOfWork.Context.User.CompanyId);

                WakeUps.AwakeningTime1 = Activity?.DB?.AwakeningTime1?.Value;
                WakeUps.AwakeningTime2 = Activity?.DB?.AwakeningTime2?.Value;
                WakeUps.AwakeningTime3 = Activity?.DB?.AwakeningTime3?.Value;
                WakeUps.AwakeningTime4 = Activity?.DB?.AwakeningTime4?.Value;

                if (WakeUps.AwakeningTime1 is null)
                    WakeUps.AwakeningTime1 = Device.AwakeningTime1.Value;

                if (WakeUps.AwakeningTime2 is null)
                    WakeUps.AwakeningTime2 = Device.AwakeningTime2.Value;

                if (WakeUps.AwakeningTime3 is null)
                    WakeUps.AwakeningTime3 = Device.AwakeningTime3.Value;

                if (WakeUps.AwakeningTime4 is null)
                    WakeUps.AwakeningTime4 = Device.AwakeningTime4.Value;

                WakeUpDurationMinutes = Device.WakeUpDurationMinutes.Value;
                RandomisationStartInterval = Device.PM1RandomAwakeningTime.Value;

                SimTelephoneNumber = Device.SimTelephoneNumber.Value;
                SimPinValue = Device.SimPin.Value.FormatAsMinimumFourDigitsPin();

                APN = Device.Apn.Value;
                Username = Device.Username.Value;
                Password = Device.Password.Value;

                HostAddress.IPAddress = Device.IPAddress.Value;
                HostAddress.Port = Device.Port.Value.TryParseAsInt();

                SelectedModality = Modalities.FirstOrDefault(x => x.Value?.GetDbValue() == Activity?.DB?.PMInstMode?.Value);

                //LoadProfileSettings.Bind();
            }

            Validate();
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            BeginInvokeOnMainThread(() =>
            {
                //if (organizer.SNCONT is not null)
                //    AssociatedMeterSerialNumber.SetValue(organizer.SNCONT);

                if (activityDB.TimeZone.IsValid)
                {
                    if (activityDB.TimeZone.Value is not null)
                    {
                        TimeZone = TimeZones.FirstOrDefault(x => x.Value == activityDB.TimeZone.Value);
                        SupportsDaylightSavingTime = activityDB.TimeZone.Value.SupportsDLS();
                    }
                    else
                    {
                        TimeZone = null;
                        SupportsDaylightSavingTime = false;
                    }
                }

                if (activityDB.AutoDst.IsValid)
                    DaylightSavingsEnabled = SupportsDaylightSavingTime ? activityDB.AutoDst.Value == AutoDSTValue.Automatica : false;

                if (activityDB.AwakeningTime1.IsValid)
                    WakeUps.AwakeningTime1 = activityDB.AwakeningTime1.Value;

                if (activityDB.AwakeningTime2.IsValid)
                    WakeUps.AwakeningTime2 = activityDB.AwakeningTime2.Value;

                if (activityDB.AwakeningTime3.IsValid)
                    WakeUps.AwakeningTime3 = activityDB.AwakeningTime3.Value;

                if (activityDB.AwakeningTime4.IsValid)
                    WakeUps.AwakeningTime4 = activityDB.AwakeningTime4.Value;

                if (activityDB.WakeUpDuration.IsValid)
                    WakeUpDurationMinutes = activityDB.WakeUpDuration.Value;

                if (activityDB.WakeUpRandomInterval.IsValid)
                    RandomisationStartInterval = activityDB.WakeUpRandomInterval.Value;

                if (activityDB.SimTelephoneNumber.IsValid)
                    SimTelephoneNumber = activityDB.SimTelephoneNumber.Value;

                if (activityDB.SimPin.IsValid)
                    SimPinValue = activityDB.SimPin.Value.FormatAsMinimumFourDigitsPin();

                if (activityDB.Apn.IsValid)
                    APN = activityDB.Apn.Value;

                if (activityDB.ApnUsn.IsValid)
                    Username = activityDB.ApnUsn.Value;

                if (activityDB.ApnPwd.IsValid)
                    Password = activityDB.ApnPwd.Value;

                if (activityDB.SacIp.IsValid)
                    HostAddress.IPAddress = activityDB.SacIp.Value;

                if (activityDB.SacPort.IsValid)
                    HostAddress.Port = activityDB.SacPort.Value.TryParseAsInt();

                if (activityDB.PMInstMode.IsValid)
                    SelectedModality = Modalities.FirstOrDefault(x => x.Value.GetDbValue() == activityDB.PMInstMode.Value);
            });
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.LocalDateTime.Value = DateTime.Now;
            values.TimeZone.Value = TimeZone.Value;
            values.DaylightSavingsEnabled.Value = DaylightSavingsEnabled;

            values.IsSacCommunicationEnabled.Value = true;
            WakeUps.OnSetupActivityForWriting(values);
            values.WakeUpDurationMinutes.Value = WakeUpDurationMinutes;
            values.PM1RandomAwakeningTime.Value = RandomisationStartInterval;

            values.IPAddress.Value = HostAddress.IPAddress;
            values.Port.Value = HostAddress.Port?.ToString(CultureInfo.InvariantCulture);
            values.Apn.Value = APN;
            values.SimTelephoneNumber.SetValue(SimTelephoneNumber);
            values.SimPin.Value = SimPinValue;
            values.Username.Value = Username;
            values.Password.Value = Password;

            if (SelectedModality.Value is not null)
                values.PM1AffiliationModality.Value = SelectedModality.Value.Value;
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

        private async Task ExecuteMDMCommunicationTestCommand()
        {
            try
            {
                await Navigation.ShowMDMCommunicationTestDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public override bool HasResults
        {
            get
            {
                return base.HasResults;
                //|| LoggerSettingsCewePrometer.HasResults
                //|| LoadProfileSettings.HasResults;
            }
        }

        public TrnTaskDelegateCommand CommunicationTestCommand { get; }

        private bool CanExecuteCommunicationTest()
        {
            return true;
        }

        private string _clockSynchronization;
        public string ClockSynchronization
        {
            get => _clockSynchronization;
            set
            {
                SetProperty(ref _clockSynchronization, value);
                RaisePropertyChanged(nameof(ClockSynchronization));
            }
        }

        private TrnUIObservableCollection<KnownTimeZoneValue?> _timeZones;
        public TrnUIObservableCollection<KnownTimeZoneValue?> TimeZones
        {
            get => _timeZones;
            set => SetProperty(ref _timeZones, value);
        }

        private TrnUIValue<KnownTimeZoneValue?> _timeZone;
        public TrnUIValue<KnownTimeZoneValue?> TimeZone
        {
            get => _timeZone;
            set
            {
                SetProperty(ref _timeZone, value);
                RaisePropertyChanged(nameof(TimeZone));
            }
        }

        private bool _daylightSavingsEnabled;
        public bool DaylightSavingsEnabled
        {
            get => _daylightSavingsEnabled;
            set
            {
                SetProperty(ref _daylightSavingsEnabled, value);
                RaisePropertyChanged(nameof(DaylightSavingsEnabled));
            }
        }

        private bool _supportsDaylightSavingTime = true;
        public bool SupportsDaylightSavingTime
        {
            get => _supportsDaylightSavingTime;
            set
            {
                SetProperty(ref _supportsDaylightSavingTime, value);
                RaisePropertyChanged(nameof(SupportsDaylightSavingTime));
            }
        }

        public GasWakeUpsViewModel WakeUps { get; protected set; }

        private int? _wakeUpDurationMinutes;
        public int? WakeUpDurationMinutes
        {
            get => _wakeUpDurationMinutes;
            set
            {
                SetProperty(ref _wakeUpDurationMinutes, value);
                RaisePropertyChanged(nameof(WakeUpDurationMinutes));
            }
        }

        private TimeSpan? _randomisationStartInterval;
        public TimeSpan? RandomisationStartInterval
        {
            get => _randomisationStartInterval;
            set
            {
                SetProperty(ref _randomisationStartInterval, value);
                RaisePropertyChanged(nameof(RandomisationStartInterval));
            }
        }

        private string _simTelephoneNumber;
        public string SimTelephoneNumber
        {
            get => _simTelephoneNumber;
            set
            {
                SetProperty(ref _simTelephoneNumber, value);
            }
        }

        private string _simPinValue;
        public string SimPinValue
        {
            get => _simPinValue;
            set
            {
                if (CanSetSimPinValue(value))
                {
                    SetProperty(ref _simPinValue, value);
                }
                else
                    RaisePropertyChanged(nameof(SimPinValue));
            }
        }

        private bool CanSetSimPinValue(string newSimPinValue)
        {
            bool canSet = true;

            if (!newSimPinValue.IsNullOrWhiteSpace())
            {
                canSet &= newSimPinValue.Length <= 4;
                canSet &= ushort.TryParse(newSimPinValue, out ushort parsedValue)
                    && parsedValue >= 0 && parsedValue <= 9999;
            }

            return canSet;
        }

        private string _apn;
        public string APN
        {
            get => _apn;
            set
            {
                SetProperty(ref _apn, value);
                RaisePropertyChanged(nameof(APN));
            }
        }

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                SetProperty(ref _username, value);
                RaisePropertyChanged(nameof(Password));
            }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);
                RaisePropertyChanged(nameof(Username));
            }
        }

        private TrnUIObservableCollection<PM1AffiliationModality?> _modalities;
        public TrnUIObservableCollection<PM1AffiliationModality?> Modalities
        {
            get => _modalities;
            set => SetProperty(ref _modalities, value);
        }

        private TrnUIValue<PM1AffiliationModality?> _selectedModality;
        public TrnUIValue<PM1AffiliationModality?> SelectedModality
        {
            get => _selectedModality;
            set
            {
                SetProperty(ref _selectedModality, value);
                RaisePropertyChanged(nameof(SelectedModality));
            }
        }

        public GasHostAddressViewModel HostAddress { get; protected set; }

        public TrnTaskDelegateCommand MDMCommunicationTestCommand { get; }

        //public LoggerSettingsCewePrometerViewModel LoggerSettingsCewePrometer { get; protected set; }

        //public LoadProfileSettingsIskraMT880ViewModel LoadProfileSettings { get; protected set; }

        //public LoadProfileSettingsIskraMT831ViewModel LoadProfileSettings { get; protected set; }
    }
}
