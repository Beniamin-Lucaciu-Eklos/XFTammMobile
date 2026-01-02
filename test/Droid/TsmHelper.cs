using TammMobile.Core;

namespace TammMobile.Tests.Droid
{
    public static class TsmHelper
    {
        public static void SetupTSMForTest()
        {
            bool onFileLicense = false;
            global::Tsm.Android.TsmFactory.Create(onFileLicense);

#if DEBUG_TEST_FEATURES
            global::Tsm.Tsm.SaveActivationData(global::Tsm.Tsm.ActivationMode.DataCollectorClient,
                            TammMobile.Core.Services.Tsm.BlackNova.SecretKey(global::Tsm.Tsm.LibraryVersion, global::Tsm.Tsm.ActivationMode.DataCollectorClient));
#endif

            //Tsm.Shared.TsmFactory.Logger = new TsmLogListener();
        }
    }
}
