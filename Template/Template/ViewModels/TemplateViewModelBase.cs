using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template.ViewModels
{
    public interface ITemplateViewModel : ITrnViewModel
    {
        TrnTaskDelegateCommand LogoutCommand { get; }
        TrnTaskDelegateCommand NavigateToSettingsCommand { get; }
        TrnTaskDelegateCommand ShowVersionCommand { get; }
    }

    public interface ITemplateViewModel<TUnitOfWork> : ITemplateViewModel, ITrnViewModel<TUnitOfWork>
       where TUnitOfWork : ITemplateUnitOfWork
    {
    }

    public abstract class TemplateViewModelBase<TUnitOfWork> : TrnViewModel<TUnitOfWork>, ITemplateViewModel<TUnitOfWork>
        where TUnitOfWork : ITemplateUnitOfWork
    {
        protected TemplateViewModelBase(ITrnNavigationService navigationService)
            : base(navigationService)
        {
            ShowVersionCommand = new TrnTaskDelegateCommand(ShowVersionAsync);
            LogoutCommand = new TrnTaskDelegateCommand(LogoutAsync).ObservesCanExecute(() => CanLogout);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            CanLogout = !UnitOfWork.Context.Application.IsAppToApp && UnitOfWork.Context.User.IsLoggedIn;
        }

        protected abstract Task ShowVersionAsync();
        protected abstract Task LogoutAsync();

        public TrnTaskDelegateCommand ShowVersionCommand { get; protected set; }
        public TrnTaskDelegateCommand LogoutCommand { get; protected set; }
        public TrnTaskDelegateCommand NavigateToSettingsCommand { get; protected set; }
    }
}