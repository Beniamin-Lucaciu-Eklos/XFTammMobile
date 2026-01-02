using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Template.ViewModels
{
    public abstract class TemplateViewModel<TUnitOfWork> : TemplateViewModelBase<TUnitOfWork>
        where TUnitOfWork : ITemplateUnitOfWork
    {
        protected TemplateViewModel(ITrnNavigationService navigationService)
            : base(navigationService)
        {
        }

        protected override async Task ShowVersionAsync()
        {
            try
            {
                //await Navigation.ShowVersionPageAsync();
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
                //await Navigation.NavigateToStartPageAsync();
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

       
    }
}
