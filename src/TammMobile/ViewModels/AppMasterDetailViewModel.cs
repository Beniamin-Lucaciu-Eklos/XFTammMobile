using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Events;
using TammMobile.Views;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels
{
    public class AppMasterDetailViewModel : HomePageNavigatorViewModel
    {
        public AppMasterDetailViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);
        }

        protected override void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            if (parameters.ContainsKey(ViewsConstants.CurrentDetailPageKey))
                CurrentPage = (string)parameters[ViewsConstants.CurrentDetailPageKey];
        }

        //TMBL [DATI_ISOLA] Navigation
        protected override async Task NavigateToDataArchiveAsync()
        {
            try
            {
                IsMasterPresented = false;

                TMContentEvent.ResolveAndPublish
                (
                    new TMContentEventPayload
                    {
                        TargetContent = TMContentEvent.DataArchiveGroupedByModelAndSerialNumberTargetContent,
                        NavigationRequested = true
                    },
                    100
                );
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }
}
