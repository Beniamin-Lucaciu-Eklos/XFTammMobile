using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace Terranova.CrossPlatform.Mobile.Core.Views
{
    public static class TrnViewModelExtensions
    {
#if DEBUG_TEST_FEATURES
        public static void LogViewModelNavigation(this ITrnLogger logger, ITrnNavigationService navigation, string viewModel)
        {
            //var navigationPath = navigation.GetNavigationUriPath();
            //logger.WriteTrace(b => b.AddLine().Add($"{viewModel}: ").Add(navigationPath).AddTag(TrnMobileLogTag.Navigation));
        }
#endif

#if DEBUG_TEST_FEATURES
        public static void LogValidation(this ITrnLogger logger, string propertyName, TrnValidationResult result)
        {
            logger.WriteTrace(b => b.Add($"{propertyName}: {result}").AddTag(TrnMobileLogTag.Validation));
        }
#endif
    }
}
