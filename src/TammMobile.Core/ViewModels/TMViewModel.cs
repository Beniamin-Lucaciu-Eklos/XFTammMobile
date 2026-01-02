using System;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;

namespace TammMobile.Core.ViewModels
{
    public interface ITMViewModel : ITrnViewModel
    {
        TrnTaskDelegateCommand LogoutCommand { get; }
#if DEBUG_TEST_FEATURES
        TrnTaskDelegateCommand NavigateToDebugAppConfigurationPageCommand { get; }
#endif
        TrnTaskDelegateCommand NavigateToSettingsCommand { get; }
        TrnTaskDelegateCommand ShowVersionCommand { get; }
    }

    public interface ITMViewModel<TUnitOfWork> : ITMViewModel, ITrnViewModel<TUnitOfWork>
        where TUnitOfWork : ITMUnitOfWork
    {
    }

    public abstract class TMViewModelBase<TUnitOfWork> : TrnViewModel<TUnitOfWork>, ITMViewModel<TUnitOfWork>
        where TUnitOfWork : ITMUnitOfWork
    {
        private readonly Lazy<TUnitOfWork> _uow;

        protected TMViewModelBase(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<TUnitOfWork> uowFactory)
            : base(navigationService)
        {
            _uow = uowFactory.Create();

            ShowVersionCommand = new TrnTaskDelegateCommand(ShowVersionAsync);
            LogoutCommand = new TrnTaskDelegateCommand(LogoutAsync).ObservesCanExecute(() => CanLogout);
#if DEBUG_TEST_FEATURES
            NavigateToDebugAppConfigurationPageCommand = new TrnTaskDelegateCommand(NavigateToDebugAppConfigurationPageAsync);
#endif
            NavigateToSettingsCommand = new TrnTaskDelegateCommand(NavigateToSettingsPageAsync)
                                                        .ObservesCanExecute(() => CanNavigateToSettingsPage);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            CanLogout = !UnitOfWork.Context.Application.IsAppToApp && UnitOfWork.Context.User.IsLoggedIn;
            CanNavigateToSettingsPage = !UnitOfWork.Context.Application.IsAppToApp;

#if DEBUG_TEST_FEATURES
            CanNavigateToDebugAppConfigurationPage = true;
#endif
        }

        protected virtual Task OnDeviceContentChangedAsync() { return Task.CompletedTask; }

        protected abstract Task ShowVersionAsync();

        protected abstract Task LogoutAsync();

#if DEBUG_TEST_FEATURES
        protected abstract Task NavigateToDebugAppConfigurationPageAsync();
#endif

        protected abstract Task NavigateToSettingsPageAsync();

        private bool _canNavigateToSettingsPage;
        public bool CanNavigateToSettingsPage
        {
            get => _canNavigateToSettingsPage;
            set => SetProperty(ref _canNavigateToSettingsPage, value);
        }

#if DEBUG_TEST_FEATURES
        public TrnTaskDelegateCommand NavigateToDebugAppConfigurationPageCommand { get; protected set; }

        private bool _canNavigateToDebugAppConfigurationPage = true;
        public bool CanNavigateToDebugAppConfigurationPage
        {
            get => _canNavigateToDebugAppConfigurationPage;
            set => SetProperty(ref _canNavigateToDebugAppConfigurationPage, value);
        }
#endif

        public TrnTaskDelegateCommand ShowVersionCommand { get; protected set; }

        public TrnTaskDelegateCommand LogoutCommand { get; protected set; }

        public TrnTaskDelegateCommand NavigateToSettingsCommand { get; protected set; }

        public override TUnitOfWork UnitOfWork => _uow.Value;

        public override void Destroy()
        {
            base.Destroy();

            UnitOfWork?.Dispose();
        }
    }
}