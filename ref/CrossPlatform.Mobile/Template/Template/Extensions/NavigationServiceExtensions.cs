using Prism.Navigation;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.Core.Extensions;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Template.Views;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public static class NavigationServiceExtensions
    {
        public static Task<INavigationResult> NavigateToTestPageAsync(this INavigationService navigation)
        {
            string pageName = nameof(TestPage);
            var parameters = BuildNavigationParameters<ITemplateUnitOfWork>(pageName);
            return navigation.NavigateAsRootToAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToLoginPageAsync(this INavigationService navigation)
        {
            string pageName = nameof(LoginPage);
            var parameters = BuildNavigationParameters<ITemplateUnitOfWork>(pageName);
            return navigation.NavigateAsRootToAsync(pageName, parameters);
        }

        private static TrnViewParameters BuildNavigationParameters<TUnitOfWork>(string name)
            where TUnitOfWork : ITemplateUnitOfWork
        {
            var parameters = new TrnViewParameters();

            var uow = ((ITrnApplication)Xamarin.Forms.Application.Current).DependencyResolver.Resolve<TUnitOfWork>();
            uow.Name = name;
            parameters.AssignUnitOfWork(uow);
            return parameters;
        }
    }
}
