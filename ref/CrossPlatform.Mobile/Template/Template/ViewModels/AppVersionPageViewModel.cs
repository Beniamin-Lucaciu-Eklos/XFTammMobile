using Prism.Navigation;
using Prism.Services.Dialogs;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template.ViewModels
{
    public class AppVersionPageViewModel : TemplateViewModel<ITemplateUnitOfWork>
    {
        public AppVersionPageViewModel(INavigationService navigationService, IDialogService dialogService)
            : base(navigationService, dialogService)
        {
            CloseCommand = new TrnTaskDelegateCommand(Close);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                Title = "General_Version".GetClientResource();

                Message = new TrnStringBuilder().AddFormat("General_AppVersionFormat".GetClientResource(), UnitOfWork.Context.Application.Version.FullVersion);
                Copyright = new TrnStringBuilder().AddFormat("General_TerranovaCopyrightFormat".GetClientResource(), "2020");

                IsDebugPageVisible = false;
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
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
                TrnLogger.Instance.WriteError(ex);
                await DialogService.ShowErrorAsync(ex);
            }
        }

        private void Close()
        {
            OnRequestClose(new TrnDialogParameters());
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

        private bool _isDebugPageVisible;
        public bool IsDebugPageVisible
        {
            get => _isDebugPageVisible;
            set => SetProperty(ref _isDebugPageVisible, value);
        }

        public TrnTaskDelegateCommand CloseCommand { get; private set; }
        public TrnTaskDelegateCommand DebugPageCommand { get; private set; }
    }
}
