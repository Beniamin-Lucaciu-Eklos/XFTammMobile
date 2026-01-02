using Prism.Navigation;
using Prism.Services.Dialogs;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Template.Data;
using Terranova.CrossPlatform.Mobile.Template.Extensions;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template.ViewModels
{
    public class LoginViewModel : TemplateViewModel<ITemplateUnitOfWork>
    {
        private bool _isAuthenticationKindFormSelected, _isAuthenticationKindActiveDirectorySelected;
        private string _userName, _password;

        public LoginViewModel(ITrnNavigationService navigationService)
            : base(navigationService)
        {
            LoginCommand = CreateCommandWithErrorValidation(ExecuteLoginAsync);

            NavigateToSettingsCommand = new TrnTaskDelegateCommand(NavigateToSettingsPageAsync)
                                                        .ObservesCanExecute(() => CanExecuteMenuCommand);
        }

        protected override void AddRules()
        {
            Rules.Add(new TemplateValidationMandatoryRule(nameof(UserName),
                        () => !UserName.IsNullOrWhiteSpace()
                                ? new TemplateValidationResult(TrnValidationStatus.None, null)
                                : new TemplateValidationResult(TrnValidationStatus.Mandatory, "General_UIMessage_ThisFiedIsRequired".GetClientResource())));

            Rules.Add(new TemplateValidationMandatoryRule(nameof(Password),
                        () => !Password.IsNullOrEmpty()
                                ? new TemplateValidationResult(TrnValidationStatus.None, null)
                                : new TemplateValidationResult(TrnValidationStatus.Mandatory, "General_UIMessage_ThisFiedIsRequired".GetClientResource())));

        }

        private async Task BindAsync()
        {
            using (MaskChanges())
            {
                IsAuthenticationKindFormSelected = true;
                IsAuthenticationKindActiveDirectorySelected = false;

                //await UnitOfWork.RecoverLastLoginAsync();

                CanExecuteMenuCommand = !UnitOfWork.Context.Application.IsAppToApp;
            }
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            try
            {
                base.OnPropertyChanged(args);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        private async Task ExecuteLoginAsync()
        {
            try
            {
                using (MaskNavigation())
                {
                    await Navigation.NavigateToTestPageAsync();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task NavigateToSettingsPageAsync()
        {
            try
            {
                await Navigation.ShowVersionPageAsync();
            }
            catch (Exception ex)
            {
               UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public TrnAuthenticationKind SelectedAuthenticationKind { get; protected set; }

        public bool IsAuthenticationKindFormSelected
        {
            get => _isAuthenticationKindFormSelected;
            set => SetProperty(ref _isAuthenticationKindFormSelected, value);
        }

        public bool IsAuthenticationKindActiveDirectorySelected
        {
            get => _isAuthenticationKindActiveDirectorySelected;
            set => SetProperty(ref _isAuthenticationKindActiveDirectorySelected, value);
        }

        public string UserName
        {
            get => _userName; set => SetProperty(ref _userName, value);
        }

        public string Password
        {
            get => _password; set => SetProperty(ref _password, value);
        }

        private bool _canExecuteMenuCommand = true;
        public bool CanExecuteMenuCommand
        {
            get => _canExecuteMenuCommand;
            set => SetProperty(ref _canExecuteMenuCommand, value);
        }

        public TrnTaskDelegateCommand LoginCommand { get; }
        public TrnTaskDelegateCommand NavigateToSettingsCommand { get; }
    }
}