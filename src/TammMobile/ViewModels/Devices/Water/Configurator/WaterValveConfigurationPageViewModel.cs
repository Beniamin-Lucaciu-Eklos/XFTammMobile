using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;

namespace TammMobile.ViewModels.Devices.Water.Configurator
{
    public class WaterValveConfigurationPageViewModel : DeviceActivityBaseViewModel
    {
        public WaterValveConfigurationPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.ValveManagement)
        {
            OpenValveCommand = new TrnTaskDelegateCommand(ExecuteOpenValve, CanExecuteOpenValve);
            CloseValveCommand = new TrnTaskDelegateCommand(ExecuteCloseValve, CanExecuteCloseValve);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "ValveManagementPageTitle".GetClientResource();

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
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationForValveDecalitersLimit(nameof(ValveDecalitersLimit), () => ValveDecalitersLimit, () => Device);

            Rules.AddValidationForValveRemainingDaysLimit(nameof(ValveRemainingDaysLimit), () => ValveRemainingDaysLimit, () => Device);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                var waterDeviceValues = Device.Water;

                ValveDecalitersLimit = waterDeviceValues.ValveDecalitersLimit.Value;
                ValveRemainingDaysLimit = waterDeviceValues.ValveRemainingDaysLimit.Value;
            }

            Validate();
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            if (UIDeviceRules.IsValveDecalitersLimitWaterSupported(device.Model))
                values.Water.ValveDecalitersLimit.Value = ValveDecalitersLimit.Value;

            if (UIDeviceRules.IsValveLimitationDaysRemainingWaterSupported(device.Model))
                values.Water.ValveRemainingDaysLimit.Value = ValveRemainingDaysLimit.Value;
        }

        public bool CanExecuteOpenValve()
        {
            return !Stage.Device.ValveState.Value;
        }

        private Task ExecuteOpenValve()
        {
            return ExecuteValveStateManagement(true);
        }

        public bool CanExecuteCloseValve()
        {
            return Stage.Device.ValveState.Value;
        }

        private Task ExecuteCloseValve()
        {
            return ExecuteValveStateManagement(false);
        }

        private async Task ExecuteValveStateManagement(bool outputState)
        {
            try
            {
                if (!outputState)
                {
                    string message = "MessageAskContinueWithClosingValve".GetClientResource();

                    TrnMessageBoxResult result = await Navigation.ShowQuestionAsync(Title, message);

                    if (result == TrnMessageBoxResult.No)
                        return;
                }

                IDeviceActivity activity = Stage.CreateActivityIfNeeded(DeviceActivityCode.ValveStateManagement);

                activity.ValuesForWriting.ValveState.SetValue(outputState);

                SmartDeviceActivityPerformerViewModel performer = new SmartDeviceActivityPerformerViewModel(Stage, activity);

                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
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

        private sbyte? _valveDecalitersLimit;
        public sbyte? ValveDecalitersLimit
        {
            get => _valveDecalitersLimit;
            set
            {
                SetProperty(ref _valveDecalitersLimit, value);
                Validate(nameof(ValveDecalitersLimit));
            }
        }

        private sbyte? _valveRemainingDaysLimit;
        public sbyte? ValveRemainingDaysLimit
        {
            get => _valveRemainingDaysLimit;
            set
            {
                SetProperty(ref _valveRemainingDaysLimit, value);
                Validate(nameof(ValveRemainingDaysLimit));
            }
        }

        public TrnTaskDelegateCommand OpenValveCommand { get; }

        public TrnTaskDelegateCommand CloseValveCommand { get; }
    }
}
