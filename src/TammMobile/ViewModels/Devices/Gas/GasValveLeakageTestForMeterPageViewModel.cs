using System;
using System.Globalization;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasValveLeakageTestForMeterPageViewModel : DeviceActivityBaseViewModel
    {
        public GasValveLeakageTestForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.LeakageTest)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "LeakageTestPageTitle".GetClientResource();

                base.OnInitialize(parameters);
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

            Rules.AddValidationRulesForLeakageTestDuration(nameof(LeakageTestDuration),
                                                           () => LeakageTestDuration,
                                                           () => Device);

            Rules.AddValidationRulesForLeakageGasFlow(nameof(LeakageGasFlow),
                                                      () => LeakageGasFlow,
                                                      () => Device);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            IOrganizerRows activityDB = Activity.DB;

            using (MaskChanges())
            {
                LeakageTestDuration = activityDB.LeakageTestDuration.Value is not null ?
                    TimeSpan.FromSeconds(activityDB.LeakageTestDuration.Value.Value) : (TimeSpan?)null;
                LeakageGasFlow = activityDB.LeakageGasFlow.Value;
            }

            FillMissingBOValuesWithDeviceValues();
            Validate();
        }

        private void FillMissingBOValuesWithDeviceValues()
        {
            if (LeakageTestDuration is null)
                LeakageTestDuration = Device.LeakageTestDuration.Value is not null ? TimeSpan.FromSeconds(Device.LeakageTestDuration.Value.Value) : null;

            if (LeakageGasFlow is null)
                LeakageGasFlow = Device.LeakageGasFlow.Value;
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();
            IOrganizerRows activityDB = Activity.DB;

            activityDB.LeakageGasFlow.SetValue(LeakageGasFlow is not null ? LeakageGasFlow.Value : null);
            activityDB.LeakageTestDuration.SetValue(LeakageTestDuration is not null ? Convert.ToUInt16(LeakageTestDuration.Value.TotalSeconds) : null);
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (activityDB.LeakageTestDuration.IsValid)
                LeakageTestDuration = activityDB.LeakageTestDuration.Value is not null ?
                    TimeSpan.FromSeconds(activityDB.LeakageTestDuration.Value.Value) : null;

            if (activityDB.LeakageGasFlow.IsValid)
                LeakageGasFlow = activityDB.LeakageGasFlow.Value;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            values.LeakageTestDuration.Value = Convert.ToUInt16(LeakageTestDuration?.TotalSeconds, CultureInfo.InvariantCulture);
            values.LeakageGasFlow.Value = LeakageGasFlow;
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

        private TimeSpan? _leakageTestDuration;
        public TimeSpan? LeakageTestDuration
        {
            get => _leakageTestDuration;
            set => SetProperty(ref _leakageTestDuration, value);
        }

        private ushort? _leakageGasFlow;
        public ushort? LeakageGasFlow
        {
            get => _leakageGasFlow;
            set
            {
                SetProperty(ref _leakageGasFlow, value);
            }
        }
    }
}
