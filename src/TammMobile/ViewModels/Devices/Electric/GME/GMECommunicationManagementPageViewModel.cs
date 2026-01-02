using System;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMECommunicationManagementPageViewModel : DeviceActivityBaseViewModel
    {
        public GMECommunicationManagementPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.CommunicationManagement)
        {
            MDMCommunicationTestCommand = new TrnTaskDelegateCommand(ExecuteMDMCommunicationTestCommand);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "CommunicationManagementPageTitle".GetClientResource();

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
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForSimTelephoneNumber(nameof(SimTelephoneNumber), () => SimTelephoneNumber, () => Device);

            Rules.AddValidationRulesForPin(nameof(SimPinValue), () => SimPinValue, () => Device.SimPin.Value, Device.SimPin, () => false, () => Device.Model);

            Rules.AddValidationRulesForAPN(nameof(APN), () => APN, true, () => Device);

            Rules.AddValidationRulesForPPPUsernameAndPassword(nameof(Username), nameof(Password), () => Username, () => Password, () => Device);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                SimTelephoneNumber = Device.SimTelephoneNumber.Value;
                SimPinValue = Device.SimPin.Value.FormatAsMinimumFourDigitsPin();

                APN = Device.Apn.Value;
                Username = Device.Username.Value;
                Password = Device.Password.Value;
            }

            AssignIsProceedEnabled();

            Validate();
        }

        private void AssignIsProceedEnabled()
        {
            IsProceedEnabled = false;
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            BeginInvokeOnMainThread(() =>
            {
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
            });
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.LocalDateTime.Value = DateTime.Now;

            values.IsSacCommunicationEnabled.Value = true;

            values.Apn.Value = APN;
            values.SimTelephoneNumber.SetValue(SimTelephoneNumber);
            values.SimPin.Value = SimPinValue;
            values.Username.Value = Username;
            values.Password.Value = Password;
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
            }
        }

        private string _simTelephoneNumber;
        public string SimTelephoneNumber
        {
            get => _simTelephoneNumber;
            set
            {
                SetProperty(ref _simTelephoneNumber, value);
                Validate(nameof(SimTelephoneNumber));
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

                Validate(nameof(SimPinValue));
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
                Validate(nameof(APN));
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
                Validate(nameof(Password));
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
                Validate(nameof(Username));
            }
        }

        public TrnTaskDelegateCommand MDMCommunicationTestCommand { get; }
    }
}
