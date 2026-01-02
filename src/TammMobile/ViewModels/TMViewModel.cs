using System;
using System.Threading.Tasks;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels
{
    public abstract class TMViewModel<TUnitOfWork> : TMViewModelBase<TUnitOfWork>
        where TUnitOfWork : ITMUnitOfWork
    {
        protected TMViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<TUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override async Task ShowVersionAsync()
        {
            try
            {
                await Navigation.ShowVersionPageAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        protected override async Task LogoutAsync()
        {
            try
            {
                await Navigation.NavigateToStartPageAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

#if DEBUG_TEST_FEATURES
        protected override async Task NavigateToDebugAppConfigurationPageAsync()
        {
            try
            {
                await Navigation.NavigateToDebugAppConfigurationPageAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown                
            }
        }
#endif

        protected override async Task NavigateToSettingsPageAsync()
        {
            try
            {
                await Navigation.NavigateToSettingsPageAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }
}