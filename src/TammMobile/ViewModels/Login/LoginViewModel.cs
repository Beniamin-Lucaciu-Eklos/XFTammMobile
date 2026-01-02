using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Configuration;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Users;

namespace TammMobile.ViewModels
{
    public class LoginViewModel : TMViewModel<ILoginUnitOfWork>
    {
        private bool _isAuthenticationKindFormSelected, _isAuthenticationKindActiveDirectorySelected;
        private string _userName, _password;
        private IEnumerable<DbCompany> _companies;
        private DbCompany _selectedCompany;

#if DEBUG_TEST_FEATURES
        private bool _isTestFeaturesFirstTime = true;
#endif

        public LoginViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<ILoginUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            LoginCommand = CreateCommandWithErrorValidation(ExecuteLoginAsync);
        }

        protected override void AddRules()
        {
            Rules.Add(new TMValidationMandatoryRule(nameof(UserName),
                        () => !UserName.IsNullOrWhiteSpace()
                                ? new TMValidationResult(TrnValidationStatus.None, null)
                                : new TMValidationResult(TrnValidationStatus.Mandatory, "General_UIMessage_ThisFiedIsRequired".GetClientResource())));

            Rules.Add(new TMValidationMandatoryRule(nameof(Password),
                        () => !Password.IsNullOrEmpty()
                                ? new TMValidationResult(TrnValidationStatus.None, null)
                                : new TMValidationResult(TrnValidationStatus.Mandatory, "General_UIMessage_ThisFiedIsRequired".GetClientResource())));

            Rules.Add(new TMValidationMandatoryRule(nameof(SelectedCompany),
                        () => SelectedCompany is not null
                                ? new TMValidationResult(TrnValidationStatus.None, null)
                                : new TMValidationResult(TrnValidationStatus.Mandatory, "General_UIMessage_ThisFiedIsRequired".GetClientResource())));
        }

        public override async void OnAppearing()
        {
            try
            {
                base.OnAppearing();

#if DEBUG_TEST_FEATURES
                if (_isTestFeaturesFirstTime)
                {
                    await StartInvokeOnMainThreadAsync(async () =>
                    {
                        _isTestFeaturesFirstTime = false;

                        var svcDebugSettings = UnitOfWork.Context.Application.DebugOptions;

                        if (svcDebugSettings.IsPreBind)
                        {
                            UserName = svcDebugSettings.UserName;
                            Password = svcDebugSettings.UserPassword;
                            SelectedAuthenticationKind = svcDebugSettings.UserAutenthicationKind;
                            SelectedCompany = Companies.FirstOrDefault(x => x.InternalId == svcDebugSettings.UserCompanyInternalId);
                        }

                        if (svcDebugSettings.IsAutoLogin && IsValid())
                        {
                            await ExecuteLoginAsync();
                        }
                    }, 500);
                }
#endif
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            try
            {
                using (MaskNavigation())
                {
                    await BindAsync();
                    Validate();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task BindAsync()
        {
            CancellationToken cancellationToken = CancellationToken.None;
            using (MaskChanges())
            {
                SelectedCompany = null; //workaround: otherwise PreSelectCompany doesn't work
                Companies = await UnitOfWork.SearchCompaniesAsync(cancellationToken);

                IsAuthenticationKindFormSelected = true;
                IsAuthenticationKindActiveDirectorySelected = false;
                SetupAuthenticationKind(TrnAuthenticationKind.Form);

                //await UnitOfWork.RecoverLastLoginAsync();
            }
        }

        private void SetupAuthenticationKind(TrnAuthenticationKind authenticationKind)
        {
            SelectedAuthenticationKind = authenticationKind;
            PreSelectCompany();
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            try
            {
                base.OnPropertyChanged(args);

                if (!MaskedChanges)
                {
                    if (args.PropertyName == nameof(IsAuthenticationKindFormSelected) && IsAuthenticationKindFormSelected)
                    {
                        SetupAuthenticationKind(TrnAuthenticationKind.Form);
                    }
                    else if (args.PropertyName == nameof(IsAuthenticationKindActiveDirectorySelected) && IsAuthenticationKindActiveDirectorySelected)
                    {
                        SetupAuthenticationKind(TrnAuthenticationKind.ActiveDirectory);
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        private void PreSelectCompany()
        {
            if (Companies?.Count() > 0)
            {
                string lastLoggedCompanyId = UnitOfWork.Context.Application.Options.LastLoggedCompanyId;
                var company = Companies.FirstOrDefault(x => x.Id == lastLoggedCompanyId);
                SelectedCompany = company ?? Companies.First();
            }
        }

        //TMBL App Login ViewModel
        private async Task ExecuteLoginAsync()
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;

                using (MaskNavigation())
                {
                    var loginResult = await UnitOfWork.LoginAsync(UserName.Trim(), Password.Trim(), SelectedCompany.Id, SelectedAuthenticationKind, Navigation, cancellationToken);

                    if (loginResult.IsSuccess)
                    {
                        ConfigurationCheckStatus licenseStatus = ConfigurationCheckStatus.ConfigurationDone;

                        if (!loginResult.Outcome.IsLoggedOffline)
                            licenseStatus = (await UnitOfWork.CheckOnLineLicenseAndSynchLocalAsync(cancellationToken)).Status;

                        await HandleNavigationAfterLogin(licenseStatus);
                    }
                    else if (!loginResult.Canceled)
                    {
                        if (loginResult.Exception is not null)
                            throw new TrnUnauthorizeException(loginResult.Exception.Message, loginResult.Exception);
                        else
                            throw new TrnUnauthorizeException();
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        //TMBL Navigation After Login
        private async Task HandleNavigationAfterLogin(ConfigurationCheckStatus configurationStatus)
        {
            if (configurationStatus != ConfigurationCheckStatus.ConfigurationDone)
            {
                await Navigation.NavigateToStartPageAsync();
                return;
            }

            await Navigation.NavigateToHomePageAsync();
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

        public IEnumerable<DbCompany> Companies
        {
            get { return _companies; }
            set
            {
                SetProperty(ref _companies, value);
            }
        }

        public DbCompany SelectedCompany
        {
            get { return _selectedCompany; }
            set
            {
                SetProperty(ref _selectedCompany, value);
            }
        }

        public string UserName
        {
            get => _userName; set => SetProperty(ref _userName, value);
        }

        public string Password
        {
            get => _password; set => SetProperty(ref _password, value);
        }

        public TrnTaskDelegateCommand LoginCommand { get; }
    }
}