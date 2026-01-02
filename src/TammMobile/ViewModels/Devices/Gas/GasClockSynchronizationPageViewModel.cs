using System;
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
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasClockSynchronizationPageViewModel : DeviceActivityBaseViewModel
    {
        public GasClockSynchronizationPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, null)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "ClockSynchronization".GetClientResource();

                base.OnInitialize(parameters);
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
            TimeZones = ItemsSourceHelper.UITimezones();
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForTimezone(nameof(TimeZone), () => TimeZone, () => Device);

            Rules.AddValidationRulesForDaylightSavingsEnabled(nameof(DaylightSavingsEnabled), () => DaylightSavingsEnabled, () => Device, () => false);
        }

        public bool IsIntegrationMode => UnitOfWork.Context.Application.IsAppToApp;

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                ClockSynchronization = DateTime.Now.AsFormattedDateTimeString();
                TimeZone = TimeZones.FirstOrDefault(x => x.Value == Device.TimeZone.Value);
                DaylightSavingsEnabled = Device.DaylightSavingsEnabled.Value;
            }

            Validate();
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;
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
    }
}
