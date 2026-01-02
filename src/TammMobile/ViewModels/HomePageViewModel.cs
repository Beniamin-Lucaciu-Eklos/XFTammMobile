using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels
{
    public class HomePageViewModel : HomePageNavigatorViewModel
    {
        public HomePageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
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

        //TMBL [DATI_ISOLA] Navigation
        protected override async Task NavigateToDataArchiveAsync()
        {
            try
            {
                await Navigation.NavigateToDataArchiveAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }
}
