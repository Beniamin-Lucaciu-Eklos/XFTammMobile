using Prism.Navigation;
using Prism.Services.Dialogs;
using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Template.Data;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template.ViewModels
{
    public class TestPageViewModel : TemplateViewModel<ITemplateUnitOfWork>
    {
        public TestPageViewModel(INavigationService navigationService, IDialogService dialogService) : base(navigationService, dialogService)
        {
        }

        public override void OnAppearing()
        {
            base.OnAppearing();
        }

        public override void OnDisappearing()
        {
            base.OnDisappearing();
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);
        }

        protected override async void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            await OnNavigatedToAsync(parameters);
        }

        protected async Task OnNavigatedToAsync(ITrnNavigationParameters parameters)
        {
            try
            {
                using (MaskNavigation())
                {
                    base.OnNavigatedTo(parameters);

                    await BindAsync();
                    Validate();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                await DialogService.ShowErrorAsync(ex);
            }
        }

        private async Task BindAsync()
        {
            await Task.Delay(0);
        }

        string[] modelDataSource = new string[] { "Valore 1", "Valore 2", "Valore 3" };

        public string[] ModelDataSource
        {
            get => modelDataSource;
            set => SetProperty(ref modelDataSource, value);
        }

        string selectedModel;
        public string SelectedModel { get => selectedModel; set => SetProperty(ref selectedModel, value); }

        private string _userName, _password;

        public string UserName
        {
            get => _userName; set => SetProperty(ref _userName, value);
        }

        public string Password
        {
            get => _password; set => SetProperty(ref _password, value);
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
    }
}
