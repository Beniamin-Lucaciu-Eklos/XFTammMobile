using Android.OS;

namespace TammMobile.Droid
{
    public static class TrnAndroidBundleExtensions
    {
        public static Bundle EnsureIsLoaded(this Bundle bundle)
        {
            _ = bundle.KeySet();
            return bundle;
        }
    }
}