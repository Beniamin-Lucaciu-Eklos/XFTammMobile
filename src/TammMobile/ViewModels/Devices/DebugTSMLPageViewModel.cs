#if DEBUG_TEST_FEATURES
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.Services.Tsm;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices
{
    public class DebugTSMLPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public DebugTSMLPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            GetDeviceIdCommand = new TrnTaskDelegateCommand(GetDeviceIdAsync);
            ActivateLicenseCommand = new TrnTaskDelegateCommand(ActivateLicenseAsync);
            GetCommDeviceCommand = new TrnTaskDelegateCommand(GetCommDeviceAsync);
            TestIMConnectionCommand = new TrnTaskDelegateCommand(TestIMConnection);
        }

        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            await TestIMConnection();
        }

        private async Task GetDeviceIdAsync()
        {
            try
            {
                var svc = UnitOfWork.Context.Services.GetRequiredService<ITSMTestService>();
                var result = svc.GetDeviceId();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        private async Task ActivateLicenseAsync()
        {
            try
            {
                var svc = UnitOfWork.Context.Services.GetRequiredService<ITSMTestService>();
                string activationKey = "BDDA240719A37806F110B68D061CF08D";
                svc.ActivateLicense(activationKey.ParseHexStringAsByteArray());
                await Navigation.ShowMessageAsync(UnitOfWork.Context.Application.Title, $"License activated for {activationKey}");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        private async Task GetCommDeviceAsync()
        {
            try
            {
                var svc = UnitOfWork.Context.Services.GetRequiredService<ITSMTestService>();
                var result = await svc.GetCommDevice();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(UnitOfWork.Context.Application.Title, ex);
            }
        }

        private async Task TestIMConnection()
        {
            try
            {
                var svc = UnitOfWork.Context.Services.GetRequiredService<ITSMTestService>();
                await svc.IMConnectionTestAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public TrnTaskDelegateCommand GetDeviceIdCommand { get; }

        public TrnTaskDelegateCommand ActivateLicenseCommand { get; }

        public TrnTaskDelegateCommand GetCommDeviceCommand { get; }

        public TrnTaskDelegateCommand TestIMConnectionCommand { get; }
    }
}
#endif