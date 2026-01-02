using Prism.Services.Dialogs;
using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Template.Views;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public static class DialogServiceExtensions
    {
        public static Task<TrnMessageBoxResult> ShowErrorAsync(this IDialogService dialog, Exception ex) => dialog.ShowErrorAsync( ex);

        public static Task<IDialogResult> ShowVersionPageAsync(this IDialogService dialog)
        {
            string pageName = nameof(AppVersionPage);
            var parameters = BuildDialogParameters<ITemplateUnitOfWork>(pageName);
            return dialog.ShowDialogAsync(pageName, parameters);
        }

        private static TrnDialogParameters BuildDialogParameters<TUnitOfWork>(string name) where TUnitOfWork : ITemplateUnitOfWork
        {
            var parameters = new TrnDialogParameters();

            var uow = ((ITemplateApplication)Xamarin.Forms.Application.Current).Container.Resolve<TUnitOfWork>();
            uow.Name = name;
            parameters.AssignUnitOfWork(uow);
            return parameters;
        }
    }
}
