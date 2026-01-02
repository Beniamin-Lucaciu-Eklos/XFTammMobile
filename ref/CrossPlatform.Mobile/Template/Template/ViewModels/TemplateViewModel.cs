using Prism.Navigation;
using Prism.Services.Dialogs;
using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Template.Data;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template.ViewModels
{
    public abstract class TemplateViewModel<TUnitOfWork> : TrnViewModel<TUnitOfWork, ITemplateContext, ITemplateDataContext>
        where TUnitOfWork : ITemplateUnitOfWork
    {
        protected TemplateViewModel(INavigationService navigationService, IDialogService dialogService)
            : base(navigationService, dialogService)
        {
            ShowVersionCommand = new TrnTaskDelegateCommand(ShowVersionAsync);
            LogoutCommand = new TrnTaskDelegateCommand(LogoutAsync).ObservesCanExecute(() => CanLogout);
        }

        protected virtual async Task ShowVersionAsync()
        {
            try
            {
                await DialogService.ShowVersionPageAsync();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                //intentionally not rethrown
            }
        }

        protected virtual async Task LogoutAsync()
        {
            try
            {
                await Task.Delay(0); // await NavigationService.NavigateToStartPageAsync();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
            }
        }

        public TrnTaskDelegateCommand ShowVersionCommand { get; protected set; }
        public TrnTaskDelegateCommand LogoutCommand { get; protected set; }
    }
}