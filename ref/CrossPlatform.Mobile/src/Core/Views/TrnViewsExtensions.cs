using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views
{
    public static class TrnViewsExtensions
    {
#if DEBUG_TEST_FEATURES
        //public static void LogPageNavigation(this ITrnLogger logger, INavigation navigation)
        //{
        //    using (logger.IgnoringThisMethodInStack())
        //    {
        //        System.Collections.Generic.IReadOnlyList<Page> items = navigation.NavigationStack;
        //        logger.WriteTrace(b => b.AddLine().Add(items.SafeJoin("/")).AddTag(TrnMobileLogTag.Navigation));
        //    }
        //}
#endif
    }
}
