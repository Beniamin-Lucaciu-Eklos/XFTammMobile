using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Template.Views;

namespace Terranova.CrossPlatform.Mobile.Template.Extensions
{
    public static class TemplateDialogServiceExtension
    {
        public static Task<TrnMessageBoxResult> ShowErrorAsync(this ITrnNavigationService dialog, Exception ex)
        {
            return dialog.ShowErrorAsync("General_Error".GetClientResource(), ex);
        }

        public static Task<TrnMessageBoxResult> ShowErrorAsync(this ITrnNavigationService dialog, string message)
        {
            return dialog.ShowErrorAsync("General_Error".GetClientResource(), message);
        }

       

        public static Task<ITrnDialogOutcome> ShowVersionPageAsync(this ITrnNavigationService dialog)
        {
            string pageName = nameof(AppVersionPage);
            var parameters = BuildDialogParameters<IConfigurationUnitOfWork>(pageName);
            return dialog.ShowDialogAsync(pageName, parameters);
        }


        private static TrnDialogParameters BuildDialogParameters<TUnitOfWork>(string name) where TUnitOfWork : ITemplateUnitOfWork
        {
            var parameters = new TrnDialogParameters();

            var uow = TemplateApplication.Current.Container.Resolve<TUnitOfWork>();
            uow.Name = name;
            parameters.AssignUnitOfWork(uow);
            return parameters;
        }
    }
}
