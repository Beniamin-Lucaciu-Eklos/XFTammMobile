using Android.Content;
using Android.Content.PM;

namespace Terranova.CrossPlatform.Mobile.Droid.App
{
    public interface ITrnAndroidActivity
    {
#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.

        string? PackageName { get; }

        void StartActivityForResult(Intent? intent, int requestCode);

        PackageManager? PackageManager { get; }

#pragma warning restore CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
    }
}