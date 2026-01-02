using System;
using TammMobile.Core.Services.Configuration;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels
{
    public class AppVersionPageViewModel : TMViewModel<IConfigurationUnitOfWork>
    {
        public AppVersionPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IConfigurationUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            DialogCanBeCanceled = true;
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                Title = "About".GetClientResource();

                Message = new TrnStringBuilder().AddFormat("General_AppVersionFormat".GetClientResource(), UnitOfWork.Context.Application.Version.FullVersion);
                Copyright = new TrnStringBuilder().AddFormat("General_TerranovaCopyrightFormat".GetClientResource(), "2022-2024");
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

        private string _message;
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        private string _copyright;
        public string Copyright
        {
            get => _copyright;
            set => SetProperty(ref _copyright, value);
        }

        public TrnTaskDelegateCommand CloseCommand { get; private set; }
    }
}
