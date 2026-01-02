using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Water.Configurator
{
    public class WaterDiagnosticsResetPageViewModel : DeviceActivityBaseViewModel
    {
        public WaterDiagnosticsResetPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.DiagnosticsReset)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "DiagnosticsResetPageTitle".GetClientResource();
                base.OnInitialize(parameters);

                AssignIsProceedEnabled();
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

        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                IsCurrentDiagnosticsToBeReset = Device.IsCurrentDiagnosticsToBeReset.Value;
            }
        }

        private void AssignIsProceedEnabled()
        {
            IsProceedEnabled = IsCurrentDiagnosticsToBeReset;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.IsCurrentDiagnosticsToBeReset.SetValue(IsCurrentDiagnosticsToBeReset);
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

        private bool _isCurrentDiagnosticsToBeReset;
        public bool IsCurrentDiagnosticsToBeReset
        {
            get => _isCurrentDiagnosticsToBeReset;
            set { SetProperty(ref _isCurrentDiagnosticsToBeReset, value); AssignIsProceedEnabled(); }
        }
    }
}
