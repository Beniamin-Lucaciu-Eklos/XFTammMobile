using System;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels
{
    public class GasBatteryRemainingForItronCorusPageViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasBatteryRemainingForItronCorusPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                Title = "General_Attention".GetClientResource();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnNavigatedTo(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }
}
