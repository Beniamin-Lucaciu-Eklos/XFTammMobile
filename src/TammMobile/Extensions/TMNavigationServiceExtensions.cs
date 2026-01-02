using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Views;
using TammMobile.Views.Devices.Electric.SMPR.WorkForceActivities;
using TammMobile.Views.Devices.MultiService.Historical.Events;
using TammMobile.Views.Devices.Water.WalkBy;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using Terranova.Tamm.Abstractions;

namespace TammMobile
{
    public static class TMNavigationServiceExtensions
    {
        public static Task<INavigationResult> NavigateToStartPageAsync(this ITrnNavigationService navigationService)
        {
            string pageName = nameof(StartPage);
            var parameters = BuildNavigationParameters(pageName);
            return navigationService.NavigateAsRootToAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToLoginPageAsync(this ITrnNavigationService navigationService)
        {
            string pageName = nameof(LoginPage);
            var parameters = BuildNavigationParameters(pageName);
            return navigationService.NavigateAsRootToAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToHomePageAsync(this ITrnNavigationService navigationService)
        {
            string pageName = nameof(HomePage);
            var parameters = (ITrnNavigationParameters)BuildNavigationParameters(pageName);
            return navigationService.NavigateAsRootToAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToSettingsPageAsync(this ITrnNavigationService navigationService)
        {
            string pageName = $"{nameof(SettingsPage)}";
            var parameters = BuildNavigationParameters(pageName);

            return navigationService.NavigateAsync(pageName, parameters);
        }

        //DEMO
        public static Task<INavigationResult> NavigateToWalkByStandalonePageAsync(this ITrnNavigationService navigationService)
=> NavigateToWaterWalkByStandalonePageAsync(navigationService, true);

        public static Task<INavigationResult> NavigateToWaterWalkByStandalonePageAsync(this ITrnNavigationService navigationService, bool withMenuPage)
        {
            string pageName = nameof(WalkByStandAlonePage);
            var parameters = BuildNavigationParameters(pageName);
            return withMenuPage
                ? navigationService.NavigateToMenuPageAsync(pageName, parameters)
                : navigationService.NavigateAsRootToAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToWaterWalkByBackOfficePageAsync(this ITrnNavigationService navigationService, bool withMenuPage)
        {
            string pageName = nameof(WalkByMassiveWorkForceDataReadingOrdersPage);
            var parameters = BuildNavigationParameters(pageName);
            return withMenuPage
                ? navigationService.NavigateToMenuPageAsync(pageName, parameters)
                : navigationService.NavigateAsRootToAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToWalkByWorkForceActivityListPageAsync(this ITrnNavigationService navigationService, List<DbWorkForceDataReadingActivity> activities)
        {
            string pageName = nameof(WalkByWorkForceActivityListPage);
            var parameters = BuildNavigationParameters(pageName);
            parameters.Add("activities", activities);
            return navigationService.NavigateAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToWalkByMassiveWorkForceDataReadingOrderPageAsync(this ITrnNavigationService navigationService, DbMassiveWorkForceDataReadingOrder order)
        {
            string pageName = nameof(WalkByMassiveWorkForceDataReadingOrderPage);
            var parameters = BuildNavigationParameters(pageName);
            parameters.Add("order", order);
            return navigationService.NavigateAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToStandAloneMainPageAsync(this ITrnNavigationService navigationService)
            => NavigateToStandAloneMainPageAsync(navigationService, true);

        public static Task<INavigationResult> NavigateToStandAloneMainPageAsync(this ITrnNavigationService navigationService, bool withMenuPage)
        {
            string pageName = nameof(StandAloneMainPage);
            var parameters = BuildNavigationParameters(pageName);
            return withMenuPage ? navigationService.NavigateToMenuPageAsync(pageName, parameters)
                : navigationService.NavigateAsRootToAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToWorkForceActivitiesPageAsync(this ITrnNavigationService navigationService)
            => NavigateToWorkForceActivitiesPageAsync(navigationService, true);

        public static Task<INavigationResult> NavigateToWorkForceActivitiesPageAsync(this ITrnNavigationService navigationService, bool withMenuPage)
        {
            string pageName = nameof(SMPRWorkForceActivitiesPage);

            var parameters = BuildNavigationParameters(pageName);
            return withMenuPage
                ? navigationService.NavigateToMenuPageAsync(pageName, parameters)
                : navigationService.NavigateAsRootToAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToDebugAppConfigurationPageAsync(this ITrnNavigationService navigationService)
        {
            string pageName = nameof(DebugAppConfigurationPage);
            var parameters = BuildNavigationParameters(pageName);
            return navigationService.NavigateAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToMenuPageAsync(this ITrnNavigationService navigationService, string pageName, TrnViewParameters parameters)
        {
            parameters.Add(ViewsConstants.CurrentDetailPageKey, pageName);
            return navigationService.NavigateAsync($"/{nameof(AppMasterDetailPage)}/NavigationPage/{pageName}", parameters);
        }

        //TMBL [CR] re-test this method: why IsPreviousPageNavigatedFromMenuPage?
        public static Task<INavigationResult> NavigateToWorkForceActivityPageAsync(this ITrnNavigationService navigationService, string activityPageName, TrnViewParameters parameters)
        {
            string pageName = $"{nameof(SMPRWorkForceActivitiesPage)}/{activityPageName}";
            var isPreviousPageNavigatedFromMenuPage = navigationService.IsPreviousPageNavigatedFromMenuPage();
            return isPreviousPageNavigatedFromMenuPage
                ? navigationService.NavigateToMenuPageAsync(pageName, parameters)
                : navigationService.NavigateAsRootToAsync(pageName, parameters);
        }

        //TMBL [DATI_ISOLA] Navigation
        public static Task<INavigationResult> NavigateToDataArchiveAsync(this ITrnNavigationService navigationService)
        {
            string pageName = nameof(Views.Devices.DataArchive.DataArchiveGroupedByModelAndSerialNumberPage);
            var parameters = BuildNavigationParameters(pageName);

            return navigationService.NavigateAsync(pageName, parameters);
        }

        public static Task<INavigationResult> NavigateToMultiServiceEventLogAsync(this ITrnNavigationService navigationService, MdmDeviceEventQueue queue)
        {
            string pageName = nameof(MultiServiceEventsPage);
            var parameters = BuildNavigationParameters(pageName);
            parameters.Add(nameof(MdmDeviceEventQueue), queue);
            return navigationService.NavigateAsync(pageName, parameters);
        }

        public static bool IsDestinationPage(this ITrnNavigationService navigationService, string page)
        {
            bool isDestination = navigationService.GetNavigationUriPath().EndsWith(page);
            return isDestination;
        }

        public static bool IsPreviousPageNavigatedFromMenuPage(this ITrnNavigationService navigationService)
        {
            return navigationService?.GetNavigationUriPath()?.Contains(nameof(AppMasterDetailPage)) ?? false;
        }

        private static TrnViewParameters BuildNavigationParameters(string name)
        {
            var parameters = new TrnViewParameters { PageName = name };
            return parameters;
        }
    }
}
